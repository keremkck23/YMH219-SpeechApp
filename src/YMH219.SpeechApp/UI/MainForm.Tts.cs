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

        cmbVoices.SelectedIndexChanged += CmbVoices_SelectedIndexChanged;
        trkRate.Scroll += TrkRate_Scroll;
        trkVolume.Scroll += TrkVolume_Scroll;

        _ttsService.StateChanged += OnTtsStateChanged;
        _ttsService.ErrorOccurred += OnTtsErrorOccurred;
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
}
