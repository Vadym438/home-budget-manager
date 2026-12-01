using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Services;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Punkt wejścia aplikacji i miejsce składania zależności.
/// Tworzy bazę danych, repozytorium oraz usługi i uruchamia okno główne.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Uruchamia aplikację okienkową.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var database = new Database(Database.DefaultPath);
            database.Initialize();

            var repository = new Repository(database);
            var budget = new BudgetService(repository);
            var savings = new SavingsService(repository);

            Application.Run(new MainForm(repository, budget, savings));
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Nie udało się uruchomić aplikacji.\r\n\r\n" + exception.Message,
                "Menedżer budżetu domowego i oszczędności",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
