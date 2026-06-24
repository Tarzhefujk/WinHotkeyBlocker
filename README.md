# Windows 快捷键禁用器

这是一个 WinForms 小工具，用来勾选并临时禁用常见 Windows 系统快捷键。

## 使用方式

1. 运行 `WinHotkeyBlocker.exe`。
2. 在列表里搜索或按分类筛选快捷键。
3. 勾选要禁用的项目。
4. 保持“启用拦截”勾选，并让程序保持运行。

设置会保存到：

```text
%LOCALAPPDATA%\WinHotkeyBlocker\settings.json
```

## 限制

- Windows 没有公开 API 可以动态枚举系统内部所有快捷键，本程序内置的是常见 Windows 快捷键清单。
- 程序只有运行时生效；退出程序后不会继续拦截。
- `Ctrl + Alt + Del`、`Win + L` 等安全相关快捷键无法由普通程序可靠禁用。
- 如果需要在管理员权限窗口里拦截快捷键，请以管理员身份运行本程序。
- Shift 连按、长按右 Shift 等辅助功能快捷键建议在 Windows“设置 > 辅助功能 > 键盘”里关闭。

## 开发

```powershell
dotnet build
dotnet run
```
