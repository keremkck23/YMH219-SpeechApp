using YMH219.SpeechApp.Models;

namespace YMH219.SpeechApp.Services;

public sealed class SpeechProgressEventArgs : EventArgs
{
    public int CharacterPosition { get; }
    public int CharacterCount { get; }
    public string CurrentWord { get; }

    public SpeechProgressEventArgs(int characterPosition, int characterCount, string currentWord)
    {
        CharacterPosition = characterPosition;
        CharacterCount = characterCount;
        CurrentWord = currentWord;
    }
}

/// <summary>
/// Text-to-Speech (Metinden Sese) işlemleri için servis sözleşmesi.
/// </summary>
public interface ITextToSpeechService : IDisposable
{
    SpeechOperationState CurrentState { get; }
    int Rate { get; set; }
    int Volume { get; set; }
    string? SelectedVoiceName { get; }

    event EventHandler<SpeechOperationState>? StateChanged;
    event EventHandler<SpeechProgressEventArgs>? ProgressChanged;
    event EventHandler<string>? ErrorOccurred;

    IReadOnlyList<VoiceOption> GetAvailableVoices();
    bool SelectVoice(string voiceName);
    void SpeakAsync(string text);
    void Pause();
    void Resume();
    void Stop();
}
