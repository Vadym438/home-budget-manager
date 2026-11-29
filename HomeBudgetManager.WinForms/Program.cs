using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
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
        if (!InitializeDatabase())
        {
            return;
        }

        Application.Run(new MainForm());
    }

    /// <summary>
    /// Tworzy katalogi aplikacji i schemat bazy danych.
    /// Operacje są idempotentne, więc można je wykonywać przy każdym uruchomieniu.
    /// </summary>
    /// <returns>
    /// <c>true</c>, gdy baza danych jest gotowa; <c>false</c>, gdy inicjalizacja się nie powiodła.
    /// </returns>
    private static bool InitializeDatabase()
    {
        try
        {
            using var database = new SqliteDatabase(AppPaths.DatabasePath);
            new SchemaManager(database).Initialize();
            return true;
        }
        catch (Exception exception)
        {
            LogWriter.Error("Inicjalizacja bazy danych nie powiodła się.", exception);

            MessageBox.Show(
                "Nie udało się przygotować bazy danych. Szczegóły znajdują się w pliku logu.",
                "Menedżer budżetu domowego i oszczędności",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return false;
        }
    }
}
