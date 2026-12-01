using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa operacji finansowych: dodawanie, edycja i usuwanie przychodów
/// oraz wydatków. Waliduje dane wejściowe przed zapisem.
/// </summary>
public sealed class TransactionService
{
    private readonly TransactionRepository _transactions;
    private readonly ValidationService _validation;

    /// <summary>Tworzy usługę operacji finansowych.</summary>
    public TransactionService(TransactionRepository transactions, ValidationService validation)
    {
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(validation);

        _transactions = transactions;
        _validation = validation;
    }

    /// <summary>
    /// Dodaje przychód lub wydatek.
    /// </summary>
    /// <param name="kind">Rodzaj operacji.</param>
    /// <param name="amount">Kwota — musi być większa od zera.</param>
    /// <param name="categoryId">Identyfikator kategorii.</param>
    /// <param name="occurredOn">Data zaksięgowania.</param>
    /// <param name="description">Opcjonalny opis operacji.</param>
    /// <param name="walletId">Opcjonalny portfel — jego saldo zostanie skorygowane.</param>
    public OperationResult<Transaction> Add(
        TransactionKind kind,
        decimal amount,
        int categoryId,
        DateTime occurredOn,
        string? description = null,
        int? walletId = null)
    {
        var amountResult = _validation.ValidateAmount(amount);
        if (!amountResult.Success)
        {
            return amountResult.PropagateError<Transaction>();
        }

        var categoryResult = _validation.ValidateCategoryId(categoryId);
        if (!categoryResult.Success)
        {
            return categoryResult.PropagateError<Transaction>();
        }

        var dateResult = _validation.ValidateDate(occurredOn);
        if (!dateResult.Success)
        {
            return dateResult.PropagateError<Transaction>();
        }

        var descriptionResult = _validation.ValidateText(description, required: false);
        if (!descriptionResult.Success)
        {
            return descriptionResult.PropagateError<Transaction>();
        }

        Transaction transaction = kind == TransactionKind.Income
            ? new Income(amountResult.Value!, categoryResult.Value, dateResult.Value, descriptionResult.Value, walletId)
            : new Expense(amountResult.Value!, categoryResult.Value, dateResult.Value, descriptionResult.Value, walletId);

        var result = _transactions.Insert(transaction);
        if (!result.Success)
        {
            return result.PropagateError<Transaction>();
        }

        return OperationResult<Transaction>.Ok(result.Value!);
    }

    /// <summary>Aktualizuje istniejącą operację.</summary>
    public OperationResult<Transaction> Update(Transaction entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var amountResult = _validation.ValidateAmount(entity.Amount?.Value);
        if (!amountResult.Success)
        {
            return amountResult.PropagateError<Transaction>();
        }

        var categoryResult = _validation.ValidateCategoryId(entity.CategoryId);
        if (!categoryResult.Success)
        {
            return categoryResult.PropagateError<Transaction>();
        }

        var dateResult = _validation.ValidateDate(entity.OccurredOn);
        if (!dateResult.Success)
        {
            return dateResult.PropagateError<Transaction>();
        }

        var result = _transactions.Update(entity);
        if (!result.Success)
        {
            return result.PropagateError<Transaction>();
        }

        return OperationResult<Transaction>.Ok(result.Value!);
    }

    /// <summary>Usuwa operację i cofa jej wpływ na saldo portfela.</summary>
    public OperationResult<bool> Delete(int id)
    {
        var result = _transactions.Delete(id);
        if (!result.Success)
        {
            return result.PropagateError<bool>();
        }

        return OperationResult<bool>.Ok(result.Value);
    }

    /// <summary>Odczytuje operacje z wybranego przedziału czasowego.</summary>
    public OperationResult<IReadOnlyList<Transaction>> GetByPeriod(Period period) => _transactions.GetByPeriod(period);

    /// <summary>Odczytuje operacje przypisane do jednej kategorii.</summary>
    public OperationResult<IReadOnlyList<Transaction>> GetByCategory(int categoryId) => _transactions.GetByCategory(categoryId);
}
