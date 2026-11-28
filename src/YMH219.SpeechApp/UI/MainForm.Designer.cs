namespace YMH219.SpeechApp.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer? components;

    private Panel pnlHeader = null!;
    private Label lblAppTitle = null!;
    private Label lblAppSubtitle = null!;
    private Panel pnlStatusBadge = null!;
    private Label lblStatusDot = null!;
    private Label lblActiveStatus = null!;

    private TabControl tabMain = null!;
    private TabPage tabTts = null!;
    private TabPage tabStt = null!;

    // TTS Controls
    private GroupBox grpTtsInput = null!;
    private RichTextBox rtbTtsText = null!;
    private Label lblTtsCharCount = null!;
    private ProgressBar prgTtsProgress = null!;
    private Label lblTtsCurrentWord = null!;

    private GroupBox grpTtsSettings = null!;
    private Label lblVoice = null!;
    private ComboBox cmbVoices = null!;
    private Label lblRate = null!;
    private TrackBar trkRate = null!;
    private Label lblRateValue = null!;
    private Label lblVolume = null!;
    private TrackBar trkVolume = null!;
    private Label lblVolumeValue = null!;

    private FlowLayoutPanel flpTtsButtons = null!;
    private Button btnTtsStart = null!;
    private Button btnTtsPauseResume = null!;
    private Button btnTtsStop = null!;
    private Button btnTtsClear = null!;
    private Button btnTtsLoadFile = null!;
    private Button btnTtsSaveFile = null!;

    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel tsslInfo = null!;
    private ToolStripStatusLabel tsslActiveMode = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            DisposeServices();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        pnlHeader = new Panel();
        lblAppTitle = new Label();
        lblAppSubtitle = new Label();
        pnlStatusBadge = new Panel();
        lblStatusDot = new Label();
        lblActiveStatus = new Label();

        tabMain = new TabControl();
        tabTts = new TabPage();
        tabStt = new TabPage();

        grpTtsInput = new GroupBox();
        rtbTtsText = new RichTextBox();
        lblTtsCharCount = new Label();
        prgTtsProgress = new ProgressBar();
        lblTtsCurrentWord = new Label();

        grpTtsSettings = new GroupBox();
        lblVoice = new Label();
        cmbVoices = new ComboBox();
        lblRate = new Label();
        trkRate = new TrackBar();
        lblRateValue = new Label();
        lblVolume = new Label();
        trkVolume = new TrackBar();
        lblVolumeValue = new Label();

        flpTtsButtons = new FlowLayoutPanel();
        btnTtsStart = new Button();
        btnTtsPauseResume = new Button();
        btnTtsStop = new Button();
        btnTtsClear = new Button();
        btnTtsLoadFile = new Button();
        btnTtsSaveFile = new Button();

        statusStrip = new StatusStrip();
        tsslInfo = new ToolStripStatusLabel();
        tsslActiveMode = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
        SuspendLayout();

        // Header Panel
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 76;
        pnlHeader.Padding = new Padding(20, 12, 20, 12);

        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(20, 12);
        lblAppTitle.Text = "YMH219 Ses & Metin Dönüşüm Stüdyosu";

        lblAppSubtitle.AutoSize = true;
        lblAppSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblAppSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
        lblAppSubtitle.Location = new Point(22, 42);
        lblAppSubtitle.Text = "Çift Yönlü Text-to-Speech (TTS) & Speech-to-Text (STT) Windows Forms Uygulaması";

        // Active Operation Status Badge
        pnlStatusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlStatusBadge.BackColor = Color.FromArgb(30, 41, 59);
        pnlStatusBadge.Location = new Point(748, 18);
        pnlStatusBadge.Size = new Size(216, 40);
        pnlStatusBadge.Padding = new Padding(10, 6, 10, 6);

        lblStatusDot.AutoSize = true;
        lblStatusDot.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblStatusDot.ForeColor = Color.FromArgb(34, 197, 94);
        lblStatusDot.Location = new Point(12, 8);
        lblStatusDot.Text = "●";

        lblActiveStatus.AutoSize = false;
        lblActiveStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblActiveStatus.ForeColor = Color.White;
        lblActiveStatus.Location = new Point(34, 9);
        lblActiveStatus.Size = new Size(172, 22);
        lblActiveStatus.Text = "Hazır (Beklemede)";
        lblActiveStatus.TextAlign = ContentAlignment.MiddleLeft;

        pnlStatusBadge.Controls.Add(lblStatusDot);
        pnlStatusBadge.Controls.Add(lblActiveStatus);

        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Controls.Add(lblAppSubtitle);
        pnlHeader.Controls.Add(pnlStatusBadge);

        // Main TabControl
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        tabMain.Padding = new Point(16, 8);

        tabTts.BackColor = Color.FromArgb(248, 250, 252);
        tabTts.Padding = new Padding(16);
        tabTts.Text = "  Metinden Sese (Text-to-Speech)  ";

        tabStt.BackColor = Color.FromArgb(248, 250, 252);
        tabStt.Padding = new Padding(16);
        tabStt.Text = "  Sesten Metne (Speech-to-Text)  ";

        // TTS Controls Layout
        grpTtsSettings.Dock = DockStyle.Top;
        grpTtsSettings.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpTtsSettings.ForeColor = Color.FromArgb(30, 41, 59);
        grpTtsSettings.Height = 112;
        grpTtsSettings.Text = "Seslendirme Ayarları";

        lblVoice.AutoSize = true;
        lblVoice.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblVoice.Location = new Point(16, 32);
        lblVoice.Text = "Ses Seçimi:";

        cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoices.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        cmbVoices.Location = new Point(100, 29);
        cmbVoices.Size = new Size(340, 25);

        lblRate.AutoSize = true;
        lblRate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblRate.Location = new Point(468, 32);
        lblRate.Text = "Okuma Hızı:";

        trkRate.Location = new Point(552, 26);
        trkRate.Maximum = 10;
        trkRate.Minimum = -10;
        trkRate.Size = new Size(165, 45);
        trkRate.TickFrequency = 2;
        trkRate.Value = 0;

        lblRateValue.AutoSize = true;
        lblRateValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRateValue.ForeColor = Color.FromArgb(37, 99, 235);
        lblRateValue.Location = new Point(722, 32);
        lblRateValue.Text = "0 (Normal)";

        lblVolume.AutoSize = true;
        lblVolume.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblVolume.Location = new Point(16, 72);
        lblVolume.Text = "Ses Seviyesi:";

        trkVolume.Location = new Point(100, 66);
        trkVolume.Maximum = 100;
        trkVolume.Minimum = 0;
        trkVolume.Size = new Size(260, 45);
        trkVolume.TickFrequency = 10;
        trkVolume.Value = 100;

        lblVolumeValue.AutoSize = true;
        lblVolumeValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblVolumeValue.ForeColor = Color.FromArgb(37, 99, 235);
        lblVolumeValue.Location = new Point(368, 72);
        lblVolumeValue.Text = "%100";

        grpTtsSettings.Controls.AddRange(new Control[]
        {
            lblVoice, cmbVoices, lblRate, trkRate, lblRateValue,
            lblVolume, trkVolume, lblVolumeValue
        });

        // TTS Action Buttons
        flpTtsButtons.Dock = DockStyle.Bottom;
        flpTtsButtons.Height = 52;
        flpTtsButtons.Padding = new Padding(0, 8, 0, 0);

        ConfigureButton(btnTtsStart, "▶ Başlat (Oku)", Color.FromArgb(37, 99, 235), Color.White, 138);
        ConfigureButton(btnTtsPauseResume, "⏸ Duraklat", Color.FromArgb(217, 119, 6), Color.White, 126);
        btnTtsPauseResume.Enabled = false;
        ConfigureButton(btnTtsStop, "⏹ Durdur", Color.FromArgb(220, 38, 38), Color.White, 112);
        btnTtsStop.Enabled = false;
        ConfigureButton(btnTtsClear, "🗑 Temizle", Color.FromArgb(100, 116, 139), Color.White, 112);
        ConfigureButton(btnTtsLoadFile, "📂 .txt Yükle", Color.FromArgb(15, 118, 110), Color.White, 126);
        ConfigureButton(btnTtsSaveFile, "💾 .txt Kaydet", Color.FromArgb(51, 65, 85), Color.White, 128);

        flpTtsButtons.Controls.AddRange(new Control[]
        {
            btnTtsStart, btnTtsPauseResume, btnTtsStop, btnTtsClear, btnTtsLoadFile, btnTtsSaveFile
        });

        // TTS Input Group
        grpTtsInput.Dock = DockStyle.Fill;
        grpTtsInput.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpTtsInput.ForeColor = Color.FromArgb(30, 41, 59);
        grpTtsInput.Padding = new Padding(12);
        grpTtsInput.Text = "Seslendirilecek Metin";

        rtbTtsText.BorderStyle = BorderStyle.FixedSingle;
        rtbTtsText.Dock = DockStyle.Fill;
        rtbTtsText.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        rtbTtsText.Text = "Merhaba! YMH219 Nesne Tabanlı Programlama dersi kapsamında geliştirilen çift yönlü ses ve metin dönüşüm uygulamasına hoş geldiniz.";

        var pnlTtsFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 46,
            Padding = new Padding(0, 8, 0, 0)
        };

        prgTtsProgress.Dock = DockStyle.Top;
        prgTtsProgress.Height = 14;
        prgTtsProgress.Maximum = 100;
        prgTtsProgress.Value = 0;

        lblTtsCurrentWord.AutoSize = true;
        lblTtsCurrentWord.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblTtsCurrentWord.ForeColor = Color.FromArgb(71, 85, 105);
        lblTtsCurrentWord.Location = new Point(0, 26);
        lblTtsCurrentWord.Text = "Okunan kelime: -";

        lblTtsCharCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTtsCharCount.AutoSize = false;
        lblTtsCharCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblTtsCharCount.ForeColor = Color.FromArgb(71, 85, 105);
        lblTtsCharCount.Location = new Point(620, 26);
        lblTtsCharCount.Size = new Size(280, 18);
        lblTtsCharCount.Text = "0 karakter | 0 kelime";
        lblTtsCharCount.TextAlign = ContentAlignment.MiddleRight;

        pnlTtsFooter.Controls.Add(prgTtsProgress);
        pnlTtsFooter.Controls.Add(lblTtsCurrentWord);
        pnlTtsFooter.Controls.Add(lblTtsCharCount);

        grpTtsInput.Controls.Add(rtbTtsText);
        grpTtsInput.Controls.Add(pnlTtsFooter);

        tabTts.Controls.Add(grpTtsInput);
        tabTts.Controls.Add(grpTtsSettings);
        tabTts.Controls.Add(flpTtsButtons);

        tabMain.TabPages.Add(tabTts);
        tabMain.TabPages.Add(tabStt);

        // Status Strip
        statusStrip.BackColor = Color.FromArgb(241, 245, 249);
        statusStrip.SizingGrip = false;

        tsslInfo.Spring = true;
        tsslInfo.Text = "Uygulama hazır. Bir işlem seçebilirsiniz.";
        tsslInfo.TextAlign = ContentAlignment.MiddleLeft;

        tsslActiveMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        tsslActiveMode.ForeColor = Color.FromArgb(15, 23, 42);
        tsslActiveMode.Text = "Aktif İşlem: Yok";

        statusStrip.Items.AddRange(new ToolStripItem[] { tsslInfo, tsslActiveMode });

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(984, 660);
        MinimumSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Speech-to-Text & Text-to-Speech Uygulaması";

        Controls.Add(tabMain);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);

        ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void ConfigureButton(Button button, string text, Color backColor, Color foreColor, int width)
    {
        button.BackColor = backColor;
        button.Cursor = Cursors.Hand;
        button.FlatAppearance.BorderSize = 0;
        button.FlatStyle = FlatStyle.Flat;
        button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        button.ForeColor = foreColor;
        button.Margin = new Padding(0, 0, 10, 0);
        button.Size = new Size(width, 38);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }
}
