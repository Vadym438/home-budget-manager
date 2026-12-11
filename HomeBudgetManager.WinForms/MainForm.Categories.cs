using System.Windows.Forms;
using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;

namespace HomeBudgetManager.WinForms;

/// <summary>
/// Zakładka „Kategorie” — słownik kategorii wydatków i przychodów.
/// </summary>
public partial class MainForm
{
    private DataGridView _categoriesGrid = null!;
    private TextBox _categoryName = null!;
    private ComboBox _categoryKind = null!;

    /// <summary>Buduje zawartość zakładki „Kategorie”.</summary>
    private void BuildCategoriesTab()
    {
        _categoriesGrid = CreateGrid();
        _categoriesGrid.Columns.Add("name", "Nazwa");
        _categoriesGrid.Columns.Add("kind", "Rodzaj");
        _categoriesGrid.Columns[0].Width = 260;
        _categoriesGrid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _categoriesGrid.SelectionChanged += (_, _) => LoadSelectedCategory();

        _categoryName = CreateTextBox(260);

        _categoryKind = CreateCombo(170);
        _categoryKind.Items.Add(UiFormatter.FormatCategoryKind(CategoryKind.Expense));
        _categoryKind.Items.Add(UiFormatter.FormatCategoryKind(CategoryKind.Income));
        _categoryKind.SelectedIndex = 0;

        var form = CreateToolbar();
        form.Controls.Add(CreateLabel("Nazwa:"));
        form.Controls.Add(_categoryName);
        form.Controls.Add(CreateLabel("Rodzaj:"));
        form.Controls.Add(_categoryKind);

        var actions = CreateToolbar();
        actions.Controls.Add(CreateButton("Dodaj", (_, _) => Execute("Nie udało się zapisać kategorii", AddCategory)));
        actions.Controls.Add(CreateButton("Zaktualizuj", (_, _) => Execute("Nie udało się zapisać kategorii", UpdateCategory)));
        actions.Controls.Add(CreateButton("Wyczyść", (_, _) => ClearCategoryForm()));
        actions.Controls.Add(CreateButton("Usuń", (_, _) => Execute("Nie udało się usunąć kategorii", DeleteCategory)));
        actions.Controls.Add(CreateButton("Odśwież", (_, _) => Execute("Nie udało się odświeżyć listy", RefreshCategories)));

        var layout = CreateLayout(3);
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.Controls.Add(form, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(_categoriesGrid, 0, 2);

        _tabCategories.Controls.Add(layout);
    }

    /// <summary>Odświeża listę kategorii.</summary>
    private void RefreshCategories()
    {
        _categoriesGrid.Rows.Clear();
        foreach (var category in _repository.GetCategories())
        {
            var index = _categoriesGrid.Rows.Add(
                category.Name,
                UiFormatter.FormatCategoryKind(category.Kind));

            _categoriesGrid.Rows[index].Tag = category;
        }
    }

    /// <summary>Wczytuje wybraną kategorię do formularza.</summary>
    private void LoadSelectedCategory()
    {
        var category = SelectedCategory();
        if (category is null)
        {
            return;
        }

        _categoryName.Text = category.Name;
        _categoryKind.SelectedIndex = category.Kind == CategoryKind.Income ? 1 : 0;
    }

    /// <summary>Dodaje nową kategorię.</summary>
    private void AddCategory()
    {
        var name = _categoryName.Text.Trim();
        if (name.Length == 0)
        {
            throw new ArgumentException("Nazwa kategorii jest wymagana.");
        }

        var kind = _categoryKind.SelectedIndex == 1 ? CategoryKind.Income : CategoryKind.Expense;
        _repository.AddCategory(name, kind);

        ClearCategoryForm();
        RefreshCategories();
    }

    /// <summary>Zapisuje zmiany wybranej kategorii.</summary>
    private void UpdateCategory()
    {
        var category = SelectedCategory();
        if (category is null)
        {
            Warn("Najpierw wybierz kategorię z listy.");
            return;
        }

        var name = _categoryName.Text.Trim();
        if (name.Length == 0)
        {
            throw new ArgumentException("Nazwa kategorii jest wymagana.");
        }

        category.Name = name;
        category.Kind = _categoryKind.SelectedIndex == 1 ? CategoryKind.Income : CategoryKind.Expense;

        _repository.UpdateCategory(category);
        RefreshCategories();
    }

    /// <summary>Przygotowuje formularz do wpisania nowej kategorii.</summary>
    private void ClearCategoryForm()
    {
        _categoryName.Clear();
        _categoryKind.SelectedIndex = 0;
        _categoryName.Focus();
    }

    /// <summary>Usuwa wybraną kategorię.</summary>
    private void DeleteCategory()
    {
        var category = SelectedCategory();
        if (category is null)
        {
            Warn("Najpierw wybierz kategorię z listy.");
            return;
        }

        var question = $"Czy na pewno usunąć kategorię „{category.Name}”? " +
                       "Operacje do niej przypisane uniemożliwią usunięcie.";
        if (!Confirm(question, "Potwierdzenie usunięcia"))
        {
            return;
        }

        _repository.DeleteCategory(category.Id);
        ClearCategoryForm();
        RefreshCategories();
    }

    /// <summary>Wybrana kategoria z tabeli albo <c>null</c>.</summary>
    private Category? SelectedCategory() => _categoriesGrid.CurrentRow?.Tag as Category;
}
