using System.Text;
using YMH219.SpeechApp.Models;

namespace YMH219.SpeechApp.Services;

/// <summary>
/// Metin ve zaman damgalı konuşma kayıtlarını UTF-8 .txt dosyalarına kaydetme/yükleme işlemlerini yönetir.
/// </summary>
public sealed class TextFileService
{
    public string ReadTextFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Seçilen metin dosyası bulunamadı.", filePath);
        }

        return File.ReadAllText(filePath, Encoding.UTF8);
    }

    public void SaveTextFile(string filePath, string content)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));
        }

        File.WriteAllText(filePath, content ?? string.Empty, Encoding.UTF8);
    }

    public void SaveRecognitionHistory(string filePath, IEnumerable<RecognitionEntry> entries)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));
        }

        var builder = new StringBuilder();
        builder.AppendLine("=== YMH219 Speech-to-Text Konuşma Kayıtları ===");
        builder.AppendLine($"Oluşturulma Tarihi: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        builder.AppendLine(new string('-', 48));

        foreach (var entry in entries)
        {
            builder.AppendLine(entry.ToLogLine());
        }

        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
    }
}
