using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Services;
using HomeBudgetManager.Tests.Data;

namespace HomeBudgetManager.Tests.Services;

/// <summary>
/// Zestaw usług i repozytoriów gotowych do użycia w testach.
/// Wszystkie elementy korzystają z tej samej tymczasowej bazy danych.
/// </summary>
internal sealed class ServiceContext
{
    /// <summary>Tworzy zestaw usług na podstawie tymczasowej bazy danych.</summary>
    public ServiceContext(TestDatabase database)
    {
        ArgumentNullException.ThrowIfNull(database);

        Transactions = new TransactionRepository(database.Database);
        Categories = new CategoryRepository(database.Database);
        Plans = new BudgetPlanRepository(database.Database);
        Goals = new SavingsGoalRepository(database.Database);
        Validation = new ValidationService();
        Savings = new SavingsService(Goals, Validation);
        Budget = new BudgetService(Transactions, Categories, Plans);
        Report = new ReportService(Transactions, Categories, Savings);
    }

    public TransactionRepository Transactions { get; }

    public CategoryRepository Categories { get; }

    public BudgetPlanRepository Plans { get; }

    public SavingsGoalRepository Goals { get; }

    public ValidationService Validation { get; }

    public SavingsService Savings { get; }

    public BudgetService Budget { get; }

    public ReportService Report { get; }
}
