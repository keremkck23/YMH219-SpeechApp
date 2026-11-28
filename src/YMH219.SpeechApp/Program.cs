namespace YMH219.SpeechApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form { Text = "YMH219 - Speech-to-Text & Text-to-Speech" });
    }
}
