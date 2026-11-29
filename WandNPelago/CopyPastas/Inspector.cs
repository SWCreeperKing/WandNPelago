using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

#if UnityInputSystem
    using Key = UnityEngine.InputSystem.Key;
#endif

namespace WandNPelago.CopyPastas;

public class Inspector(bool keyboardInput = false) : GuiBuilder
{
    public bool Show = false;
    public bool Cached = false;
    public bool GrabDontDestroy;
    public GameObject[] RootObjects;
    public GameObject[] InspectObjects;
    public GameObject CurrentObj;
    public ScrollWindow SceneView;
    public ScrollWindow ObjectView;
    public int RootSelected = 0;
    public int InspectSelected = 0;
    public string Title = "";
    public Func<Component, string> AddedText = _ => "";

    protected override void InitGUI()
    {
        SceneView = new ScrollWindow(50, 50, 240, 400, new TextRef(() => Title), dragable: true);
        ObjectView = new ScrollWindow(
            500, 50, 500, 540, new TextRef(() => $"View [{CurrentObj?.name}]"), dragable: true
        );

        SceneManager.activeSceneChanged += (cur, next) => Cached = false;

#if UnityInputSystem
        KeyRegistry.TryAddKey(KeyCode.Z, Key.Z, () => Show = !Show);
        KeyRegistry.TryAddKey(KeyCode.Delete, Key.Delete, () => Cached = false);
        KeyRegistry.TryAddKey(
            KeyCode.Backslash, Key.Backslash, () =>
            {
                GrabDontDestroy = !GrabDontDestroy;
                Cached = false;
            }
        );
        KeyRegistry.TryAddKey(KeyCode.F5, Key.F5, ToggleMouse);

        if (!keyboardInput) return;
        KeyRegistry.TryAddKey(KeyCode.LeftArrow, Key.LeftArrow, () => Input(0)); // open/close obj inspect
        KeyRegistry.TryAddKey(KeyCode.UpArrow, Key.UpArrow, () => Input(1)); // nav 1
        KeyRegistry.TryAddKey(KeyCode.RightArrow, Key.RightArrow, () => Input(2)); // child inspect
        KeyRegistry.TryAddKey(KeyCode.DownArrow, Key.DownArrow, () => Input(3)); // nav 2 
        KeyRegistry.TryAddKey(KeyCode.C, Key.C, () => Input(4)); // copy
        KeyRegistry.TryAddKey(KeyCode.T, Key.T, () => Input(5)); // toggle visible
        KeyRegistry.TryAddKey(KeyCode.Backspace, Key.Backspace, () => Input(6)); // parent inspect
#else
        KeyRegistry.AddKey(KeyCode.Z, () => Show = !Show);
        KeyRegistry.AddKey(KeyCode.Delete, () => Cached = false);
        KeyRegistry.AddKey(
            KeyCode.Backslash, () =>
            {
                GrabDontDestroy = !GrabDontDestroy;
                Cached = false;
            }
        );
        KeyRegistry.AddKey(KeyCode.F5, ToggleMouse);

        if (!keyboardInput) return;
        KeyRegistry.AddKey(KeyCode.LeftArrow, () => Input(0)); // open/close obj inspect
        KeyRegistry.AddKey(KeyCode.UpArrow, () => Input(1)); // nav 1
        KeyRegistry.AddKey(KeyCode.RightArrow, () => Input(2)); // child inspect
        KeyRegistry.AddKey(KeyCode.DownArrow, () => Input(3)); // nav 2 
        KeyRegistry.AddKey(KeyCode.C, () => Input(4)); // copy
        KeyRegistry.AddKey(KeyCode.T, () => Input(5)); // toggle visible
        KeyRegistry.AddKey(KeyCode.Backspace, () => Input(6)); // parent inspect
#endif
    }

    protected override void OnGUI()
    {
        if (!Show) return;
        if (!Cached)
        {
            Scene scene;

            if (!GrabDontDestroy) scene = SceneManager.GetActiveScene();
            else
            {
                GameObject temp = new();
                Object.DontDestroyOnLoad(temp);
                scene = temp.scene;
                Object.DestroyImmediate(temp);
            }

            RootObjects = scene.GetRootGameObjects();

            Title = $"Scene View [{scene.name}]";
            SceneView.Children.Clear();
            for (var i = 0; i < RootObjects.Length; i++)
            {
                var i1 = i;

                if (!keyboardInput)
                    SceneView.AddChild(
                        new UiButton(new TextRef(() => RootObjects[i1].name), 30, () => InspectObject(i1))
                    );
                else
                    SceneView.AddChild(
                        new Label(
                            new TextRef(() => RootSelected % RootObjects.Length == i1 ? $"> {RootObjects[i1].name} <"
                                : $"  {RootObjects[i1].name}  "
                            ), 30
                        )
                    );
            }

            Cached = true;
            CurrentObj = null;
        }

        SceneView.Render();
        if (CurrentObj is null) return;
        try { ObjectView.Render(); }
        catch (NullReferenceException) { CurrentObj = null; }
    }

