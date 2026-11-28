namespace YMH219.SpeechApp.Models;

/// <summary>
/// Mikrofondan tanınan bir konuşma kaydını zaman damgası ve güven skoru ile birlikte tutar.
/// </summary>
public sealed class RecognitionEntry
{
    public DateTime Timestamp { get; }
    public string Text { get; }
    public float Confidence { get; }

    public RecognitionEntry(string text, float confidence, DateTime? timestamp = null)
    {
        Text = text;
        Confidence = Math.Clamp(confidence, 0f, 1f);
        Timestamp = timestamp ?? DateTime.Now;
    }

    public string FormattedTime => Timestamp.ToString("HH:mm:ss");
    public string FormattedConfidence => $"%{Math.Round(Confidence * 100)}";

    public string ToLogLine() => $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] ({FormattedConfidence}) {Text}";
}
