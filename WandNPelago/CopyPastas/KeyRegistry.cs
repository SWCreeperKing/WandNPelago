using UnityEngine;

#if UnityInputSystem
    using Key = UnityEngine.InputSystem.Key;
#endif

namespace WandNPelago.CopyPastas;

public static class KeyRegistry
{
    private static Dictionary<KeyCode, bool> Previous = [];
    public static event Action<KeyCode>? OnKeyPressed;

#if UnityInputSystem
    private static bool IsActiveInput;
    private static Dictionary<Key, bool> PreviousActive = [];
    public static event Action<Key>? OnKeyPressedActive;
#endif

    public static void Update()
    {
#if UnityInputSystem
        if (!IsActiveInput)
        {
            if (!Previous.Any()) return;
            UpdateLegacy();
        }
        else
        {
            if (!PreviousActive.Any()) return;
            UpdateActive();
        }
#else
        if (!Previous.Any()) return;
        UpdateLegacy();
#endif
    }

    public static void UpdateLegacy()
    {
        foreach (var key in Previous.Keys.ToArray())
        {
            var isKey = Input.GetKey(key);
            if (isKey == Previous[key]) continue;
            if (isKey)
            {
                try { OnKeyPressed?.Invoke(key); }
                catch (Exception e)
                {
                    Core.Log.Msg($"Error when running action on [{key}]");
                    Core.Log.Error(e);
                }
            }

            Previous[key] = isKey;
        }
    }


#if UnityInputSystem
    public static void UpdateActive()
    {
        foreach (var key in PreviousActive.Keys.ToArray())
        {
            var isKey = Keyboard.current[key].isPressed;

            if (isKey == PreviousActive[key]) continue;
            if (isKey)
            {
                try { OnKeyPressedActive?.Invoke(key); }
                catch (Exception e)
                {
                    Core.Log.Msg($"Error when running action on [{key}]");
                    Core.Log.Error(e);
                }
            }

            PreviousActive[key] = isKey;
        }
    }
#endif

    public static void AddKey(KeyCode key, Action action)
    {
#if UnityInputSystem
        IsActiveInput = false;
        try { Input.GetKey(key); }
        catch (InvalidOperationException)
        {
            IsActiveInput = true;
            Core.Log.Error("USING ACTIVE INPUT NOT LEGACY");
            return;
        }
#endif

        Previous[key] = false;
        OnKeyPressed += keycode =>
        {
            if (keycode != key) return;
            action();
        };

        Core.Log.Msg($"Added Debug keybind for: [{key}]");
    }

#if UnityInputSystem
    public static void AddKeyActive(Key key, Action action)
    {
        IsActiveInput = true;
        PreviousActive[key] = false;
        OnKeyPressedActive += keycode =>
        {
            if (keycode != key) return;
            action();
        };

        Core.Log.Msg($"Added Debug keybind for: [{key}]");
    }

    public static void TryAddKey(KeyCode keyCode, Key key, Action action)
    {
        if (!IsActiveInput) AddKey(keyCode, action);
        if (IsActiveInput) AddKeyActive(key, action);
    }
#endif
}