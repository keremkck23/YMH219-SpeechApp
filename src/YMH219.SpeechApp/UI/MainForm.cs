using YMH219.SpeechApp.Models;
using YMH219.SpeechApp.Services;

namespace YMH219.SpeechApp.UI;

public partial class MainForm : Form
{
    private readonly ITextToSpeechService _ttsService;
    private readonly ISpeechToTextService _sttService;
    private readonly TextFileService _fileService;

    public MainForm(int initialTabIndex = 0)
    {
        InitializeComponent();

        _ttsService = new TextToSpeechService();
        _sttService = new SpeechToTextService();
        _fileService = new TextFileService();

        InitializeTts();
        InitializeStt();

        if (initialTabIndex >= 0 && initialTabIndex < tabMain.TabPages.Count)
        {
            tabMain.SelectedIndex = initialTabIndex;
        }

        UpdateActiveOperationStatus(SpeechOperationState.Idle, "Uygulama hazır. Metinden sese veya sesten metne işlem başlatabilirsiniz.");
    }

    private void UpdateActiveOperationStatus(SpeechOperationState state, string detailMessage)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => UpdateActiveOperationStatus(state, detailMessage));
            return;
        }

        switch (state)
        {
            case SpeechOperationState.Speaking:
                pnlStatusBadge.BackColor = Color.FromArgb(22, 101, 52);
                lblStatusDot.ForeColor = Color.FromArgb(134, 239, 172);
                lblActiveStatus.Text = "Metin Okunuyor (TTS)";
                tsslActiveMode.Text = "Aktif İşlem: Text-to-Speech (Okuyor)";
                break;

            case SpeechOperationState.Paused:
                pnlStatusBadge.BackColor = Color.FromArgb(146, 64, 14);
                lblStatusDot.ForeColor = Color.FromArgb(253, 224, 71);
                lblActiveStatus.Text = "Okuma Duraklatıldı";
                tsslActiveMode.Text = "Aktif İşlem: Text-to-Speech (Duraklatıldı)";
                break;

            case SpeechOperationState.Listening:
                pnlStatusBadge.BackColor = Color.FromArgb(153, 27, 27);
                lblStatusDot.ForeColor = Color.FromArgb(252, 165, 165);
                lblActiveStatus.Text = "Mikrofon Dinleniyor (STT)";
                tsslActiveMode.Text = "Aktif İşlem: Speech-to-Text (Dinliyor)";
                break;

            case SpeechOperationState.Error:
                pnlStatusBadge.BackColor = Color.FromArgb(127, 29, 29);
                lblStatusDot.ForeColor = Color.FromArgb(248, 113, 113);
                lblActiveStatus.Text = "Hata Oluştu";
                tsslActiveMode.Text = "Aktif İşlem: Hata";
                break;

            default:
                pnlStatusBadge.BackColor = Color.FromArgb(30, 41, 59);
                lblStatusDot.ForeColor = Color.FromArgb(34, 197, 94);
                lblActiveStatus.Text = "Hazır (Beklemede)";
                tsslActiveMode.Text = "Aktif İşlem: Yok";
                break;
        }

        tsslInfo.Text = detailMessage;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _ttsService?.Stop();
        _sttService?.StopListening();
        base.OnFormClosing(e);
    }

    private void DisposeServices()
    {
        _ttsService?.Dispose();
        _sttService?.Dispose();
    }
}
