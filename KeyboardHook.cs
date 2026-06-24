using System.ComponentModel;
using System.Runtime.InteropServices;

namespace WinHotkeyBlocker;

public sealed class KeyboardHook : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WmKeyDown = 0x0100;
    private const int WmSysKeyDown = 0x0104;
    private const uint InputKeyboard = 1;
    private const uint KeyEventKeyUp = 0x0002;
    private const ushort NeutralVirtualKey = 0xE8;

    private readonly object _syncRoot = new();
    private readonly LowLevelKeyboardProc _hookProc;
    private IntPtr _hookHandle;
    private ShortcutDefinition[] _blockedShortcuts = [];

    public KeyboardHook()
    {
        _hookProc = HookCallback;
    }

    public bool IsInstalled => _hookHandle != IntPtr.Zero;

    public void SetBlockedShortcuts(IEnumerable<ShortcutDefinition> shortcuts)
    {
        lock (_syncRoot)
        {
            _blockedShortcuts = shortcuts.ToArray();
        }
    }

    public void Install()
    {
        if (IsInstalled)
        {
            return;
        }

        IntPtr moduleHandle = GetModuleHandle(null);
        _hookHandle = SetWindowsHookEx(WhKeyboardLl, _hookProc, moduleHandle, 0);

        if (_hookHandle == IntPtr.Zero)
        {
            throw new InvalidOperationException(
                "安装全局键盘钩子失败：" + new Win32Exception(Marshal.GetLastWin32Error()).Message);
        }
    }

    public void Uninstall()
    {
        if (!IsInstalled)
        {
            return;
        }

        UnhookWindowsHookEx(_hookHandle);
        _hookHandle = IntPtr.Zero;
    }

    public void Dispose()
    {
        Uninstall();
        GC.SuppressFinalize(this);
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && (wParam == WmKeyDown || wParam == WmSysKeyDown))
        {
            var hookData = Marshal.PtrToStructure<Kbdllhookstruct>(lParam);
            var pressedKey = NormalizeKey((Keys)hookData.VkCode);
            ShortcutModifiers modifiers = GetCurrentModifiers();

            ShortcutDefinition[] blockedShortcuts;

            lock (_syncRoot)
            {
                blockedShortcuts = _blockedShortcuts;
            }

            foreach (ShortcutDefinition shortcut in blockedShortcuts)
            {
                if (shortcut.Gesture.Matches(pressedKey, modifiers))
                {
                    PreventShellFallback(shortcut.Gesture.Modifiers);
                    return 1;
                }
            }
        }

        return CallNextHookEx(_hookHandle, nCode, wParam, lParam);
    }

    private static void PreventShellFallback(ShortcutModifiers modifiers)
    {
        if ((modifiers & (ShortcutModifiers.Win | ShortcutModifiers.Alt)) == ShortcutModifiers.None)
        {
            return;
        }

        // An unassigned virtual key tells the shell that Win/Alt participated in a chord,
        // avoiding Start-menu or menu-bar fallback when the real chord key is swallowed.
        var inputs = new Input[]
        {
            new()
            {
                Type = InputKeyboard,
                Data = new InputUnion
                {
                    Keyboard = new KeyboardInput
                    {
                        VirtualKey = NeutralVirtualKey
                    }
                }
            },
            new()
            {
                Type = InputKeyboard,
                Data = new InputUnion
                {
                    Keyboard = new KeyboardInput
                    {
                        VirtualKey = NeutralVirtualKey,
                        Flags = KeyEventKeyUp
                    }
                }
            }
        };

        _ = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<Input>());
    }

    private static ShortcutModifiers GetCurrentModifiers()
    {
        ShortcutModifiers modifiers = ShortcutModifiers.None;

        if (IsKeyDown(Keys.LControlKey) || IsKeyDown(Keys.RControlKey))
        {
            modifiers |= ShortcutModifiers.Ctrl;
        }

        if (IsKeyDown(Keys.LMenu) || IsKeyDown(Keys.RMenu))
        {
            modifiers |= ShortcutModifiers.Alt;
        }

        if (IsKeyDown(Keys.LShiftKey) || IsKeyDown(Keys.RShiftKey))
        {
            modifiers |= ShortcutModifiers.Shift;
        }

        if (IsKeyDown(Keys.LWin) || IsKeyDown(Keys.RWin))
        {
            modifiers |= ShortcutModifiers.Win;
        }

        return modifiers;
    }

    private static bool IsKeyDown(Keys key)
    {
        return (GetAsyncKeyState((int)key) & unchecked((short)0x8000)) != 0;
    }

    public static Keys NormalizeKey(Keys key)
    {
        return key switch
        {
            Keys.LControlKey or Keys.RControlKey => Keys.ControlKey,
            Keys.LMenu or Keys.RMenu => Keys.Menu,
            Keys.LShiftKey or Keys.RShiftKey => Keys.ShiftKey,
            Keys.LWin or Keys.RWin => Keys.LWin,
            _ => key
        };
    }

    private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct Kbdllhookstruct
    {
        public readonly uint VkCode;
        public readonly uint ScanCode;
        public readonly uint Flags;
        public readonly uint Time;
        public readonly IntPtr DwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public InputUnion Data;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)]
        public KeyboardInput Keyboard;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public ushort VirtualKey;
        public ushort ScanCode;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint cInputs, Input[] pInputs, int cbSize);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);
}
