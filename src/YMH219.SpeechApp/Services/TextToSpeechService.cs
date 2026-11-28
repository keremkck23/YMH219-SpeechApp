using System.Speech.Synthesis;
using YMH219.SpeechApp.Models;

namespace YMH219.SpeechApp.Services;

/// <summary>
/// System.Speech.Synthesis.SpeechSynthesizer tabanlı Text-to-Speech servisi.
/// </summary>
public sealed class TextToSpeechService : ITextToSpeechService
{
    private readonly SpeechSynthesizer? _synthesizer;
    private bool _disposed;

    public SpeechOperationState CurrentState { get; private set; } = SpeechOperationState.Idle;

    public int Rate
    {
        get => _synthesizer?.Rate ?? 0;
        set
        {
            if (_synthesizer is not null)
            {
                _synthesizer.Rate = Math.Clamp(value, -10, 10);
            }
        }
    }

    public int Volume
    {
        get => _synthesizer?.Volume ?? 100;
        set
        {
            if (_synthesizer is not null)
            {
                _synthesizer.Volume = Math.Clamp(value, 0, 100);
            }
        }
    }

    public string? SelectedVoiceName => _synthesizer?.Voice?.Name;

    public event EventHandler<SpeechOperationState>? StateChanged;
    public event EventHandler<SpeechProgressEventArgs>? ProgressChanged;
    public event EventHandler<string>? ErrorOccurred;

    public TextToSpeechService()
    {
        try
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SetOutputToDefaultAudioDevice();
            _synthesizer.SpeakStarted += OnSpeakStarted;
            _synthesizer.SpeakCompleted += OnSpeakCompleted;
            _synthesizer.SpeakProgress += OnSpeakProgress;
        }
        catch (Exception ex)
        {
            _synthesizer = null;
            SetState(SpeechOperationState.Error);
            RaiseError($"Ses sentezleyici başlatılamadı: {ex.Message}");
        }
    }

    public IReadOnlyList<VoiceOption> GetAvailableVoices()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_synthesizer is null)
        {
            return Array.Empty<VoiceOption>();
        }

        try
        {
            return _synthesizer
                .GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => new VoiceOption(
                    v.VoiceInfo.Name,
                    v.VoiceInfo.Culture.Name,
                    TranslateGender(v.VoiceInfo.Gender)))
                .ToList();
        }
        catch
        {
            return Array.Empty<VoiceOption>();
        }
    }

    public bool SelectVoice(string voiceName)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_synthesizer is null || string.IsNullOrWhiteSpace(voiceName))
        {
            return false;
        }

        try
        {
            _synthesizer.SelectVoice(voiceName);
            return true;
        }
        catch (Exception ex)
        {
            RaiseError($"'{voiceName}' sesi seçilemedi: {ex.Message}");
            return false;
        }
    }

    private static string TranslateGender(VoiceGender gender) => gender switch
    {
        VoiceGender.Female => "Kadın",
        VoiceGender.Male => "Erkek",
        VoiceGender.Neutral => "Nötr",
        _ => "Belirsiz"
    };

    public void SpeakAsync(string text)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_synthesizer is null)
        {
            SetState(SpeechOperationState.Error);
            RaiseError("Ses sentezleyici servisi bu sistemde kullanılamıyor.");
            return;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            RaiseError("Okutulacak metin boş olamaz. Lütfen bir metin girin.");
            return;
        }

        try
        {
            Stop();
            _synthesizer.SpeakAsync(text);
        }
        catch (Exception ex)
        {
            SetState(SpeechOperationState.Error);
            RaiseError($"Sesli okuma başlatılamadı: {ex.Message}");
        }
    }

    public void Pause()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_synthesizer?.State == SynthesizerState.Speaking)
        {
            _synthesizer.Pause();
            SetState(SpeechOperationState.Paused);
        }
    }

    public void Resume()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_synthesizer?.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
            SetState(SpeechOperationState.Speaking);
        }
    }

    public void Stop()
    {
        if (_disposed || _synthesizer is null)
        {
            return;
        }

        if (_synthesizer.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
        }

        _synthesizer.SpeakAsyncCancelAll();
        SetState(SpeechOperationState.Idle);
    }

    private void OnSpeakStarted(object? sender, SpeakStartedEventArgs e)
    {
        SetState(SpeechOperationState.Speaking);
    }

    private void OnSpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        if (e.Error is not null)
        {
            SetState(SpeechOperationState.Error);
            RaiseError($"Sesli okuma sırasında hata oluştu: {e.Error.Message}");
            return;
        }

        SetState(SpeechOperationState.Idle);
    }

    private void OnSpeakProgress(object? sender, SpeakProgressEventArgs e)
    {
        ProgressChanged?.Invoke(
            this,
            new SpeechProgressEventArgs(e.CharacterPosition, e.CharacterCount, e.Text));
    }

    private void SetState(SpeechOperationState newState)
    {
        if (CurrentState == newState)
        {
            return;
        }

        CurrentState = newState;
        StateChanged?.Invoke(this, newState);
    }

    private void RaiseError(string message) => ErrorOccurred?.Invoke(this, message);

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_synthesizer is null)
        {
            return;
        }

        _synthesizer.SpeakStarted -= OnSpeakStarted;
        _synthesizer.SpeakCompleted -= OnSpeakCompleted;
        _synthesizer.SpeakProgress -= OnSpeakProgress;
        _synthesizer.SpeakAsyncCancelAll();
        _synthesizer.Dispose();
    }
}
