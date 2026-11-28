#nullable enable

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

    // STT Controls
    private GroupBox grpSttConfig = null!;
    private Label lblRecognizer = null!;
    private ComboBox cmbRecognizers = null!;
    private Label lblMicLevel = null!;
    private ProgressBar prgMicLevel = null!;
    private Label lblHypothesis = null!;

    private SplitContainer splitStt = null!;
    private GroupBox grpSttTranscript = null!;
    private RichTextBox rtbSttTranscript = null!;
    private GroupBox grpSttHistory = null!;
    private ListView lvSttHistory = null!;

    private FlowLayoutPanel flpSttButtons = null!;
    private Button btnSttStart = null!;
    private Button btnSttStop = null!;
    private Button btnSttClear = null!;
    private Button btnSttSaveTranscript = null!;
    private Button btnSttSaveHistory = null!;
    private Button btnSttSendToTts = null!;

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

        grpSttConfig = new GroupBox();
        lblRecognizer = new Label();
        cmbRecognizers = new ComboBox();
        lblMicLevel = new Label();
        prgMicLevel = new ProgressBar();
        lblHypothesis = new Label();

        splitStt = new SplitContainer();
        grpSttTranscript = new GroupBox();
        rtbSttTranscript = new RichTextBox();
        grpSttHistory = new GroupBox();
        lvSttHistory = new ListView();

        flpSttButtons = new FlowLayoutPanel();
        btnSttStart = new Button();
        btnSttStop = new Button();
        btnSttClear = new Button();
        btnSttSaveTranscript = new Button();
        btnSttSaveHistory = new Button();
        btnSttSendToTts = new Button();

        statusStrip = new StatusStrip();
        tsslInfo = new ToolStripStatusLabel();
        tsslActiveMode = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitStt).BeginInit();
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
        lblAppTitle.UseMnemonic = false;
        lblAppTitle.Text = "YMH219 Ses & Metin Dönüşüm Stüdyosu";

        lblAppSubtitle.AutoSize = true;
        lblAppSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblAppSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
        lblAppSubtitle.Location = new Point(22, 42);
        lblAppSubtitle.UseMnemonic = false;
        lblAppSubtitle.Text = "Çift Yönlü Text-to-Speech (TTS) & Speech-to-Text (STT) Windows Forms Uygulaması";

        // Active Operation Status Badge
        pnlStatusBadge.BackColor = Color.FromArgb(30, 41, 59);
        pnlStatusBadge.Dock = DockStyle.Right;
        pnlStatusBadge.Size = new Size(228, 52);
        pnlStatusBadge.Padding = new Padding(10, 6, 10, 6);

        lblStatusDot.AutoSize = true;
        lblStatusDot.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblStatusDot.ForeColor = Color.FromArgb(34, 197, 94);
        lblStatusDot.Location = new Point(14, 13);
        lblStatusDot.Text = "●";

        lblActiveStatus.AutoSize = false;
        lblActiveStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblActiveStatus.ForeColor = Color.White;
        lblActiveStatus.Location = new Point(36, 14);
        lblActiveStatus.Size = new Size(182, 24);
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

        // ---------------- TTS TAB ----------------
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

        lblTtsCharCount.Dock = DockStyle.Right;
        lblTtsCharCount.AutoSize = false;
        lblTtsCharCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblTtsCharCount.ForeColor = Color.FromArgb(71, 85, 105);
        lblTtsCharCount.Padding = new Padding(0, 10, 0, 0);
        lblTtsCharCount.Size = new Size(240, 24);
        lblTtsCharCount.Text = "0 karakter | 0 kelime";
        lblTtsCharCount.TextAlign = ContentAlignment.BottomRight;

        pnlTtsFooter.Controls.Add(prgTtsProgress);
        pnlTtsFooter.Controls.Add(lblTtsCurrentWord);
        pnlTtsFooter.Controls.Add(lblTtsCharCount);

        grpTtsInput.Controls.Add(rtbTtsText);
        grpTtsInput.Controls.Add(pnlTtsFooter);

        tabTts.Controls.Add(grpTtsInput);
        tabTts.Controls.Add(grpTtsSettings);
        tabTts.Controls.Add(flpTtsButtons);

        // ---------------- STT TAB ----------------
        grpSttConfig.Dock = DockStyle.Top;
        grpSttConfig.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpSttConfig.ForeColor = Color.FromArgb(30, 41, 59);
        grpSttConfig.Height = 98;
        grpSttConfig.Text = "Mikrofon ve Konuşma Tanıma Ayarları";

        lblRecognizer.AutoSize = true;
        lblRecognizer.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblRecognizer.Location = new Point(16, 30);
        lblRecognizer.Text = "Tanıma Motoru:";

        cmbRecognizers.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRecognizers.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        cmbRecognizers.Location = new Point(125, 27);
        cmbRecognizers.Size = new Size(365, 25);

        lblMicLevel.AutoSize = true;
        lblMicLevel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblMicLevel.Location = new Point(512, 30);
        lblMicLevel.Text = "Mikrofon Seviyesi:";

        prgMicLevel.Location = new Point(635, 28);
        prgMicLevel.Maximum = 100;
        prgMicLevel.Size = new Size(280, 22);
        prgMicLevel.Value = 0;

        lblHypothesis.AutoSize = true;
        lblHypothesis.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblHypothesis.ForeColor = Color.FromArgb(71, 85, 105);
        lblHypothesis.Location = new Point(16, 65);
        lblHypothesis.Text = "Canlı algılama: Mikrofon başlatılmayı bekliyor...";

        grpSttConfig.Controls.AddRange(new Control[]
        {
            lblRecognizer, cmbRecognizers, lblMicLevel, prgMicLevel, lblHypothesis
        });

        flpSttButtons.Dock = DockStyle.Bottom;
        flpSttButtons.Height = 52;
        flpSttButtons.Padding = new Padding(0, 8, 0, 0);

        ConfigureButton(btnSttStart, "🎤 Dinlemeyi Başlat", Color.FromArgb(22, 163, 74), Color.White, 162);
        ConfigureButton(btnSttStop, "⏹ Durdur", Color.FromArgb(220, 38, 38), Color.White, 108);
        btnSttStop.Enabled = false;
        ConfigureButton(btnSttClear, "🗑 Temizle", Color.FromArgb(100, 116, 139), Color.White, 108);
        ConfigureButton(btnSttSaveTranscript, "💾 Metni Kaydet", Color.FromArgb(37, 99, 235), Color.White, 140);
        ConfigureButton(btnSttSaveHistory, "🕒 Kayıtları Kaydet", Color.FromArgb(15, 118, 110), Color.White, 152);
        ConfigureButton(btnSttSendToTts, "🔊 TTS'e Aktar", Color.FromArgb(124, 58, 237), Color.White, 132);

        flpSttButtons.Controls.AddRange(new Control[]
        {
            btnSttStart, btnSttStop, btnSttClear, btnSttSaveTranscript, btnSttSaveHistory, btnSttSendToTts
        });

        splitStt.Dock = DockStyle.Fill;
        splitStt.Orientation = Orientation.Vertical;
        splitStt.Size = new Size(920, 360);
        splitStt.SplitterDistance = 460;
        splitStt.SplitterWidth = 8;

        grpSttTranscript.Dock = DockStyle.Fill;
        grpSttTranscript.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpSttTranscript.ForeColor = Color.FromArgb(30, 41, 59);
        grpSttTranscript.Padding = new Padding(10);
        grpSttTranscript.Text = "Dönüştürülen Metin (Transcript)";

        rtbSttTranscript.BorderStyle = BorderStyle.FixedSingle;
        rtbSttTranscript.Dock = DockStyle.Fill;
        rtbSttTranscript.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        rtbSttTranscript.ReadOnly = false;

        grpSttTranscript.Controls.Add(rtbSttTranscript);

        grpSttHistory.Dock = DockStyle.Fill;
        grpSttHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpSttHistory.ForeColor = Color.FromArgb(30, 41, 59);
        grpSttHistory.Padding = new Padding(10);
        grpSttHistory.Text = "Zaman Damgalı Konuşma Kayıtları";

        lvSttHistory.BorderStyle = BorderStyle.FixedSingle;
        lvSttHistory.Dock = DockStyle.Fill;
        lvSttHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lvSttHistory.FullRowSelect = true;
        lvSttHistory.GridLines = true;
        lvSttHistory.View = View.Details;
        lvSttHistory.Columns.Add("Saat", 76);
        lvSttHistory.Columns.Add("Güven", 64);
        lvSttHistory.Columns.Add("Tanınan İfade", 280);

        grpSttHistory.Controls.Add(lvSttHistory);

        splitStt.Panel1.Controls.Add(grpSttTranscript);
        splitStt.Panel2.Controls.Add(grpSttHistory);

        tabStt.Controls.Add(splitStt);
        tabStt.Controls.Add(grpSttConfig);
        tabStt.Controls.Add(flpSttButtons);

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
        ((System.ComponentModel.ISupportInitialize)splitStt).EndInit();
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
