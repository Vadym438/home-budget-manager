using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa portfeli (rachunków): odczyt listy oraz dodawanie i edycja.
/// </summary>
public sealed class WalletService
{
    private readonly WalletRepository _wallets;
    private readonly ValidationService _validation;

    /// <summary>Tworzy usługę portfeli.</summary>
    public WalletService(WalletRepository wallets, ValidationService validation)
    {
        ArgumentNullException.ThrowIfNull(wallets);
        ArgumentNullException.ThrowIfNull(validation);

        _wallets = wallets;
        _validation = validation;
    }

    /// <summary>Odczytuje wszystkie portfele.</summary>
    public OperationResult<IReadOnlyList<Wallet>> GetAll() => _wallets.GetAll();

    /// <summary>Dodaje portfel.</summary>
    public OperationResult<Wallet> Add(string name, WalletType type = WalletType.Cash)
    {
        var nameResult = _validation.ValidateText(name, required: true, maxLength: 80);
        if (!nameResult.Success)
        {
            return nameResult.PropagateError<Wallet>();
        }

        var result = _wallets.Insert(new Wallet(nameResult.Value!, type));
        if (!result.Success)
        {
            return result.PropagateError<Wallet>();
        }

        return OperationResult<Wallet>.Ok(result.Value!);
    }

    /// <summary>Aktualizuje portfel.</summary>
    public OperationResult<Wallet> Update(Wallet entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var nameResult = _validation.ValidateText(entity.Name, required: true, maxLength: 80);
        if (!nameResult.Success)
        {
            return nameResult.PropagateError<Wallet>();
        }

        entity.Name = nameResult.Value!;

        var result = _wallets.Update(entity);
        if (!result.Success)
        {
            return result.PropagateError<Wallet>();
        }

        return OperationResult<Wallet>.Ok(result.Value!);
    }
}
