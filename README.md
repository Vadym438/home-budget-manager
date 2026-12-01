# Menedżer budżetu domowego i oszczędności

Projekt indywidualny wykonany w języku **C#** (.NET 10) z interfejsem graficznym **Windows Forms**
i bazą danych **SQLite**. Aplikacja służy do prowadzenia budżetu domowego: rejestracji przychodów
i wydatków, planowania budżetu miesięcznego, wyznaczania celów oszczędnościowych oraz generowania raportów.

## Wymagania zadania i ich realizacja

| # | Wymaganie | Realizacja |
|---|---|---|
| 1 | Język C# | projekty `net10.0` / `net10.0-windows`, C# 13+ |
| 2 | Co najmniej 10 klas | 47 klas: 36 produkcyjnych (modele, warstwa danych, usługi, aplikacja) i 11 testowych |
| 3 | Programowanie obiektowe | dziedziczenie, abstrakcja, polimorfizm, hermetyzacja |
| 4 | Interfejs graficzny (WinForms lub WPF) | Windows Forms — zakładki: Operacje, Budżet, Oszczędności, Raporty, Kategorie |
| 5 | Projekt indywidualny | wykonany samodzielnie |
| 6 | Kontrola wersji (GitHub) | repozytorium `home-budget-manager`, gałąź `main`, gałęzie `feature/*` i pull requesty |
| 7 | CRUD na bazie danych (preferowany SQLite) | `Microsoft.Data.Sqlite` (ADO.NET, bez Entity Framework), repozytoria CRUD |
| 8 | Niepowtarzalny temat | temat zgłoszony na forum Moodle |

## Stos technologiczny

- C#, .NET 10 (SDK 10.0.402), `LangVersion` — najnowsza obsługiwana wersja
- Windows Forms (`net10.0-windows`)
- SQLite — `Microsoft.Data.Sqlite` 11.0.0, zapytania parametryzowane (`SqliteCommand.Parameters`)
- xUnit 2.9.3 — testy jednostkowe (93 testy)
- Git + GitHub — kontrola wersji, gałąź główna zabezpieczona, przegląd przez pull requesty

## Struktura rozwiązania

```
HomeBudgetManager/
├── HomeBudgetManager.sln
├── HomeBudgetManager.Core/            (net10.0, bez interfejsu graficznego)
│   ├── Models/          encje domenowe (14 klas)
│   ├── Data/            repozytoria CRUD i obsługa SQLite (9 klas)
│   ├── Services/        reguły biznesowe i zestawienia (8 klas)
│   └── Common/          wynik operacji, ścieżki aplikacji, logowanie (3 klasy)
├── HomeBudgetManager.WinForms/        (net10.0-windows)
│   ├── Forms/           formularze aplikacji
│   ├── Controls/        kontrolki pomocnicze (do uzupełnienia)
│   └── Helpers/         formatowanie wartości i dat (do uzupełnienia)
├── HomeBudgetManager.Tests/           (net10.0, xUnit)
│   ├── Models/          testy modeli domenowych
│   ├── Data/            testy repozytoriów na bazie tymczasowej
│   └── Services/        testy usług biznesowych
└── data/                              (lokalna baza SQLite — poza kontrolą wersji)
```

Podział odpowiedzialności: `Formularze → Usługi → Repozytoria → SQLite`.
Interfejs graficzny nie wykonuje zapytań SQL, warstwa danych nie zna formularzy.
Warstwa danych zwraca wynik opisany typem `OperationResult<T>` zamiast rzucać wyjątki
do warstwy prezentacji.

## Uruchomienie projektu

```powershell
dotnet restore
dotnet build
dotnet run --project HomeBudgetManager.WinForms
dotnet test
```

Baza danych tworzy się automatycznie w katalogu `data/budget.db` przy pierwszym uruchomieniu.
Schemat jest tworzony poleceniami `CREATE TABLE IF NOT EXISTS`, więc uruchomienie jest powtarzalne.
Inicjalizację bazy wykonuje `Program.Main` przed uruchomieniem okna głównego.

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
| `recurring_payments` | cykliczne płatności (reprezentacja modelu, repozytorium w przygotowaniu) |

Wszystkie zapytania są parametryzowane, operacje na wielu tabelach (np. wpłata na cel oszczędnościowy)
wykonywane są w jednej transakcji `BEGIN/COMMIT` z `ROLLBACK` w razie błędu.

## Model obiektowy — najważniejsze klasy

| Klasa | Warstwa | Rola |
|---|---|---|
| `Transaction` (abstrakcyjna) | Models | wspólna baza transakcji, abstrakcyjna metoda `ApplyTo` |
| `Expense`, `Income` | Models | dziedziczenie i polimorfizm — różny wpływ na saldo |
| `Category` (abstrakcyjna), `ExpenseCategory`, `IncomeCategory` | Models | kategorie przychodów i wydatków |
| `Money`, `Period` | Models | niezmienne typy wartościowe z walidacją |
| `Wallet` | Models | portfel i jego bieżące saldo |
| `SavingsGoal`, `SavingsContribution` | Models | cele oszczędnościowe i wpłaty |
| `BudgetPlan`, `BudgetPlanItem` | Models | plan budżetu miesięcznego |
| `RecurringPayment` | Models | cykliczna płatność |
| `Repository<T>` (abstrakcyjny) | Data | uogólniony kontrakt CRUD |
| `TransactionRepository`, `CategoryRepository`, `WalletRepository`, `SavingsGoalRepository`, `BudgetPlanRepository` | Data | konkretne repozytoria |
| `SqliteDatabase`, `SchemaManager`, `SqliteRowMapper` | Data | połączenie, transakcje, inicjalizacja schematu, mapowanie kolumn |
| `BudgetService` | Services | podsumowanie okresu oraz plan kontra wykonanie |
| `SavingsService` | Services | wpłaty na cele oszczędnościowe i stan realizacji |
| `ReportService` | Services | zestawienia wydatków i przychodów według kategorii |
| `ValidationService` | Services | walidacja kwot, kategorii, dat i tekstów |
| `BudgetSummary`, `CategorySummary`, `SavingsGoalSummary`, `CategoryReportRow` | Services | modele danych zestawień gotowe do wyświetlenia |
| `OperationResult<T>` | Common | jednoznaczny wynik operacji zamiast wyjątków |
| `AppPaths`, `LogWriter` | Common | ścieżki plików aplikacji i zapisywanie logów |
| `MainForm` | WinForms | interfejs graficzny |

## Status realizacji

- [x] Rozwiązanie, 3 projekty, konfiguracja pakietów i odwołań
- [x] Szkielet interfejsu graficznego (zakładki główne)
- [x] Warstwa modeli — 14 klas domenowych
- [x] Warstwa danych — 9 klas: schemat, mapowanie i repozytoria CRUD
- [x] Usługi biznesowe — 8 klas: budżet, oszczędności, raporty, walidacja
- [x] Testy jednostkowe — 93 testy modeli, repozytoriów i usług
- [ ] Formularze: operacje, budżet, oszczędności, raporty, kategorie
- [ ] Repożytorium cyklicznych płatności
