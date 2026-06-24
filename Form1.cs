namespace WinHotkeyBlocker;

public partial class Form1 : Form
{
    private readonly IReadOnlyList<ShortcutDefinition> _shortcuts;
    private readonly SettingsStore _settingsStore;
    private readonly KeyboardHook _keyboardHook;
    private AppSettings _settings;
    private bool _suppressEvents;

    public Form1()
    {
        InitializeComponent();

        _shortcuts = ShortcutCatalog.GetDefaultShortcuts();
        _settingsStore = new SettingsStore();
        _keyboardHook = new KeyboardHook();
        _settings = _settingsStore.Load();

        ConfigureUi();
        LoadSettingsIntoUi();
        PopulateShortcutList();
        ApplyHookState();
        UpdateStatus();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _settingsStore.Save(_settings);
        _keyboardHook.Dispose();
        base.OnFormClosing(e);
    }

    private void ConfigureUi()
    {
        categoryFilterComboBox.Items.Clear();
        categoryFilterComboBox.Items.Add("全部分类");

        foreach (string category in _shortcuts.Select(shortcut => shortcut.Category).Distinct().OrderBy(category => category))
        {
            categoryFilterComboBox.Items.Add(category);
        }

        categoryFilterComboBox.SelectedIndex = 0;
    }

    private void LoadSettingsIntoUi()
    {
        _suppressEvents = true;
        enableHookCheckBox.Checked = _settings.HookEnabled;
        _suppressEvents = false;
    }

    private void PopulateShortcutList()
    {
        _suppressEvents = true;
        shortcutListView.BeginUpdate();
        shortcutListView.Items.Clear();

        foreach (ShortcutDefinition shortcut in GetFilteredShortcuts())
        {
            var item = new ListViewItem(shortcut.DisplayName)
            {
                Checked = shortcut.Blockable && _settings.DisabledShortcutIds.Contains(shortcut.Id),
                Tag = shortcut,
                ForeColor = shortcut.Blockable ? SystemColors.WindowText : SystemColors.GrayText,
                ToolTipText = shortcut.Note
            };

            item.SubItems.Add(shortcut.Description);
            item.SubItems.Add(shortcut.Category);
            item.SubItems.Add(shortcut.Blockable ? "可拦截" : "系统保留");
            item.SubItems.Add(shortcut.Note);

            shortcutListView.Items.Add(item);
        }

        shortcutListView.EndUpdate();
        _suppressEvents = false;
        UpdateStatus();
    }

    private IEnumerable<ShortcutDefinition> GetFilteredShortcuts()
    {
        string query = searchTextBox.Text.Trim();
        string? category = categoryFilterComboBox.SelectedItem as string;

        return _shortcuts.Where(shortcut =>
            (category is null || category == "全部分类" || shortcut.Category == category) &&
            (query.Length == 0 ||
             shortcut.DisplayName.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
             shortcut.Description.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
             shortcut.Category.Contains(query, StringComparison.CurrentCultureIgnoreCase)));
    }

    private void ShortcutListView_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (_suppressEvents)
        {
            return;
        }

        var shortcut = (ShortcutDefinition)shortcutListView.Items[e.Index].Tag!;

        if (!shortcut.Blockable)
        {
            e.NewValue = CheckState.Unchecked;
            toolStripStatusLabel.Text = $"{shortcut.DisplayName} 是系统保留快捷键，普通程序无法可靠禁用。";
            return;
        }

        if (e.NewValue == CheckState.Checked)
        {
            _settings.DisabledShortcutIds.Add(shortcut.Id);
        }
        else
        {
            _settings.DisabledShortcutIds.Remove(shortcut.Id);
        }

        SaveAndApplySettings();
    }

    private void SearchTextBox_TextChanged(object? sender, EventArgs e)
    {
        PopulateShortcutList();
    }

    private void CategoryFilterComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressEvents)
        {
            PopulateShortcutList();
        }
    }

    private void EnableHookCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressEvents)
        {
            return;
        }

        _settings.HookEnabled = enableHookCheckBox.Checked;
        SaveAndApplySettings();
    }

    private void SelectVisibleButton_Click(object? sender, EventArgs e)
    {
        _suppressEvents = true;

        foreach (ListViewItem item in shortcutListView.Items)
        {
            var shortcut = (ShortcutDefinition)item.Tag!;

            if (!shortcut.Blockable)
            {
                continue;
            }

            _settings.DisabledShortcutIds.Add(shortcut.Id);
            item.Checked = true;
        }

        _suppressEvents = false;
        SaveAndApplySettings();
    }

    private void ClearVisibleButton_Click(object? sender, EventArgs e)
    {
        _suppressEvents = true;

        foreach (ListViewItem item in shortcutListView.Items)
        {
            var shortcut = (ShortcutDefinition)item.Tag!;
            _settings.DisabledShortcutIds.Remove(shortcut.Id);
            item.Checked = false;
        }

        _suppressEvents = false;
        SaveAndApplySettings();
    }

    private void ClearAllButton_Click(object? sender, EventArgs e)
    {
        _suppressEvents = true;
        _settings.DisabledShortcutIds.Clear();

        foreach (ListViewItem item in shortcutListView.Items)
        {
            item.Checked = false;
        }

        _suppressEvents = false;
        SaveAndApplySettings();
    }

    private void OpenSettingsFolderButton_Click(object? sender, EventArgs e)
    {
        SettingsStore.OpenSettingsFolder();
    }

    private void SaveAndApplySettings()
    {
        RemoveUnknownShortcutIds();
        _settingsStore.Save(_settings);
        ApplyHookState();
        UpdateStatus();
    }

    private void RemoveUnknownShortcutIds()
    {
        var knownIds = _shortcuts.Select(shortcut => shortcut.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        _settings.DisabledShortcutIds.RemoveWhere(id => !knownIds.Contains(id));
    }

    private void ApplyHookState()
    {
        ShortcutDefinition[] blockedShortcuts = _shortcuts
            .Where(shortcut => shortcut.Blockable && _settings.DisabledShortcutIds.Contains(shortcut.Id))
            .ToArray();

        _keyboardHook.SetBlockedShortcuts(blockedShortcuts);

        try
        {
            if (_settings.HookEnabled && blockedShortcuts.Length > 0)
            {
                _keyboardHook.Install();
            }
            else
            {
                _keyboardHook.Uninstall();
            }
        }
        catch (InvalidOperationException ex)
        {
            _settings.HookEnabled = false;
            _keyboardHook.Uninstall();

            _suppressEvents = true;
            enableHookCheckBox.Checked = false;
            _suppressEvents = false;

            MessageBox.Show(this, ex.Message, "无法启用拦截", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateStatus()
    {
        int selectedCount = _shortcuts.Count(shortcut => shortcut.Blockable && _settings.DisabledShortcutIds.Contains(shortcut.Id));
        int visibleCount = shortcutListView.Items.Count;

        selectedCountLabel.Text = $"已选择禁用：{selectedCount}";
        visibleCountLabel.Text = $"当前显示：{visibleCount}";

        toolStripStatusLabel.Text = (_settings.HookEnabled, selectedCount, _keyboardHook.IsInstalled) switch
        {
            (false, _, _) => "拦截已关闭。勾选项目会保存，但不会生效。",
            (true, 0, _) => "请选择要禁用的快捷键。",
            (true, > 0, true) => $"正在拦截 {selectedCount} 个快捷键。拦截管理员窗口时，请以管理员身份运行本程序。",
            _ => "未安装键盘钩子。"
        };
    }
}
