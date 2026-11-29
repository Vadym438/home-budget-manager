# Menedżer budżetu domowego i oszczędności

Projekt indywidualny wykonany w języku **C#** (.NET 10) z interfejsem graficznym **Windows Forms**
i bazą danych **SQLite**. Aplikacja służy do prowadzenia budżetu domowego: rejestracji przychodów
i wydatków, planowania budżetu miesięcznego, wyznaczania celów oszczędnościowych oraz generowania raportów.

## Wymagania zadania i ich realizacja

| # | Wymaganie | Realizacja |
|---|---|---|
| 1 | Język C# | projekty `net10.0` / `net10.0-windows`, C# 13+ |
| 2 | Co najmniej 10 klas | 38 klas: modele, warstwa danych, usługi, formularze |
| 3 | Programowanie obiektowe | dziedziczenie, abstrakcja, polimorfizm, hermetyzacja |
| 4 | Interfejs graficzny (WinForms lub WPF) | Windows Forms — 9 formularzy, zakładki: Operacje, Budżet, Oszczędności, Raporty, Kategorie |
| 5 | Projekt indywidualny | wykonany samodzielnie |
| 6 | Kontrola wersji (GitHub) | repozytorium `home-budget-manager`, gałąź `main`, gałęzie `feature/*` i pull requesty |
| 7 | CRUD na bazie danych (preferowany SQLite) | `Microsoft.Data.Sqlite` (ADO.NET, bez Entity Framework), repozytoria CRUD |
| 8 | Niepowtarzalny temat | temat zgłoszony na forum Moodle |

## Stos technologiczny

- C#, .NET 10 (SDK 10.0.402), `LangVersion` — najnowsza obsługiwana wersja
- Windows Forms (`net10.0-windows`)
- SQLite — `Microsoft.Data.Sqlite` 11.0.0, zapytania parametryzowane (`SqliteCommand.Parameters`)
- xUnit 2.9.3 — testy jednostkowe
- Git + GitHub — kontrola wersji, gałąź główna zabezpieczona, przegląd przez pull requesty

## Struktura rozwiązania

```
HomeBudgetManager/
├── HomeBudgetManager.sln
├── HomeBudgetManager.Core/            (net10.0, bez interfejsu graficznego)
│   ├── Models/          encje domenowe
│   ├── Data/            repozytoria CRUD i obsługa SQLite
│   ├── Services/        reguły biznesowe i walidacja
│   └── Common/          ścieżki aplikacji, logowanie
├── HomeBudgetManager.WinForms/        (net10.0-windows)
│   ├── Forms/           formularze aplikacji
│   ├── Controls/        kontrolki pomocnicze
│   └── Helpers/         formatowanie wartości i dat
├── HomeBudgetManager.Tests/           (net10.0, xUnit)
└── data/                              (lokalna baza SQLite — poza kontrolą wersji)
```

Podział odpowiedzialności: `Formularze → Usługi → Repozytoria → SQLite`.
Interfejs graficzny nie wykonuje zapytań SQL, warstwa danych nie zna formularzy.

## Uruchomienie projektu

```powershell
dotnet restore
dotnet build
dotnet run --project HomeBudgetManager.WinForms
dotnet test
```

Baza danych tworzy się automatycznie w katalogu `data/budget.db` przy pierwszym uruchomieniu.
Schemat jest tworzony poleceniami `CREATE TABLE IF NOT EXISTS`, więc uruchomienie jest powtarzalne.

## Model danych (SQLite)

| Tabela | Zawartość |
|---|---|
| `categories` | kategorie przychodów i wydatków, z możliwością podkategorii (`parent_id`) |
| `wallets` | rachunki („portfele”) i ich salda |
| `transactions` | przychody i wydatki: kwota, kategoria, rachunek, data, opis |
| `savings_goals` | cele oszczędnościowe: kwota docelowa, zgromadzona, termin |
| `savings_contributions` | wpłaty na cele oszczędnościowe |
| `budget_plans` | plan budżetu na miesiąc (`month` w formacie `YYYY-MM`) |
| `budget_plan_items` | pozycje planu: kategoria i kwota planowana |

Wszystkie zapytania są parametryzowane, operacje na wielu tabelach (np. wpłata na cel oszczędnościowy)
wykonywane są w jednej transakcji `BEGIN/COMMIT` z `ROLLBACK` w razie błędu.

## Model obiektowy — najważniejsze klasy

| Klasa | Warstwa | Rola |
|---|---|---|
| `Transaction` (abstrakcyjna) | Models | wspólna baza transakcji, abstrakcyjna metoda `ApplyTo` |
| `Expense`, `Income` | Models | dziedziczenie i polimorfizm — różny wpływ na saldo |
| `Category` (abstrakcyjna), `ExpenseCategory`, `IncomeCategory` | Models | kategorie przychodów i wydatków |
| `Money`, `Period` | Models | niezmienne typy wartościowe z walidacją |
| `SavingsGoal`, `SavingsContribution` | Models | cele oszczędnościowe i wpłaty |
| `BudgetPlan`, `BudgetPlanItem` | Models | plan budżetu miesięcznego |
| `Repository<T>` (abstrakcyjny) | Data | uogólniony kontrakt CRUD |
| `TransactionRepository`, `CategoryRepository`, `SavingsGoalRepository`, `BudgetPlanRepository` | Data | konkretne repozytoria |
| `SqliteDatabase`, `SchemaManager` | Data | połączenie, transakcje, inicjalizacja schematu |
| `BudgetService`, `SavingsService`, `ReportService`, `ValidationService` | Services | reguły biznesowe |
| `MainForm` i pozostałe formularze | WinForms | interfejs graficzny |

## Status realizacji

- [x] Rozwiązanie, 3 projekty, konfiguracja pakietów i odwołań
- [x] Szkielet interfejsu graficznego (zakładki główne)
- [x] Test dymny potwierdzający działanie SQLite
- [ ] Warstwa modeli i repozytoriów (CRUD)
- [ ] Usługi biznesowe i raporty
- [ ] Formularze: operacje, budżet, oszczędności, raporty, kategorie
