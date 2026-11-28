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

        statusStrip = new StatusStrip();
        tsslInfo = new ToolStripStatusLabel();
        tsslActiveMode = new ToolStripStatusLabel();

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

        ResumeLayout(false);
        PerformLayout();
    }
}
