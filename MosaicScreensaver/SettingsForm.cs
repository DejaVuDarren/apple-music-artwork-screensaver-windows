using System.Reflection;

namespace MosaicScreensaver;

public sealed class SettingsForm : Form
{
    private readonly GroupBox sourceGroup;
    private readonly ComboBox artworkSource;
    private readonly TextBox artworkFolder;
    private readonly Button browseFolder;
    private readonly Label sourceHint;

    private readonly GroupBox animationGroup;
    private readonly RadioButton flip;
    private readonly RadioButton flow;

    private readonly GroupBox rowGroup;
    private readonly ComboBox rows;
    private readonly CheckBox allowDuplicates;

    private readonly GroupBox speedGroup;
    private readonly TrackBar speed;
    private readonly Label slowLabel;
    private readonly Label fastLabel;
    private readonly Label speedValueLabel;

    private readonly GroupBox securityGroup;
    private readonly CheckBox requireSignIn;
    private readonly Label securityHint;

    private readonly Label languageLabel;
    private readonly ComboBox languageSelector;
    private readonly Button saveButton;
    private readonly Button cancelButton;

    private readonly string versionLabel;
    private bool initializing;

    public SettingsForm()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        versionLabel = version is null ? "1.0.0" : $"{version.Major}.{version.Minor}.{version.Build}";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Microsoft YaHei UI", 9.5f);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Padding = new Padding(16);
        ClientSize = new Size(760, 598);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            BackColor = Color.White
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 178f));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 134f));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 168f));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        // Row 0: Artwork Source (spans both columns)
        sourceGroup = new GroupBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 10),
            Padding = new Padding(14, 10, 14, 10)
        };
        var sourceLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3
        };
        sourceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        sourceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148f));
        sourceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        sourceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
        sourceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        artworkSource = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 4, 8, 4)
        };
        artworkSource.Items.AddRange(new object[] { "", "", "" });
        artworkSource.SelectedIndexChanged += (_, _) => UpdateFolderControlsState();
        sourceLayout.Controls.Add(artworkSource, 0, 0);
        sourceLayout.SetColumnSpan(artworkSource, 2);

        artworkFolder = new TextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Margin = new Padding(0, 6, 8, 4)
        };
        browseFolder = new Button
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 4)
        };
        browseFolder.Click += (_, _) => ChooseFolder();
        sourceLayout.Controls.Add(artworkFolder, 0, 1);
        sourceLayout.Controls.Add(browseFolder, 1, 1);

        sourceHint = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = new Padding(0, 6, 0, 2)
        };
        sourceLayout.Controls.Add(sourceHint, 0, 2);
        sourceLayout.SetColumnSpan(sourceHint, 2);

        sourceGroup.Controls.Add(sourceLayout);
        root.Controls.Add(sourceGroup, 0, 0);
        root.SetColumnSpan(sourceGroup, 2);

        // Row 1 Col 0: Animation Effect
        animationGroup = new GroupBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 8, 10),
            Padding = new Padding(14, 10, 14, 10)
        };
        var animLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        animLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        animLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        flip = new RadioButton { Dock = DockStyle.Fill, AutoSize = false };
        flow = new RadioButton { Dock = DockStyle.Fill, AutoSize = false };
        animLayout.Controls.Add(flip, 0, 0);
        animLayout.Controls.Add(flow, 0, 1);
        animationGroup.Controls.Add(animLayout);
        root.Controls.Add(animationGroup, 0, 1);

        // Row 1 Col 1: Row Count & Duplicate toggle
        rowGroup = new GroupBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8, 0, 0, 10),
            Padding = new Padding(14, 10, 14, 10)
        };
        var rowLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        rowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        rowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        rows = new ComboBox
        {
            Dock = DockStyle.Fill,
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        rows.Items.Add("");
        for (int i = 1; i <= 20; i++) rows.Items.Add("");
        allowDuplicates = new CheckBox
        {
            Dock = DockStyle.Fill,
            AutoSize = false
        };
        rowLayout.Controls.Add(rows, 0, 0);
        rowLayout.Controls.Add(allowDuplicates, 0, 1);
        rowGroup.Controls.Add(rowLayout);
        root.Controls.Add(rowGroup, 1, 1);

        // Row 2 Col 0: Animation Speed (separate non-overlapping labels to prevent DPI clipping)
        speedGroup = new GroupBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 8, 10),
            Padding = new Padding(14, 10, 14, 10)
        };
        var speedLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2
        };
        speedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
        speedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
        speedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
        speedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
        speedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        speed = new TrackBar
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            Minimum = 1,
            Maximum = 5,
            TickFrequency = 1,
            Height = 48,
            Margin = new Padding(0, 6, 0, 2)
        };
        speed.ValueChanged += (_, _) => UpdateSpeedValueLabel();
        speedLayout.Controls.Add(speed, 0, 0);
        speedLayout.SetColumnSpan(speed, 3);

        slowLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            Padding = new Padding(4, 6, 0, 0)
        };
        speedValueLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopCenter,
            Padding = new Padding(0, 6, 0, 0),
            ForeColor = Color.DimGray
        };
        fastLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopRight,
            Padding = new Padding(0, 6, 4, 0)
        };
        speedLayout.Controls.Add(slowLabel, 0, 1);
        speedLayout.Controls.Add(speedValueLabel, 1, 1);
        speedLayout.Controls.Add(fastLabel, 2, 1);
        speedGroup.Controls.Add(speedLayout);
        root.Controls.Add(speedGroup, 0, 2);

        // Row 2 Col 1: Sign-in Security
        securityGroup = new GroupBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8, 0, 0, 10),
            Padding = new Padding(14, 10, 14, 10)
        };
        var securityLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        securityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        securityLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        requireSignIn = new CheckBox
        {
            Dock = DockStyle.Fill,
            AutoSize = false
        };
        securityHint = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            Padding = new Padding(2, 6, 0, 0),
            ForeColor = Color.DimGray
        };
        securityLayout.Controls.Add(requireSignIn, 0, 0);
        securityLayout.Controls.Add(securityHint, 0, 1);
        securityGroup.Controls.Add(securityLayout);
        root.Controls.Add(securityGroup, 1, 2);

        // Row 3: Bottom bar (Language selector on left, Save/Cancel on right)
        var bottomBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Padding = new Padding(0, 8, 0, 0)
        };
        bottomBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottomBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140f));
        bottomBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        bottomBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210f));

        languageLabel = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 8, 0)
        };
        languageSelector = new ComboBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        languageSelector.Items.AddRange(new object[] { "简体中文", "English" });
        languageSelector.SelectedIndexChanged += (_, _) =>
        {
            if (!initializing) ApplyLanguage(languageSelector.SelectedIndex);
        };

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 0)
        };
        cancelButton = new Button { Size = new Size(92, 34), Margin = new Padding(8, 0, 0, 0) };
        cancelButton.Click += (_, _) => Close();
        saveButton = new Button { Size = new Size(92, 34), Margin = new Padding(0, 0, 0, 0) };
        saveButton.Click += (_, _) => SaveSettings();
        buttonPanel.Controls.Add(cancelButton);
        buttonPanel.Controls.Add(saveButton);

        bottomBar.Controls.Add(languageLabel, 0, 0);
        bottomBar.Controls.Add(languageSelector, 1, 0);
        bottomBar.Controls.Add(buttonPanel, 3, 0);
        root.Controls.Add(bottomBar, 0, 3);
        root.SetColumnSpan(bottomBar, 2);

        Controls.Add(root);
        AcceptButton = saveButton;
        CancelButton = cancelButton;

        initializing = true;
        if (SettingsManager.LoadAnimationType() == 1) flow.Checked = true;
        else flip.Checked = true;
        rows.SelectedIndex = SettingsManager.LoadRowCount();
        allowDuplicates.Checked = SettingsManager.LoadAllowDuplicates();
        speed.Value = SettingsManager.LoadFlipSpeed();
        requireSignIn.Checked = SettingsManager.LoadRequireSignIn();
        artworkFolder.Text = SettingsManager.LoadArtworkFolder();
        artworkSource.SelectedIndex = SettingsManager.LoadArtworkSource();
        int lang = SettingsManager.LoadLanguage();
        languageSelector.SelectedIndex = lang;
        initializing = false;

        ApplyLanguage(lang);
        UpdateFolderControlsState();
        UpdateSpeedValueLabel();
    }

    private bool IsEnglish => languageSelector.SelectedIndex == 1;

    private void ApplyLanguage(int lang)
    {
        bool en = lang == 1;
        int prevSource = artworkSource.SelectedIndex;
        int prevRows = rows.SelectedIndex;

        Text = en
            ? $"Apple Music Artwork Screensaver · Settings · v{versionLabel}"
            : $"类MAC专辑封面屏保 · 设置 · v{versionLabel}";

        sourceGroup.Text = en ? "Artwork Source" : "专辑封面来源";
        artworkSource.Items[0] = en ? "Apple Music local cache" : "Apple Music 本地缓存";
        artworkSource.Items[1] = en ? "Custom image folder" : "自选图片文件夹";
        artworkSource.Items[2] = en ? "Apple Music + image folder" : "Apple Music 与图片文件夹混合";
        artworkSource.SelectedIndex = prevSource >= 0 ? prevSource : 0;

        browseFolder.Text = en ? "Browse…" : "选择文件夹…";
        sourceHint.Text = en
            ? "Rescans the selected source on each launch; subfolders are included."
            : "每次启动时重新读取所选来源；图片文件夹包含子文件夹。";

        animationGroup.Text = en ? "Animation" : "动画效果";
        flip.Text = en ? "3D Flip" : "3D 翻转";
        flow.Text = en ? "Flow Left to Right" : "从左向右流动";

        rowGroup.Text = en ? "Display Layout" : "封面布局";
        rows.Items[0] = en ? "Auto" : "自动";
        for (int i = 1; i <= 20; i++)
        {
            rows.Items[i] = en ? $"{i} rows" : $"{i} 行";
        }
        rows.SelectedIndex = prevRows >= 0 ? prevRows : 0;
        allowDuplicates.Text = en ? "Allow duplicate artwork" : "允许重复显示封面";

        speedGroup.Text = en ? "Animation Speed" : "动画速度";
        slowLabel.Text = en ? "Slow" : "慢";
        fastLabel.Text = en ? "Fast" : "快";

        securityGroup.Text = en ? "Sign-in on Exit" : "退出屏保时的登录验证";
        requireSignIn.Text = en ? "Require Windows sign-in" : "要求使用 Windows 账户登录";
        securityHint.Text = en
            ? "Locks Windows when exiting full-screen mode and syncs the system screensaver setting."
            : "退出屏保时锁定 Windows，并同步系统的屏保登录选项。";

        languageLabel.Text = en ? "Language:" : "界面语言：";
        saveButton.Text = en ? "Save" : "保存";
        cancelButton.Text = en ? "Cancel" : "取消";

        UpdateSpeedValueLabel();
    }

    private void UpdateSpeedValueLabel()
    {
        speedValueLabel.Text = IsEnglish ? $"Level {speed.Value} / 5" : $"档位 {speed.Value} / 5";
    }

    private void UpdateFolderControlsState()
    {
        bool needsFolder = artworkSource.SelectedIndex != 0;
        artworkFolder.Enabled = needsFolder;
        browseFolder.Enabled = needsFolder;
    }

    private void ChooseFolder()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = IsEnglish
                ? "Select a folder containing album artwork images"
                : "选择存放专辑封面图片的文件夹",
            UseDescriptionForTitle = true,
            SelectedPath = Directory.Exists(artworkFolder.Text) ? artworkFolder.Text : string.Empty
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            artworkFolder.Text = dialog.SelectedPath;
    }

    private void SaveSettings()
    {
        if (artworkSource.SelectedIndex != 0 && !Directory.Exists(artworkFolder.Text))
        {
            MessageBox.Show(
                IsEnglish ? "Please select a valid image folder first." : "请先选择有效的图片文件夹。",
                IsEnglish ? "Artwork Source" : "专辑封面来源",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SettingsManager.SaveLanguage(languageSelector.SelectedIndex);
        SettingsManager.SaveArtworkFolder(artworkFolder.Text);
        SettingsManager.SaveArtworkSource(artworkSource.SelectedIndex);
        SettingsManager.SaveDisplayMode(0);
        SettingsManager.SaveAnimationType(flow.Checked ? 1 : 0);
        SettingsManager.SaveRowCount(rows.SelectedIndex);
        SettingsManager.SaveAllowDuplicates(allowDuplicates.Checked);
        SettingsManager.SaveFlipSpeed(speed.Value);
        SettingsManager.SaveRequireSignIn(requireSignIn.Checked);
        try
        {
            WindowsScreenSaverSecurity.SetEnabled(requireSignIn.Checked);
        }
        catch (Exception ex)
        {
            DiagnosticLog.Error("Failed to sync Windows screensaver security setting", ex);
            MessageBox.Show(
                IsEnglish
                    ? "The app's exit-lock setting was saved, but Windows could not be updated.\n" + ex.Message
                    : "本屏保的退出锁定选项已保存，但 Windows 系统选项未能同步。\n" + ex.Message,
                IsEnglish ? "Sign-in on Exit" : "屏保登录验证",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Close();
    }
}
