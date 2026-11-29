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
        Application.Run(new MainForm());
    }
}