    public void InspectObject(int obj)
    {
        if (RootObjects is null || RootObjects.Length <= obj || RootObjects[obj] is null)
        {
            Cached = false;
            return;
        }
        InspectObject(RootObjects[obj]);
    }

    public void InspectObject(GameObject obj)
    {
        if (obj is null) return;
        InspectSelected = 0;
        CurrentObj = obj;
        var parent = obj.transform.parent is not null ? obj.GetParent() : null;

        ObjectView.Children.Clear();
        if (!keyboardInput)
        {
            if (parent is not null) ObjectView.AddChild(new UiButton("View Parent", 30, () => InspectObject(parent)));
            var scrollH = parent is null ? 334 : 301;


            ObjectView.AddChildren(
                new UiButton("Copy Path", 30, () => GUIUtility.systemCopyBuffer = GetGameObjectPath(obj)),
                new Toggle(new SetterGetter<bool>(() => obj.activeSelf, obj.SetActive), "Self Active", 30)
            );

            HBox hBox = new();
            hBox.AddChild(
                new ScrollBox(scrollH)
                   .AddChildren(
                        [.. obj.GetChildren().Select(o => new UiButton($"{o.name}", 30, () => InspectObject(o)))]
                    )
            );

            var componentScroll = new ScrollBox(scrollH);

            foreach (var component in obj.GetComponents<Component>().ToArray())
            {

                if (component is Behaviour b)
                    componentScroll.AddChild(
                        new Toggle(
                            new SetterGetter<bool>(() => b.enabled, v => b.enabled = v),
                            component.GetType().FullName, 25
                        )
                    );
                else
                    componentScroll.AddChild(
                        new Label($"[X] {component.GetType().FullName}", 25, alignment: TextAnchor.MiddleLeft)
                    );
                try
                {
                    var text = AddedText(component);
                    if (text is "") continue;
                    componentScroll.AddChild(
                        new Label(text, 25 + text.Count(c => c is '\n') * 15, alignment: TextAnchor.UpperLeft)
                    );
                } catch (Exception) {}
            }

            hBox.AddChild(componentScroll);
            ObjectView.AddChild(hBox);
        }
        else
        {
            InspectObjects = obj.GetChildren();
            var objScroll = new ScrollBox(334);
            for (var i = 0; i < InspectObjects.Length; i++)
            {
                var i1 = i;

                objScroll.AddChild(
                    new Label(
                        new TextRef(() => InspectSelected % InspectObjects.Length == i1
                            ? $"> {InspectObjects[i1].name} <"
                            : $"  {InspectObjects[i1].name}  "
                        ), 30
                    )
                );
            }

            ObjectView.AddChildren(
                new Toggle(new SetterGetter<bool>(() => obj.activeSelf, obj.SetActive), "Self Active", 25),
                new HBox()
                   .AddChildren(
                        objScroll,
                        new ScrollBox(334)
                           .AddChildren(
                                [.. obj.GetComponents<Component>().Select(c => new Label(c.GetType().FullName, 25))]
                            )
                    )
            );
        }
    }

    public void Input(int dir)
    {
        if (!Show) return;

        switch (dir)
        {
            case 0 when CurrentObj is not null:
                CurrentObj = null;
                InspectSelected = 0;
                break;
            case 0 when ObjectView is null: InspectObject(RootObjects[RootSelected]); break;
            case 1 when ObjectView is null: RootSelected--; break;
            case 1 when ObjectView is not null: InspectSelected--; break;
            case 2 when ObjectView is not null && InspectObjects.Length > 0:
                InspectObject(InspectObjects[InspectSelected]); break;
            case 3 when ObjectView is null: RootSelected++; break;
            case 3 when ObjectView is not null: InspectSelected++; break;
            case 4 when ObjectView is not null: GUIUtility.systemCopyBuffer = GetGameObjectPath(CurrentObj); break;
            case 5 when ObjectView is not null: CurrentObj.SetActive(!CurrentObj.activeSelf); break;
            case 6 when ObjectView is not null && CurrentObj.transform.parent is not null:
                InspectObject(CurrentObj.GetParent()); break;
        }

        var max = ObjectView is null ? RootObjects.Length : InspectObjects.Length;
        if (RootSelected == -1) RootSelected = max - 1;
        if (RootObjects.Length is 0) RootSelected = 0;
        else RootSelected %= RootObjects.Length;

        if (ObjectView is null) return;
        if (InspectSelected == -1) InspectSelected = max - 1;
        if (InspectObjects.Length is 0) InspectSelected = 0;
        else InspectSelected %= InspectObjects.Length;
    }

    public static string GetGameObjectPath(GameObject obj)
    {
        var transform = obj.transform;
        var path = transform.name;
        while ((transform = transform.parent) is not null) path = $"{transform.name}/{path}";
        return path;
    }

    public static void ToggleMouse()
        => Cursor.lockState = Cursor.lockState is not CursorLockMode.None ? CursorLockMode.None : CursorLockMode.Locked;
}