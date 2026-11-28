using YMH219.SpeechApp.UI;

namespace YMH219.SpeechApp;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnhandledError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                ShowUnhandledError(ex);
            }
        };

        int initialTab = args.Any(a => a.Equals("--stt", StringComparison.OrdinalIgnoreCase)) ? 1 : 0;
        Application.Run(new MainForm(initialTab));
    }

    private static void ShowUnhandledError(Exception ex)
    {
        MessageBox.Show(
            $"Uygulama çalışırken beklenmeyen bir hata oluştu:\n\n{ex.Message}",
            "Beklenmeyen Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
