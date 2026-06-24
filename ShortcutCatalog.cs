namespace WinHotkeyBlocker;

public static class ShortcutCatalog
{
    public static IReadOnlyList<ShortcutDefinition> GetDefaultShortcuts()
    {
        var shortcuts = new List<ShortcutDefinition>();

        Add(shortcuts, "win", ShortcutModifiers.None, Keys.LWin, "Win", "打开开始菜单；勾选后会阻止 Windows 键本身以及大多数 Win 组合键。", "开始菜单");

        Add(shortcuts, "win_a", ShortcutModifiers.Win, Keys.A, "Win + A", "打开快速设置。", "系统面板");
        Add(shortcuts, "win_b", ShortcutModifiers.Win, Keys.B, "Win + B", "聚焦任务栏通知区域。", "任务栏");
        Add(shortcuts, "win_c", ShortcutModifiers.Win, Keys.C, "Win + C", "打开 Copilot、聊天或相关系统入口，取决于 Windows 版本。", "系统面板");
        Add(shortcuts, "win_d", ShortcutModifiers.Win, Keys.D, "Win + D", "显示或隐藏桌面。", "窗口管理");
        Add(shortcuts, "win_e", ShortcutModifiers.Win, Keys.E, "Win + E", "打开文件资源管理器。", "应用启动");
        Add(shortcuts, "win_f", ShortcutModifiers.Win, Keys.F, "Win + F", "打开反馈中心或反馈入口。", "应用启动");
        Add(shortcuts, "win_g", ShortcutModifiers.Win, Keys.G, "Win + G", "打开 Xbox Game Bar。", "游戏录制");
        Add(shortcuts, "win_h", ShortcutModifiers.Win, Keys.H, "Win + H", "打开语音输入。", "输入法");
        Add(shortcuts, "win_i", ShortcutModifiers.Win, Keys.I, "Win + I", "打开设置。", "应用启动");
        Add(shortcuts, "win_j", ShortcutModifiers.Win, Keys.J, "Win + J", "聚焦 Windows 提示。", "系统面板");
        Add(shortcuts, "win_k", ShortcutModifiers.Win, Keys.K, "Win + K", "打开投放 / 连接面板。", "系统面板");
        Add(shortcuts, "win_l", ShortcutModifiers.Win, Keys.L, "Win + L", "锁定电脑。", "系统保留", false, "这是安全相关快捷键，普通程序无法可靠禁用。");
        Add(shortcuts, "win_m", ShortcutModifiers.Win, Keys.M, "Win + M", "最小化所有窗口。", "窗口管理");
        Add(shortcuts, "win_n", ShortcutModifiers.Win, Keys.N, "Win + N", "打开通知中心和日历。", "系统面板");
        Add(shortcuts, "win_o", ShortcutModifiers.Win, Keys.O, "Win + O", "锁定设备方向。", "系统面板");
        Add(shortcuts, "win_p", ShortcutModifiers.Win, Keys.P, "Win + P", "选择投影模式。", "系统面板");
        Add(shortcuts, "win_q", ShortcutModifiers.Win, Keys.Q, "Win + Q", "打开搜索。", "系统面板");
        Add(shortcuts, "win_r", ShortcutModifiers.Win, Keys.R, "Win + R", "打开运行对话框。", "应用启动");
        Add(shortcuts, "win_s", ShortcutModifiers.Win, Keys.S, "Win + S", "打开搜索。", "系统面板");
        Add(shortcuts, "win_t", ShortcutModifiers.Win, Keys.T, "Win + T", "循环聚焦任务栏应用。", "任务栏");
        Add(shortcuts, "win_u", ShortcutModifiers.Win, Keys.U, "Win + U", "打开辅助功能设置。", "辅助功能");
        Add(shortcuts, "win_v", ShortcutModifiers.Win, Keys.V, "Win + V", "打开剪贴板历史。", "输入法");
        Add(shortcuts, "win_w", ShortcutModifiers.Win, Keys.W, "Win + W", "打开小组件。", "系统面板");
        Add(shortcuts, "win_x", ShortcutModifiers.Win, Keys.X, "Win + X", "打开快速链接菜单。", "系统面板");
        Add(shortcuts, "win_y", ShortcutModifiers.Win, Keys.Y, "Win + Y", "在 Windows Mixed Reality 和桌面输入之间切换。", "系统面板");
        Add(shortcuts, "win_z", ShortcutModifiers.Win, Keys.Z, "Win + Z", "打开贴靠布局。", "窗口管理");

        Add(shortcuts, "win_tab", ShortcutModifiers.Win, Keys.Tab, "Win + Tab", "打开任务视图。", "虚拟桌面");
        Add(shortcuts, "win_ctrl_d", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.D, "Win + Ctrl + D", "新建虚拟桌面。", "虚拟桌面");
        Add(shortcuts, "win_ctrl_left", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.Left, "Win + Ctrl + ←", "切换到左侧虚拟桌面。", "虚拟桌面");
        Add(shortcuts, "win_ctrl_right", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.Right, "Win + Ctrl + →", "切换到右侧虚拟桌面。", "虚拟桌面");
        Add(shortcuts, "win_ctrl_f4", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.F4, "Win + Ctrl + F4", "关闭当前虚拟桌面。", "虚拟桌面");

        Add(shortcuts, "win_up", ShortcutModifiers.Win, Keys.Up, "Win + ↑", "最大化窗口。", "窗口管理");
        Add(shortcuts, "win_down", ShortcutModifiers.Win, Keys.Down, "Win + ↓", "还原或最小化窗口。", "窗口管理");
        Add(shortcuts, "win_left", ShortcutModifiers.Win, Keys.Left, "Win + ←", "将窗口贴靠到左侧。", "窗口管理");
        Add(shortcuts, "win_right", ShortcutModifiers.Win, Keys.Right, "Win + →", "将窗口贴靠到右侧。", "窗口管理");
        Add(shortcuts, "win_alt_up", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.Up, "Win + Alt + ↑", "将窗口贴靠到屏幕上半部分。", "窗口管理");
        Add(shortcuts, "win_alt_down", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.Down, "Win + Alt + ↓", "将窗口贴靠到屏幕下半部分。", "窗口管理");
        Add(shortcuts, "win_shift_up", ShortcutModifiers.Win | ShortcutModifiers.Shift, Keys.Up, "Win + Shift + ↑", "垂直拉伸窗口。", "窗口管理");
        Add(shortcuts, "win_shift_down", ShortcutModifiers.Win | ShortcutModifiers.Shift, Keys.Down, "Win + Shift + ↓", "垂直还原或最小化窗口。", "窗口管理");
        Add(shortcuts, "win_shift_left", ShortcutModifiers.Win | ShortcutModifiers.Shift, Keys.Left, "Win + Shift + ←", "将窗口移动到左侧显示器。", "窗口管理");
        Add(shortcuts, "win_shift_right", ShortcutModifiers.Win | ShortcutModifiers.Shift, Keys.Right, "Win + Shift + →", "将窗口移动到右侧显示器。", "窗口管理");
        Add(shortcuts, "win_home", ShortcutModifiers.Win, Keys.Home, "Win + Home", "最小化除当前窗口以外的所有窗口。", "窗口管理");
        Add(shortcuts, "win_shift_m", ShortcutModifiers.Win | ShortcutModifiers.Shift, Keys.M, "Win + Shift + M", "还原已最小化的窗口。", "窗口管理");

        Add(shortcuts, "win_printscreen", ShortcutModifiers.Win, Keys.PrintScreen, "Win + PrtScn", "截取全屏并保存为文件。", "截图");
        Add(shortcuts, "win_shift_s", ShortcutModifiers.Win | ShortcutModifiers.Shift, Keys.S, "Win + Shift + S", "打开截图工具。", "截图");
        Add(shortcuts, "win_comma", ShortcutModifiers.Win, Keys.Oemcomma, "Win + ,", "临时预览桌面。", "窗口管理");
        Add(shortcuts, "win_period", ShortcutModifiers.Win, Keys.OemPeriod, "Win + .", "打开表情符号面板。", "输入法");
        Add(shortcuts, "win_semicolon", ShortcutModifiers.Win, Keys.OemSemicolon, "Win + ;", "打开表情符号面板。", "输入法");
        Add(shortcuts, "win_space", ShortcutModifiers.Win, Keys.Space, "Win + Space", "切换输入语言和键盘布局。", "输入法");
        Add(shortcuts, "win_ctrl_space", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.Space, "Win + Ctrl + Space", "切换到上一次输入法。", "输入法");
        Add(shortcuts, "win_pause", ShortcutModifiers.Win, Keys.Pause, "Win + Pause", "打开系统信息或关于页面。", "系统面板");

        Add(shortcuts, "win_plus", ShortcutModifiers.Win, Keys.Oemplus, "Win + +", "打开放大镜并放大。", "辅助功能");
        Add(shortcuts, "win_minus", ShortcutModifiers.Win, Keys.OemMinus, "Win + -", "使用放大镜缩小。", "辅助功能");
        Add(shortcuts, "win_esc", ShortcutModifiers.Win, Keys.Escape, "Win + Esc", "退出放大镜。", "辅助功能");
        Add(shortcuts, "win_ctrl_c", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.C, "Win + Ctrl + C", "打开或关闭颜色筛选器。", "辅助功能");
        Add(shortcuts, "win_ctrl_enter", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.Enter, "Win + Ctrl + Enter", "打开讲述人。", "辅助功能");
        Add(shortcuts, "win_ctrl_n", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.N, "Win + Ctrl + N", "打开讲述人设置。", "辅助功能");
        Add(shortcuts, "win_ctrl_o", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.O, "Win + Ctrl + O", "打开屏幕键盘。", "辅助功能");
        Add(shortcuts, "win_ctrl_s", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, Keys.S, "Win + Ctrl + S", "打开 Windows 语音识别。", "辅助功能");
        Add(shortcuts, "win_alt_h", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.H, "Win + Alt + H", "聚焦语音输入窗口。", "辅助功能");

        Add(shortcuts, "win_alt_g", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.G, "Win + Alt + G", "录制最近片段。", "游戏录制");
        Add(shortcuts, "win_alt_r", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.R, "Win + Alt + R", "开始或停止录制。", "游戏录制");
        Add(shortcuts, "win_alt_printscreen", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.PrintScreen, "Win + Alt + PrtScn", "截取游戏窗口截图。", "游戏录制");
        Add(shortcuts, "win_alt_b", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.B, "Win + Alt + B", "打开或关闭 HDR。", "游戏录制");
        Add(shortcuts, "win_alt_m", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.M, "Win + Alt + M", "打开或关闭麦克风录制。", "游戏录制");
        Add(shortcuts, "win_alt_t", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.T, "Win + Alt + T", "显示或隐藏录制计时器。", "游戏录制");
        Add(shortcuts, "win_alt_k", ShortcutModifiers.Win | ShortcutModifiers.Alt, Keys.K, "Win + Alt + K", "在支持的应用中切换麦克风静音。", "游戏录制");

        Add(shortcuts, "win_ctrl_shift_b", ShortcutModifiers.Win | ShortcutModifiers.Ctrl | ShortcutModifiers.Shift, Keys.B, "Win + Ctrl + Shift + B", "重置显卡驱动。", "系统保留", false, "这是系统级恢复快捷键，普通程序不应依赖拦截它。");
        Add(shortcuts, "ctrl_alt_delete", ShortcutModifiers.Ctrl | ShortcutModifiers.Alt, Keys.Delete, "Ctrl + Alt + Del", "安全注意序列。", "系统保留", false, "这是 Windows 安全注意序列，普通程序无法禁用。");

        Add(shortcuts, "alt_tab", ShortcutModifiers.Alt, Keys.Tab, "Alt + Tab", "切换窗口。", "通用系统");
        Add(shortcuts, "alt_shift_tab", ShortcutModifiers.Alt | ShortcutModifiers.Shift, Keys.Tab, "Alt + Shift + Tab", "反向切换窗口。", "通用系统");
        Add(shortcuts, "alt_esc", ShortcutModifiers.Alt, Keys.Escape, "Alt + Esc", "按打开顺序循环切换窗口。", "通用系统");
        Add(shortcuts, "ctrl_esc", ShortcutModifiers.Ctrl, Keys.Escape, "Ctrl + Esc", "打开开始菜单。", "开始菜单");
        Add(shortcuts, "ctrl_shift_esc", ShortcutModifiers.Ctrl | ShortcutModifiers.Shift, Keys.Escape, "Ctrl + Shift + Esc", "打开任务管理器。", "通用系统");
        Add(shortcuts, "alt_f4", ShortcutModifiers.Alt, Keys.F4, "Alt + F4", "关闭当前窗口。", "通用系统");
        Add(shortcuts, "alt_space", ShortcutModifiers.Alt, Keys.Space, "Alt + Space", "打开当前窗口系统菜单。", "通用系统");
        Add(shortcuts, "shift_f10", ShortcutModifiers.Shift, Keys.F10, "Shift + F10", "打开所选项目的上下文菜单。", "通用系统");

        AddTaskbarNumberShortcuts(shortcuts);

        return shortcuts
            .OrderBy(shortcut => shortcut.Category)
            .ThenBy(shortcut => shortcut.DisplayName, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    private static void AddTaskbarNumberShortcuts(ICollection<ShortcutDefinition> shortcuts)
    {
        (Keys Key, string Display)[] numberKeys =
        [
            (Keys.D1, "1"),
            (Keys.D2, "2"),
            (Keys.D3, "3"),
            (Keys.D4, "4"),
            (Keys.D5, "5"),
            (Keys.D6, "6"),
            (Keys.D7, "7"),
            (Keys.D8, "8"),
            (Keys.D9, "9"),
            (Keys.D0, "0")
        ];

        foreach ((Keys key, string display) in numberKeys)
        {
            Add(shortcuts, $"win_{display}", ShortcutModifiers.Win, key, $"Win + {display}", $"打开或切换任务栏第 {display} 个应用。", "任务栏");
            Add(shortcuts, $"win_shift_{display}", ShortcutModifiers.Win | ShortcutModifiers.Shift, key, $"Win + Shift + {display}", $"打开任务栏第 {display} 个应用的新实例。", "任务栏");
            Add(shortcuts, $"win_ctrl_{display}", ShortcutModifiers.Win | ShortcutModifiers.Ctrl, key, $"Win + Ctrl + {display}", $"切换到任务栏第 {display} 个应用的最后活动窗口。", "任务栏");
            Add(shortcuts, $"win_alt_{display}", ShortcutModifiers.Win | ShortcutModifiers.Alt, key, $"Win + Alt + {display}", $"打开任务栏第 {display} 个应用的跳转列表。", "任务栏");
        }
    }

    private static void Add(
        ICollection<ShortcutDefinition> shortcuts,
        string id,
        ShortcutModifiers modifiers,
        Keys key,
        string displayName,
        string description,
        string category,
        bool blockable = true,
        string note = "")
    {
        shortcuts.Add(new ShortcutDefinition(
            id,
            new ShortcutGesture(key, modifiers),
            displayName,
            description,
            category,
            blockable,
            note));
    }
}
