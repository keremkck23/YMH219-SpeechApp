using YMH219.SpeechApp.Models;
using YMH219.SpeechApp.Services;

namespace YMH219.SpeechApp.UI;

public partial class MainForm
{
    private void InitializeTts()
    {
        LoadAvailableVoices();

        btnTtsStart.Click += BtnTtsStart_Click;
        btnTtsPauseResume.Click += BtnTtsPauseResume_Click;
        btnTtsStop.Click += BtnTtsStop_Click;
        btnTtsClear.Click += BtnTtsClear_Click;
        btnTtsLoadFile.Click += BtnTtsLoadFile_Click;
        btnTtsSaveFile.Click += BtnTtsSaveFile_Click;

        rtbTtsText.TextChanged += (_, _) => UpdateTtsCounters();
        cmbVoices.SelectedIndexChanged += CmbVoices_SelectedIndexChanged;
        trkRate.Scroll += TrkRate_Scroll;
        trkVolume.Scroll += TrkVolume_Scroll;

        _ttsService.StateChanged += OnTtsStateChanged;
        _ttsService.ProgressChanged += OnTtsProgressChanged;
        _ttsService.ErrorOccurred += OnTtsErrorOccurred;

        UpdateTtsCounters();
    }

    private void LoadAvailableVoices()
    {
        cmbVoices.Items.Clear();
        var voices = _ttsService.GetAvailableVoices();

        if (voices.Count == 0)
        {
            cmbVoices.Items.Add("Yüklü TTS sesi bulunamadı");
            cmbVoices.SelectedIndex = 0;
            cmbVoices.Enabled = false;
            return;
        }

        foreach (var voice in voices)
        {
            cmbVoices.Items.Add(voice);
        }

        cmbVoices.SelectedIndex = 0;
        if (voices[0] is VoiceOption firstVoice)
        {
            _ttsService.SelectVoice(firstVoice.Name);
        }
    }

