using YMH219.SpeechApp.Models;

namespace YMH219.SpeechApp.UI;

public partial class MainForm
{
    private readonly List<RecognitionEntry> _recognitionHistory = new();

    private void InitializeStt()
    {
        LoadInstalledRecognizers();

        btnSttStart.Click += BtnSttStart_Click;
        btnSttStop.Click += BtnSttStop_Click;
        btnSttClear.Click += BtnSttClear_Click;
        btnSttSaveTranscript.Click += BtnSttSaveTranscript_Click;
        btnSttSaveHistory.Click += BtnSttSaveHistory_Click;
        btnSttSendToTts.Click += BtnSttSendToTts_Click;

        _sttService.StateChanged += OnSttStateChanged;
        _sttService.SpeechRecognized += OnSttSpeechRecognized;
        _sttService.SpeechHypothesized += OnSttSpeechHypothesized;
        _sttService.AudioLevelChanged += OnSttAudioLevelChanged;
        _sttService.ErrorOccurred += OnSttErrorOccurred;
    }

    private void LoadInstalledRecognizers()
    {
        cmbRecognizers.Items.Clear();
        var recognizers = _sttService.GetInstalledRecognizers();

        if (recognizers.Count == 0)
        {
            cmbRecognizers.Items.Add("Yüklü konuşma tanıma motoru bulunamadı");
            cmbRecognizers.SelectedIndex = 0;
            cmbRecognizers.Enabled = false;
            lblHypothesis.Text = "Uyarı: Windows Konuşma Tanıma paketi yüklü değil.";
            return;
        }

        foreach (var recognizer in recognizers)
        {
            cmbRecognizers.Items.Add(recognizer);
        }

        cmbRecognizers.SelectedIndex = 0;
    }

    private void BtnSttStart_Click(object? sender, EventArgs e)
    {
        if (_ttsService.CurrentState is SpeechOperationState.Speaking or SpeechOperationState.Paused)
        {
            _ttsService.Stop();
        }

        string? selectedRecognizer = cmbRecognizers.Enabled
            ? cmbRecognizers.SelectedItem?.ToString()
            : null;

        bool started = _sttService.StartListening(selectedRecognizer);
        if (started)
        {
            lblHypothesis.Text = "Canlı algılama: Dinleniyor, konuşmaya başlayabilirsiniz...";
        }
    }

    private void BtnSttStop_Click(object? sender, EventArgs e)
    {
        _sttService.StopListening();
        lblHypothesis.Text = "Canlı algılama: Dinleme durduruldu.";
    }

    private void BtnSttClear_Click(object? sender, EventArgs e)
    {
        rtbSttTranscript.Clear();
        lvSttHistory.Items.Clear();
        _recognitionHistory.Clear();
        lblHypothesis.Text = "Canlı algılama: Metin ve kayıt listesi temizlendi.";
        tsslInfo.Text = "STT metin alanı ve zaman damgalı kayıt geçmişi temizlendi.";
    }

    private void OnSttStateChanged(object? sender, SpeechOperationState state)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnSttStateChanged(sender, state));
            return;
        }

        switch (state)
        {
            case SpeechOperationState.Listening:
                btnSttStart.Enabled = false;
                btnSttStop.Enabled = true;
                cmbRecognizers.Enabled = false;
                UpdateActiveOperationStatus(
                    SpeechOperationState.Listening,
                    $"Mikrofon dinleniyor ({_sttService.ActiveRecognizerInfo})...");
                break;

            case SpeechOperationState.Error:
                btnSttStart.Enabled = true;
                btnSttStop.Enabled = false;
                cmbRecognizers.Enabled = cmbRecognizers.Items.Count > 0 &&
                    !cmbRecognizers.Items[0]!.ToString()!.Contains("bulunamadı");
                prgMicLevel.Value = 0;
                break;

            default:
                btnSttStart.Enabled = true;
                btnSttStop.Enabled = false;
                cmbRecognizers.Enabled = cmbRecognizers.Items.Count > 0 &&
                    !cmbRecognizers.Items[0]!.ToString()!.Contains("bulunamadı");
                prgMicLevel.Value = 0;
                if (_ttsService.CurrentState == SpeechOperationState.Idle)
                {
                    UpdateActiveOperationStatus(SpeechOperationState.Idle, "Mikrofon dinleme durduruldu.");
                }
                break;
        }
    }

    private void OnSttSpeechRecognized(object? sender, RecognitionEntry entry)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnSttSpeechRecognized(sender, entry));
            return;
        }

        _recognitionHistory.Add(entry);

        if (rtbSttTranscript.TextLength > 0)
        {
            rtbSttTranscript.AppendText(Environment.NewLine);
        }

        rtbSttTranscript.AppendText(entry.Text);
        rtbSttTranscript.ScrollToCaret();

        var item = new ListViewItem(entry.FormattedTime);
        item.SubItems.Add(entry.FormattedConfidence);
        item.SubItems.Add(entry.Text);
        lvSttHistory.Items.Add(item);
        lvSttHistory.EnsureVisible(lvSttHistory.Items.Count - 1);

        lblHypothesis.Text = $"Son tanınan ifade ({entry.FormattedTime}): {entry.Text}";
        tsslInfo.Text = $"Konuşma metne dönüştürüldü (Güven: {entry.FormattedConfidence}).";
    }

    private void OnSttSpeechHypothesized(object? sender, string partialText)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnSttSpeechHypothesized(sender, partialText));
            return;
        }

        lblHypothesis.Text = $"Canlı algılama: {partialText}...";
    }

    private void OnSttAudioLevelChanged(object? sender, int level)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnSttAudioLevelChanged(sender, level));
            return;
        }

        prgMicLevel.Value = Math.Clamp(level, 0, 100);
    }

    private void OnSttErrorOccurred(object? sender, string message)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnSttErrorOccurred(sender, message));
            return;
        }

        UpdateActiveOperationStatus(SpeechOperationState.Error, "Mikrofon veya konuşma tanıma servisine erişilemedi.");
        lblHypothesis.Text = "Hata: Mikrofon veya konuşma servisi kullanılamıyor.";
        MessageBox.Show(
            message,
            "Speech-to-Text Servis Hatası",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private void BtnSttSaveTranscript_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbSttTranscript.Text))
        {
            MessageBox.Show("Kaydedilecek dönüştürülmüş metin bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Dönüştürülen Metni Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"stt-metin-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _fileService.SaveTextFile(dialog.FileName, rtbSttTranscript.Text);
            tsslInfo.Text = $"Dönüştürülen metin kaydedildi: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Metin kaydedilirken hata oluştu:\n{ex.Message}",
                "Dosya Kayıt Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BtnSttSaveHistory_Click(object? sender, EventArgs e)
    {
        if (_recognitionHistory.Count == 0)
        {
            MessageBox.Show("Kaydedilecek zaman damgalı konuşma kaydı bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Zaman Damgalı Kayıtları Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"stt-kayitlar-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _fileService.SaveRecognitionHistory(dialog.FileName, _recognitionHistory);
            tsslInfo.Text = $"Zaman damgalı kayıtlar kaydedildi: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Kayıtlar dışa aktarılırken hata oluştu:\n{ex.Message}",
                "Dosya Kayıt Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BtnSttSendToTts_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbSttTranscript.Text))
        {
            MessageBox.Show("TTS sekmesine aktarılacak metin bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        rtbTtsText.Text = rtbSttTranscript.Text;
        tabMain.SelectedTab = tabTts;
        tsslInfo.Text = "Dönüştürülen metin Metinden Sese (TTS) sekmesine aktarıldı.";
    }
}
