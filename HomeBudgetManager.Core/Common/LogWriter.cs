using System.Text;

namespace HomeBudgetManager.Core.Common;

/// <summary>
/// Prosty, bezpieczny wątkowo zapis logów aplikacji do pliku tekstowego.
/// Błędy zapisu są pomijane — logowanie nie może wywrócić aplikacji.
/// </summary>
public static class LogWriter
{
    private static readonly object Gate = new();

    /// <summary>Zapisuje wiadomość o błędzie wraz ze szczegółami wyjątku.</summary>
    public static void Error(string message, Exception? exception = null)
    {
        var text = exception is null
            ? $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] BŁĄD: {message}"
            : $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] BŁĄD: {message}{Environment.NewLine}{exception}";

        Write(text);
    }

    /// <summary>Zapisuje wiadomość informacyjną.</summary>
    public static void Info(string message)
        => Write($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] INFO: {message}");

    private static void Write(string text)
    {
        try
        {
            lock (Gate)
            {
                Directory.CreateDirectory(AppPaths.LogDirectory);
                File.AppendAllText(AppPaths.LogPath, text + Environment.NewLine, Encoding.UTF8);
            }
        }
        catch (IOException)
        {
            // Brak dostępu do pliku logu nie może zatrzymać działania aplikacji.
        }
        catch (UnauthorizedAccessException)
        {
            // j.w.
        }
    }
}
