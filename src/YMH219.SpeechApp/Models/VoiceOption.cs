namespace YMH219.SpeechApp.Models;

/// <summary>
/// Sistemde yüklü Text-to-Speech seslerinden birini temsil eder.
/// </summary>
public sealed class VoiceOption
{
    public string Name { get; }
    public string Culture { get; }
    public string Gender { get; }
    public string DisplayName { get; }

    public VoiceOption(string name, string culture, string gender)
    {
        Name = name;
        Culture = culture;
        Gender = gender;
        DisplayName = $"{name} ({culture} - {gender})";
    }

    public override string ToString() => DisplayName;
}