    private void BtnTtsStart_Click(object? sender, EventArgs e)
    {
        if (_sttService.IsListening)
        {
            _sttService.StopListening();
        }

        if (string.IsNullOrWhiteSpace(rtbTtsText.Text))
        {
            MessageBox.Show(
                "Lütfen seslendirmek istediğiniz metni metin alanına yazın.",
                "Metin Boş",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            rtbTtsText.Focus();
            return;
        }

        prgTtsProgress.Value = 0;
        lblTtsCurrentWord.Text = "Okuma başlatılıyor...";
        _ttsService.SpeakAsync(rtbTtsText.Text);
    }

    private void BtnTtsPauseResume_Click(object? sender, EventArgs e)
    {
        if (_ttsService.CurrentState == SpeechOperationState.Speaking)
        {
            _ttsService.Pause();
        }
        else if (_ttsService.CurrentState == SpeechOperationState.Paused)
        {
            _ttsService.Resume();
        }
    }

    private void BtnTtsStop_Click(object? sender, EventArgs e)
    {
        _ttsService.Stop();
        prgTtsProgress.Value = 0;
        lblTtsCurrentWord.Text = "Okunan kelime: -";
    }

    private void BtnTtsClear_Click(object? sender, EventArgs e)
    {
        _ttsService.Stop();
        rtbTtsText.Clear();
        prgTtsProgress.Value = 0;
        lblTtsCurrentWord.Text = "Okunan kelime: -";
        UpdateActiveOperationStatus(SpeechOperationState.Idle, "TTS metin alanı temizlendi.");
    }

    private void CmbVoices_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbVoices.SelectedItem is VoiceOption voice)
        {
            _ttsService.SelectVoice(voice.Name);
            tsslInfo.Text = $"Aktif TTS sesi değiştirildi: {voice.DisplayName}";
        }
    }

    private void TrkRate_Scroll(object? sender, EventArgs e)
    {
        _ttsService.Rate = trkRate.Value;
        lblRateValue.Text = trkRate.Value switch
        {
            0 => "0 (Normal)",
            > 0 => $"+{trkRate.Value} (Hızlı)",
            _ => $"{trkRate.Value} (Yavaş)"
        };
    }

    private void TrkVolume_Scroll(object? sender, EventArgs e)
    {
        _ttsService.Volume = trkVolume.Value;
        lblVolumeValue.Text = $"%{trkVolume.Value}";
    }

    private void OnTtsStateChanged(object? sender, SpeechOperationState state)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnTtsStateChanged(sender, state));
            return;
        }

        switch (state)
        {
            case SpeechOperationState.Speaking:
                btnTtsStart.Enabled = false;
                btnTtsPauseResume.Enabled = true;
                btnTtsPauseResume.Text = "⏸ Duraklat";
                btnTtsStop.Enabled = true;
                UpdateActiveOperationStatus(SpeechOperationState.Speaking, "Metin sesli olarak okunuyor...");
                break;

            case SpeechOperationState.Paused:
                btnTtsStart.Enabled = false;
                btnTtsPauseResume.Enabled = true;
                btnTtsPauseResume.Text = "▶ Devam Et";
                btnTtsStop.Enabled = true;
                UpdateActiveOperationStatus(SpeechOperationState.Paused, "Sesli okuma duraklatıldı.");
                break;

            case SpeechOperationState.Error:
                btnTtsStart.Enabled = true;
                btnTtsPauseResume.Enabled = false;
                btnTtsPauseResume.Text = "⏸ Duraklat";
                btnTtsStop.Enabled = false;
                break;

            default:
                btnTtsStart.Enabled = true;
                btnTtsPauseResume.Enabled = false;
                btnTtsPauseResume.Text = "⏸ Duraklat";
                btnTtsStop.Enabled = false;
                if (!_sttService.IsListening)
                {
                    UpdateActiveOperationStatus(SpeechOperationState.Idle, "Sesli okuma tamamlandı veya durduruldu.");
                }
                break;
        }
    }

    private void OnTtsErrorOccurred(object? sender, string message)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnTtsErrorOccurred(sender, message));
            return;
        }

        UpdateActiveOperationStatus(SpeechOperationState.Error, "TTS işlemi sırasında bir hata oluştu.");
        MessageBox.Show(message, "Text-to-Speech Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void OnTtsProgressChanged(object? sender, SpeechProgressEventArgs e)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnTtsProgressChanged(sender, e));
            return;
        }

        int totalLength = Math.Max(1, rtbTtsText.TextLength);
        int progress = Math.Clamp((int)Math.Round(((e.CharacterPosition + e.CharacterCount) * 100.0) / totalLength), 0, 100);
        prgTtsProgress.Value = progress;
        lblTtsCurrentWord.Text = $"Okunan kelime: \"{e.CurrentWord}\" (%{progress})";
    }

    private void UpdateTtsCounters()
    {
        string text = rtbTtsText.Text;
        int charCount = text.Length;
        int wordCount = string.IsNullOrWhiteSpace(text)
            ? 0
            : text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

        lblTtsCharCount.Text = $"{charCount} karakter | {wordCount} kelime";
    }

    private void BtnTtsLoadFile_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Okutulacak Metin Dosyasını Seçin",
            Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            rtbTtsText.Text = _fileService.ReadTextFile(dialog.FileName);
            tsslInfo.Text = $"Metin dosyası yüklendi: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Dosya okunurken hata oluştu:\n{ex.Message}",
                "Dosya Okuma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void BtnTtsSaveFile_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbTtsText.Text))
        {
            MessageBox.Show("Kaydedilecek metin bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "TTS Metnini Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"tts-metin-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _fileService.SaveTextFile(dialog.FileName, rtbTtsText.Text);
            tsslInfo.Text = $"Metin kaydedildi: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Dosya kaydedilirken hata oluştu:\n{ex.Message}",
                "Dosya Kayıt Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
