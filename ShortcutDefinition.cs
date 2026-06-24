namespace WinHotkeyBlocker;

[Flags]
public enum ShortcutModifiers
{
    None = 0,
    Ctrl = 1,
    Alt = 2,
    Shift = 4,
    Win = 8
}

public sealed record ShortcutGesture(Keys Key, ShortcutModifiers Modifiers)
{
    public bool Matches(Keys pressedKey, ShortcutModifiers activeModifiers)
    {
        Keys normalizedKey = KeyboardHook.NormalizeKey(Key);

        if (normalizedKey == Keys.LWin && pressedKey == Keys.LWin && Modifiers == ShortcutModifiers.None)
        {
            return true;
        }

        return normalizedKey == pressedKey && Modifiers == activeModifiers;
    }
}

public sealed record ShortcutDefinition(
    string Id,
    ShortcutGesture Gesture,
    string DisplayName,
    string Description,
    string Category,
    bool Blockable = true,
    string Note = "");
