using YMH219.SpeechApp.Models;

namespace YMH219.SpeechApp.Services;

/// <summary>
/// Speech-to-Text (Sesten Metne) işlemleri için servis sözleşmesi.
/// </summary>
public interface ISpeechToTextService : IDisposable
{
    SpeechOperationState CurrentState { get; }
    bool IsListening { get; }
    string ActiveRecognizerInfo { get; }

    event EventHandler<SpeechOperationState>? StateChanged;
    event EventHandler<RecognitionEntry>? SpeechRecognized;
    event EventHandler<string>? SpeechHypothesized;
    event EventHandler<int>? AudioLevelChanged;
    event EventHandler<string>? ErrorOccurred;

    IReadOnlyList<string> GetInstalledRecognizers();
    bool StartListening(string? recognizerCulture = null);
    void StopListening();
}
