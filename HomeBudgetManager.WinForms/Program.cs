using HomeBudgetManager.Core.Common;
using HomeBudgetManager.WinForms.Forms;

namespace HomeBudgetManager.WinForms;

static class Program
{
    /// <summary>
    ///  Punkt wejścia aplikacji.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        AppPaths.EnsureDirectories();

        try
        {
            using var services = new AppServices();
            Application.Run(new MainForm(services));
        }
        catch (Exception exception)
        {
            LogWriter.Error("Uruchomienie aplikacji nie powiodło się.", exception);

            MessageBox.Show(
                "Nie udało się uruchomić aplikacji. Szczegóły znajdują się w pliku logu.",
                "Menedżer budżetu domowego i oszczędności",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
