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
    private int? _categoryEditingId;

    /// <summary>Buduje zawartość zakładki „Kategorie”.</summary>
    private void BuildCategoriesTab()
    {
        _categoriesGrid = CreateGrid();
        _categoriesGrid.Columns.Add("name", "Nazwa");
        _categoriesGrid.Columns.Add("kind", "Rodzaj");
        _categoriesGrid.Columns[0].Width = 260;
        _categoriesGrid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        _categoryName = new TextBox { Width = 260, Margin = new Padding(3, 5, 12, 3) };

        _categoryKind = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 170,
            Margin = new Padding(3, 4, 12, 3)
        };

        _categoryKind.Items.Add(UiFormatter.FormatCategoryKind(CategoryKind.Expense));
        _categoryKind.Items.Add(UiFormatter.FormatCategoryKind(CategoryKind.Income));
        _categoryKind.SelectedIndex = 0;

        var form = CreateToolbar();
        form.Controls.Add(CreateLabel("Nazwa:"));
        form.Controls.Add(_categoryName);
        form.Controls.Add(CreateLabel("Rodzaj:"));
        form.Controls.Add(_categoryKind);

        var actions = CreateToolbar();
        actions.Controls.Add(CreateButton("Nowy", (_, _) => ClearCategoryForm()));
        actions.Controls.Add(CreateButton("Zapisz", (_, _) => Execute("Nie udało się zapisać kategorii", SaveCategory)));
        actions.Controls.Add(CreateButton("Edytuj", (_, _) => Execute("Nie udało się wczytać kategorii", EditCategory)));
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

    /// <summary>Zapisuje kategorię z formularza — nową albo edytowaną.</summary>
    private void SaveCategory()
    {
        var name = _categoryName.Text.Trim();
        if (name.Length == 0)
        {
            Warn("Nazwa kategorii jest wymagana.");
            return;
        }

        var kind = _categoryKind.SelectedIndex == 1 ? CategoryKind.Income : CategoryKind.Expense;

        if (_categoryEditingId.HasValue)
        {
            var category = _repository.GetCategories().FirstOrDefault(item => item.Id == _categoryEditingId.Value);
            if (category is null)
            {
                Warn("Nie znaleziono kategorii do edycji.");
                return;
            }

            category.Name = name;
            category.Kind = kind;
            _repository.UpdateCategory(category);
        }
        else
        {
            _repository.AddCategory(name, kind);
        }

        ClearCategoryForm();
        RefreshCategories();
    }

    /// <summary>Wczytuje wybraną kategorię do formularza.</summary>
    private void EditCategory()
    {
        var category = SelectedCategory();
        if (category is null)
        {
            Warn("Najpierw wybierz kategorię z listy.");
            return;
        }

        _categoryEditingId = category.Id;
        _categoryName.Text = category.Name;
        _categoryKind.SelectedIndex = category.Kind == CategoryKind.Income ? 1 : 0;
    }

    /// <summary>Przygotowuje formularz do wpisania nowej kategorii.</summary>
    private void ClearCategoryForm()
    {
        _categoryEditingId = null;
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
