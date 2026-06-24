namespace WinHotkeyBlocker;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayoutPanel;
    private TableLayoutPanel headerLayoutPanel;
    private Label titleLabel;
    private Label subtitleLabel;
    private TableLayoutPanel filterLayoutPanel;
    private TextBox searchTextBox;
    private ComboBox categoryFilterComboBox;
    private CheckBox enableHookCheckBox;
    private FlowLayoutPanel actionButtonPanel;
    private Button selectVisibleButton;
    private Button clearVisibleButton;
    private Button clearAllButton;
    private Button openSettingsFolderButton;
    private ListView shortcutListView;
    private ColumnHeader shortcutColumnHeader;
    private ColumnHeader descriptionColumnHeader;
    private ColumnHeader categoryColumnHeader;
    private ColumnHeader statusColumnHeader;
    private ColumnHeader noteColumnHeader;
    private Panel summaryPanel;
    private Label selectedCountLabel;
    private Label visibleCountLabel;
    private Label limitationLabel;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel toolStripStatusLabel;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayoutPanel = new TableLayoutPanel();
        headerLayoutPanel = new TableLayoutPanel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        filterLayoutPanel = new TableLayoutPanel();
        searchTextBox = new TextBox();
        categoryFilterComboBox = new ComboBox();
        enableHookCheckBox = new CheckBox();
        actionButtonPanel = new FlowLayoutPanel();
        selectVisibleButton = new Button();
        clearVisibleButton = new Button();
        clearAllButton = new Button();
        openSettingsFolderButton = new Button();
        shortcutListView = new ListView();
        shortcutColumnHeader = new ColumnHeader();
        descriptionColumnHeader = new ColumnHeader();
        categoryColumnHeader = new ColumnHeader();
        statusColumnHeader = new ColumnHeader();
        noteColumnHeader = new ColumnHeader();
        summaryPanel = new Panel();
        selectedCountLabel = new Label();
        visibleCountLabel = new Label();
        limitationLabel = new Label();
        statusStrip = new StatusStrip();
        toolStripStatusLabel = new ToolStripStatusLabel();
        rootLayoutPanel.SuspendLayout();
        headerLayoutPanel.SuspendLayout();
        filterLayoutPanel.SuspendLayout();
        actionButtonPanel.SuspendLayout();
        summaryPanel.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayoutPanel
        // 
        rootLayoutPanel.ColumnCount = 1;
        rootLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayoutPanel.Controls.Add(headerLayoutPanel, 0, 0);
        rootLayoutPanel.Controls.Add(filterLayoutPanel, 0, 1);
        rootLayoutPanel.Controls.Add(actionButtonPanel, 0, 2);
        rootLayoutPanel.Controls.Add(shortcutListView, 0, 3);
        rootLayoutPanel.Controls.Add(summaryPanel, 0, 4);
        rootLayoutPanel.Controls.Add(statusStrip, 0, 5);
        rootLayoutPanel.Dock = DockStyle.Fill;
        rootLayoutPanel.Location = new Point(0, 0);
        rootLayoutPanel.Name = "rootLayoutPanel";
        rootLayoutPanel.Padding = new Padding(14, 12, 14, 0);
        rootLayoutPanel.RowCount = 6;
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        rootLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        rootLayoutPanel.Size = new Size(1120, 720);
        rootLayoutPanel.TabIndex = 0;
        // 
        // headerLayoutPanel
        // 
        headerLayoutPanel.ColumnCount = 1;
        headerLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayoutPanel.Controls.Add(titleLabel, 0, 0);
        headerLayoutPanel.Controls.Add(subtitleLabel, 0, 1);
        headerLayoutPanel.Dock = DockStyle.Fill;
        headerLayoutPanel.Location = new Point(17, 15);
        headerLayoutPanel.Name = "headerLayoutPanel";
        headerLayoutPanel.RowCount = 2;
        headerLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        headerLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        headerLayoutPanel.Size = new Size(1086, 60);
        headerLayoutPanel.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
        titleLabel.Location = new Point(0, 0);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(1086, 32);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Windows 快捷键禁用器";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.ForeColor = SystemColors.GrayText;
        subtitleLabel.Location = new Point(0, 32);
        subtitleLabel.Margin = new Padding(0);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(1086, 26);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "勾选要拦截的快捷键。本工具使用全局键盘钩子，只有程序运行时生效。";
        subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // filterLayoutPanel
        // 
        filterLayoutPanel.ColumnCount = 3;
        filterLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        filterLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        filterLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        filterLayoutPanel.Controls.Add(searchTextBox, 0, 0);
        filterLayoutPanel.Controls.Add(categoryFilterComboBox, 1, 0);
        filterLayoutPanel.Controls.Add(enableHookCheckBox, 2, 0);
        filterLayoutPanel.Dock = DockStyle.Fill;
        filterLayoutPanel.Location = new Point(14, 78);
        filterLayoutPanel.Margin = new Padding(0);
        filterLayoutPanel.Name = "filterLayoutPanel";
        filterLayoutPanel.RowCount = 1;
        filterLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterLayoutPanel.Size = new Size(1092, 42);
        filterLayoutPanel.TabIndex = 1;
        // 
        // searchTextBox
        // 
        searchTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        searchTextBox.Location = new Point(3, 7);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "搜索快捷键、功能或分类";
        searchTextBox.Size = new Size(594, 28);
        searchTextBox.TabIndex = 0;
        searchTextBox.TextChanged += SearchTextBox_TextChanged;
        // 
        // categoryFilterComboBox
        // 
        categoryFilterComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        categoryFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryFilterComboBox.FormattingEnabled = true;
        categoryFilterComboBox.Location = new Point(603, 7);
        categoryFilterComboBox.Name = "categoryFilterComboBox";
        categoryFilterComboBox.Size = new Size(267, 28);
        categoryFilterComboBox.TabIndex = 1;
        categoryFilterComboBox.SelectedIndexChanged += CategoryFilterComboBox_SelectedIndexChanged;
        // 
        // enableHookCheckBox
        // 
        enableHookCheckBox.Anchor = AnchorStyles.Left;
        enableHookCheckBox.AutoSize = true;
        enableHookCheckBox.Checked = true;
        enableHookCheckBox.CheckState = CheckState.Checked;
        enableHookCheckBox.Location = new Point(876, 9);
        enableHookCheckBox.Name = "enableHookCheckBox";
        enableHookCheckBox.Size = new Size(91, 24);
        enableHookCheckBox.TabIndex = 2;
        enableHookCheckBox.Text = "启用拦截";
        enableHookCheckBox.UseVisualStyleBackColor = true;
        enableHookCheckBox.CheckedChanged += EnableHookCheckBox_CheckedChanged;
        // 
        // actionButtonPanel
        // 
        actionButtonPanel.Controls.Add(selectVisibleButton);
        actionButtonPanel.Controls.Add(clearVisibleButton);
        actionButtonPanel.Controls.Add(clearAllButton);
        actionButtonPanel.Controls.Add(openSettingsFolderButton);
        actionButtonPanel.Dock = DockStyle.Fill;
        actionButtonPanel.Location = new Point(14, 120);
        actionButtonPanel.Margin = new Padding(0);
        actionButtonPanel.Name = "actionButtonPanel";
        actionButtonPanel.Padding = new Padding(0, 4, 0, 0);
        actionButtonPanel.Size = new Size(1092, 42);
        actionButtonPanel.TabIndex = 2;
        // 
        // selectVisibleButton
        // 
        selectVisibleButton.AutoSize = true;
        selectVisibleButton.Location = new Point(3, 7);
        selectVisibleButton.Name = "selectVisibleButton";
        selectVisibleButton.Size = new Size(98, 30);
        selectVisibleButton.TabIndex = 0;
        selectVisibleButton.Text = "全选当前";
        selectVisibleButton.UseVisualStyleBackColor = true;
        selectVisibleButton.Click += SelectVisibleButton_Click;
        // 
        // clearVisibleButton
        // 
        clearVisibleButton.AutoSize = true;
        clearVisibleButton.Location = new Point(107, 7);
        clearVisibleButton.Name = "clearVisibleButton";
        clearVisibleButton.Size = new Size(98, 30);
        clearVisibleButton.TabIndex = 1;
        clearVisibleButton.Text = "清空当前";
        clearVisibleButton.UseVisualStyleBackColor = true;
        clearVisibleButton.Click += ClearVisibleButton_Click;
        // 
        // clearAllButton
        // 
        clearAllButton.AutoSize = true;
        clearAllButton.Location = new Point(211, 7);
        clearAllButton.Name = "clearAllButton";
        clearAllButton.Size = new Size(82, 30);
        clearAllButton.TabIndex = 2;
        clearAllButton.Text = "清空全部";
        clearAllButton.UseVisualStyleBackColor = true;
        clearAllButton.Click += ClearAllButton_Click;
        // 
        // openSettingsFolderButton
        // 
        openSettingsFolderButton.AutoSize = true;
        openSettingsFolderButton.Location = new Point(299, 7);
        openSettingsFolderButton.Name = "openSettingsFolderButton";
        openSettingsFolderButton.Size = new Size(116, 30);
        openSettingsFolderButton.TabIndex = 3;
        openSettingsFolderButton.Text = "打开配置目录";
        openSettingsFolderButton.UseVisualStyleBackColor = true;
        openSettingsFolderButton.Click += OpenSettingsFolderButton_Click;
        // 
        // shortcutListView
        // 
        shortcutListView.CheckBoxes = true;
        shortcutListView.Columns.AddRange(new ColumnHeader[] { shortcutColumnHeader, descriptionColumnHeader, categoryColumnHeader, statusColumnHeader, noteColumnHeader });
        shortcutListView.Dock = DockStyle.Fill;
        shortcutListView.FullRowSelect = true;
        shortcutListView.GridLines = true;
        shortcutListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        shortcutListView.Location = new Point(17, 165);
        shortcutListView.MultiSelect = false;
        shortcutListView.Name = "shortcutListView";
        shortcutListView.ShowItemToolTips = true;
        shortcutListView.Size = new Size(1086, 462);
        shortcutListView.TabIndex = 3;
        shortcutListView.UseCompatibleStateImageBehavior = false;
        shortcutListView.View = View.Details;
        shortcutListView.ItemCheck += ShortcutListView_ItemCheck;
        // 
        // shortcutColumnHeader
        // 
        shortcutColumnHeader.Text = "快捷键";
        shortcutColumnHeader.Width = 170;
        // 
        // descriptionColumnHeader
        // 
        descriptionColumnHeader.Text = "功能";
        descriptionColumnHeader.Width = 370;
        // 
        // categoryColumnHeader
        // 
        categoryColumnHeader.Text = "分类";
        categoryColumnHeader.Width = 120;
        // 
        // statusColumnHeader
        // 
        statusColumnHeader.Text = "状态";
        statusColumnHeader.Width = 100;
        // 
        // noteColumnHeader
        // 
        noteColumnHeader.Text = "说明";
        noteColumnHeader.Width = 300;
        // 
        // summaryPanel
        // 
        summaryPanel.Controls.Add(selectedCountLabel);
        summaryPanel.Controls.Add(visibleCountLabel);
        summaryPanel.Controls.Add(limitationLabel);
        summaryPanel.Dock = DockStyle.Fill;
        summaryPanel.Location = new Point(17, 633);
        summaryPanel.Name = "summaryPanel";
        summaryPanel.Size = new Size(1086, 60);
        summaryPanel.TabIndex = 4;
        // 
        // selectedCountLabel
        // 
        selectedCountLabel.AutoSize = true;
        selectedCountLabel.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        selectedCountLabel.Location = new Point(0, 5);
        selectedCountLabel.Name = "selectedCountLabel";
        selectedCountLabel.Size = new Size(104, 19);
        selectedCountLabel.TabIndex = 0;
        selectedCountLabel.Text = "已选择禁用：0";
        // 
        // visibleCountLabel
        // 
        visibleCountLabel.AutoSize = true;
        visibleCountLabel.Location = new Point(160, 5);
        visibleCountLabel.Name = "visibleCountLabel";
        visibleCountLabel.Size = new Size(84, 20);
        visibleCountLabel.TabIndex = 1;
        visibleCountLabel.Text = "当前显示：0";
        // 
        // limitationLabel
        // 
        limitationLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        limitationLabel.ForeColor = SystemColors.GrayText;
        limitationLabel.Location = new Point(0, 31);
        limitationLabel.Name = "limitationLabel";
        limitationLabel.Size = new Size(1086, 24);
        limitationLabel.TabIndex = 2;
        limitationLabel.Text = "限制：无法动态枚举 Windows 内部所有快捷键；长按类辅助功能快捷键请在系统设置中关闭；锁屏、安全注意序列等系统保留项不可可靠拦截。";
        // 
        // statusStrip
        // 
        statusStrip.Dock = DockStyle.Fill;
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
        statusStrip.Location = new Point(14, 696);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1092, 24);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 5;
        // 
        // toolStripStatusLabel
        // 
        toolStripStatusLabel.Name = "toolStripStatusLabel";
        toolStripStatusLabel.Size = new Size(39, 19);
        toolStripStatusLabel.Text = "就绪";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 720);
        Controls.Add(rootLayoutPanel);
        Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(880, 560);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Windows 快捷键禁用器";
        rootLayoutPanel.ResumeLayout(false);
        rootLayoutPanel.PerformLayout();
        headerLayoutPanel.ResumeLayout(false);
        headerLayoutPanel.PerformLayout();
        filterLayoutPanel.ResumeLayout(false);
        filterLayoutPanel.PerformLayout();
        actionButtonPanel.ResumeLayout(false);
        actionButtonPanel.PerformLayout();
        summaryPanel.ResumeLayout(false);
        summaryPanel.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
