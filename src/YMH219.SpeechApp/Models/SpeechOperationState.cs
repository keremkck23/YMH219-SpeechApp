namespace YMH219.SpeechApp.Models;

/// <summary>
/// Uygulamadaki aktif ses/metin dönüşüm işleminin durumunu temsil eder.
/// </summary>
public enum SpeechOperationState
{
    Idle,
    Speaking,
    Paused,
    Listening,
    Error
}
