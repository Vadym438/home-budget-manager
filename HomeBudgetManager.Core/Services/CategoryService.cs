using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Data;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.Core.Services;

/// <summary>
/// Usługa słownika kategorii: odczyt, dodawanie, edycja, archiwizacja i usuwanie.
/// </summary>
public sealed class CategoryService
{
    private readonly CategoryRepository _categories;
    private readonly ValidationService _validation;

    /// <summary>Tworzy usługę kategorii.</summary>
    public CategoryService(CategoryRepository categories, ValidationService validation)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(validation);

        _categories = categories;
        _validation = validation;
    }

    /// <summary>Odczytuje wszystkie kategorie.</summary>
    public OperationResult<IReadOnlyList<Category>> GetAll() => _categories.GetAll();

    /// <summary>Odczytuje kategorie danego rodzaju.</summary>
    public OperationResult<IReadOnlyList<Category>> GetByKind(CategoryKind kind) => _categories.GetByKind(kind);

    /// <summary>Dodaje kategorię.</summary>
    /// <param name="name">Nazwa kategorii — wymagana.</param>
    /// <param name="kind">Rodzaj kategorii: przychody albo wydatki.</param>
    /// <param name="parentId">Opcjonalna kategoria nadrzędna.</param>
    /// <param name="color">Opcjonalny kolor w interfejsie.</param>
    public OperationResult<Category> Add(
        string name,
        CategoryKind kind,
        int? parentId = null,
        string? color = null)
    {
        var nameResult = _validation.ValidateText(name, required: true, maxLength: 80);
        if (!nameResult.Success)
        {
            return nameResult.PropagateError<Category>();
        }

        Category category = kind == CategoryKind.Income
            ? new IncomeCategory(nameResult.Value!, parentId, color)
            : new ExpenseCategory(nameResult.Value!, parentId, color);

        var result = _categories.Insert(category);
        if (!result.Success)
        {
            return result.PropagateError<Category>();
        }

        return OperationResult<Category>.Ok(result.Value!);
    }

    /// <summary>Aktualizuje kategorię.</summary>
    public OperationResult<Category> Update(Category entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var nameResult = _validation.ValidateText(entity.Name, required: true, maxLength: 80);
        if (!nameResult.Success)
        {
            return nameResult.PropagateError<Category>();
        }

        entity.Name = nameResult.Value!;

        var result = _categories.Update(entity);
        if (!result.Success)
        {
            return result.PropagateError<Category>();
        }

        return OperationResult<Category>.Ok(result.Value!);
    }

    /// <summary>Ustawia status archiwizacji kategorii.</summary>
    public OperationResult<Category> SetArchived(int id, bool archived)
    {
        var result = _categories.GetById(id);
        if (!result.Success)
        {
            return result.PropagateError<Category>();
        }

        if (result.Value is null)
        {
            return OperationResult<Category>.Fail($"Nie znaleziono kategorii o identyfikatorze {id}.");
        }

        var category = result.Value;
        category.IsArchived = archived;

        var updateResult = _categories.Update(category);
        if (!updateResult.Success)
        {
            return updateResult.PropagateError<Category>();
        }

        return OperationResult<Category>.Ok(updateResult.Value!);
    }

    /// <summary>Usuwa kategorię.</summary>
    public OperationResult<bool> Delete(int id)
    {
        var result = _categories.Delete(id);
        if (!result.Success)
        {
            return result.PropagateError<bool>();
        }

        return OperationResult<bool>.Ok(result.Value);
    }
}
