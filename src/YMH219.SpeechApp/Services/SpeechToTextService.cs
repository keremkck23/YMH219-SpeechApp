using System.Globalization;
using System.Speech.Recognition;
using YMH219.SpeechApp.Models;

namespace YMH219.SpeechApp.Services;

/// <summary>
/// System.Speech.Recognition.SpeechRecognitionEngine tabanlı Speech-to-Text servisi.
/// Mikrofon ve yüklü konuşma tanıma motoru kontrollerini güvenli şekilde yönetir.
/// </summary>
public sealed class SpeechToTextService : ISpeechToTextService
{
    private SpeechRecognitionEngine? _recognizer;
    private bool _disposed;

    public SpeechOperationState CurrentState { get; private set; } = SpeechOperationState.Idle;
    public bool IsListening => CurrentState == SpeechOperationState.Listening;
    public string ActiveRecognizerInfo { get; private set; } = "Henüz başlatılmadı";

    public event EventHandler<SpeechOperationState>? StateChanged;
    public event EventHandler<RecognitionEntry>? SpeechRecognized;
    public event EventHandler<string>? SpeechHypothesized;
    public event EventHandler<int>? AudioLevelChanged;
    public event EventHandler<string>? ErrorOccurred;

    public IReadOnlyList<string> GetInstalledRecognizers()
    {
        try
        {
            return SpeechRecognitionEngine
                .InstalledRecognizers()
                .Select(info => $"{info.Description} [{info.Culture.Name}]")
                .ToList();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    public bool StartListening(string? recognizerCulture = null)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (IsListening)
        {
            return true;
        }

        try
        {
            var installed = SpeechRecognitionEngine.InstalledRecognizers();
            if (installed.Count == 0)
            {
                SetState(SpeechOperationState.Error);
                RaiseError(
                    "Sistemde yüklü bir Windows Konuşma Tanıma (Speech Recognition) motoru bulunamadı.\n\n" +
                    "Çözüm: Windows Ayarları > Zaman ve Dil > Konuşma bölümünden desteklenen bir konuşma dil paketi yükleyin.");
                return false;
            }

            RecognizerInfo? selectedInfo = null;
            if (!string.IsNullOrWhiteSpace(recognizerCulture))
            {
                selectedInfo = installed.FirstOrDefault(r =>
                    r.Culture.Name.Equals(recognizerCulture, StringComparison.OrdinalIgnoreCase) ||
                    recognizerCulture.Contains($"[{r.Culture.Name}]", StringComparison.OrdinalIgnoreCase));
            }

            selectedInfo ??= installed.FirstOrDefault(r =>
                r.Culture.Name.Equals(CultureInfo.CurrentUICulture.Name, StringComparison.OrdinalIgnoreCase))
                ?? installed[0];

            DisposeRecognizer();

            _recognizer = new SpeechRecognitionEngine(selectedInfo);
            _recognizer.LoadGrammar(new DictationGrammar());

            try
            {
                _recognizer.SetInputToDefaultAudioDevice();
            }
            catch (InvalidOperationException)
            {
                DisposeRecognizer();
                SetState(SpeechOperationState.Error);
                RaiseError(
                    "Varsayılan mikrofon cihazına erişilemedi.\n\n" +
                    "Lütfen mikrofonunuzun bağlı olduğundan, Windows Gizlilik > Mikrofon izinlerinin açık olduğundan " +
                    "ve başka bir uygulamanın mikrofonu engellemediğinden emin olun.");
                return false;
            }

            _recognizer.SpeechRecognized += OnSpeechRecognized;
            _recognizer.SpeechHypothesized += OnSpeechHypothesized;
            _recognizer.AudioLevelUpdated += OnAudioLevelUpdated;
            _recognizer.RecognizeCompleted += OnRecognizeCompleted;

            _recognizer.RecognizeAsync(RecognizeMode.Multiple);
            ActiveRecognizerInfo = $"{selectedInfo.Description} ({selectedInfo.Culture.Name})";
            SetState(SpeechOperationState.Listening);
            return true;
        }
        catch (PlatformNotSupportedException)
        {
            DisposeRecognizer();
            SetState(SpeechOperationState.Error);
            RaiseError("Konuşma tanıma servisi bu işletim sistemi platformunda desteklenmiyor.");
            return false;
        }
        catch (Exception ex)
        {
            DisposeRecognizer();
            SetState(SpeechOperationState.Error);
            RaiseError($"Konuşma tanıma başlatılırken beklenmeyen bir hata oluştu:\n{ex.Message}");
            return false;
        }
    }

    public void StopListening()
    {
        if (_disposed || _recognizer is null)
        {
            SetState(SpeechOperationState.Idle);
            return;
        }

        try
        {
            _recognizer.RecognizeAsyncCancel();
        }
        catch
        {
            // Durdurma sırasında oluşabilecek iptal hatalarını yoksay.
        }
        finally
        {
            AudioLevelChanged?.Invoke(this, 0);
            SetState(SpeechOperationState.Idle);
        }
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        if (e.Result is null || string.IsNullOrWhiteSpace(e.Result.Text))
        {
            return;
        }

        var entry = new RecognitionEntry(e.Result.Text.Trim(), e.Result.Confidence);
        SpeechRecognized?.Invoke(this, entry);
    }

    private void OnSpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(e.Result?.Text))
        {
            SpeechHypothesized?.Invoke(this, e.Result.Text);
        }
    }

    private void OnAudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e)
    {
        AudioLevelChanged?.Invoke(this, Math.Clamp(e.AudioLevel, 0, 100));
    }

    private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        if (e.Error is not null && !_disposed)
        {
            SetState(SpeechOperationState.Error);
            RaiseError($"Konuşma tanıma sırasında hata oluştu: {e.Error.Message}");
            return;
        }

        if (!e.Cancelled && CurrentState == SpeechOperationState.Listening)
        {
            SetState(SpeechOperationState.Idle);
        }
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

    private void DisposeRecognizer()
    {
        if (_recognizer is null)
        {
            return;
        }

        _recognizer.SpeechRecognized -= OnSpeechRecognized;
        _recognizer.SpeechHypothesized -= OnSpeechHypothesized;
        _recognizer.AudioLevelUpdated -= OnAudioLevelUpdated;
        _recognizer.RecognizeCompleted -= OnRecognizeCompleted;

        try
        {
            _recognizer.RecognizeAsyncCancel();
        }
        catch
        {
            // Dispose öncesi güvenli iptal.
        }

        _recognizer.Dispose();
        _recognizer = null;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        DisposeRecognizer();
    }
}
