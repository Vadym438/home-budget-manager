using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Services;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Punkt składania aplikacji. Tworzy bazę danych, repozytoria oraz usługi
/// i udostępnia je oknom oraz widokom. Dzięki temu formularze korzystają
/// wyłącznie z usług i nie wykonują zapytań SQL.
/// </summary>
public sealed class AppServices : IDisposable
{
    /// <summary>Tworzy zestaw usług dla bazy danych domyślnej aplikacji.</summary>
    public AppServices()
        : this(AppPaths.DatabasePath)
    {
    }

    /// <summary>Tworzy zestaw usług dla podanej ścieżki bazy danych.</summary>
    public AppServices(string databasePath)
    {
        ArgumentNullException.ThrowIfNull(databasePath);

        Database = new SqliteDatabase(databasePath);
        new SchemaManager(Database).Initialize();

        Transactions = new TransactionRepository(Database);
        Categories = new CategoryRepository(Database);
        Wallets = new WalletRepository(Database);
        Goals = new SavingsGoalRepository(Database);
        Plans = new BudgetPlanRepository(Database);
        Recurring = new RecurringPaymentRepository(Database);

        Validation = new ValidationService();
        Budget = new BudgetService(Transactions, Categories, Plans);
        Savings = new SavingsService(Goals, Validation);
        Report = new ReportService(Transactions, Categories, Savings);
        TransactionsService = new TransactionService(Transactions, Validation);
        CategoriesService = new CategoryService(Categories, Validation);
        WalletsService = new WalletService(Wallets, Validation);
        PlansService = new BudgetPlanService(Plans, Validation);
    }

    public SqliteDatabase Database { get; }

    public TransactionRepository Transactions { get; }

    public CategoryRepository Categories { get; }

    public WalletRepository Wallets { get; }

    public SavingsGoalRepository Goals { get; }

    public BudgetPlanRepository Plans { get; }

    public RecurringPaymentRepository Recurring { get; }

    public ValidationService Validation { get; }

    public BudgetService Budget { get; }

    public SavingsService Savings { get; }

    public ReportService Report { get; }

    public TransactionService TransactionsService { get; }

    public CategoryService CategoriesService { get; }

    public WalletService WalletsService { get; }

    public BudgetPlanService PlansService { get; }

    /// <inheritdoc />
    public void Dispose() => Database.Dispose();
}
