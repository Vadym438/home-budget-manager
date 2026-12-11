using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Services;
using HomeBudgetManager.WinForms;

// Punkt wejścia aplikacji — instrukcje najwyższego poziomu.
// Nie wymaga osobnej klasy Program: zależności składa sam MainForm.
ApplicationConfiguration.Initialize();

try
{
    var repository = new Repository(Repository.DefaultPath);
    repository.Initialize();

    var budget = new BudgetService(repository);
    Application.Run(new MainForm(repository, budget));
}
catch (Exception exception)
{
    MessageBox.Show(
        "Nie udało się uruchomić aplikacji.\r\n\r\n" + exception.Message,
        "Menedżer budżetu domowego i oszczędności",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
}
