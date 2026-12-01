# Menedżer budżetu domowego i oszczędności

Projekt indywidualny wykonany w języku **C#** (.NET 10) z interfejsem graficznym **Windows Forms**
i bazą danych **SQLite**. Aplikacja służy do prowadzenia budżetu domowego: rejestracji przychodów
i wydatków, planowania budżetu miesięcznego, wyznaczania celów oszczędnościowych oraz generowania raportów.

## Wymagania zadania i ich realizacja

| # | Wymaganie | Realizacja |
|---|---|---|
| 1 | Język C# | projekty `net10.0` / `net10.0-windows`, C# 13+ |
| 2 | Co najmniej 10 klas | **20 klas**: 18 produkcyjnych (modele, warstwa danych, usługi, aplikacja) i 2 testowe |
| 3 | Programowanie obiektowe | dziedziczenie, abstrakcja, polimorfizm, hermetyzacja |
| 4 | Interfejs graficzny (WinForms lub WPF) | Windows Forms — jedno okno główne z 6 zakładkami oraz 2 okna dialogowe |
| 5 | Projekt indywidualny | wykonany samodzielnie |
| 6 | Kontrola wersji (GitHub) | repozytorium `home-budget-manager`, gałąź `main`, gałęzie `feature/*` i pull requesty |
| 7 | CRUD na bazie danych (preferowany SQLite) | `Microsoft.Data.Sqlite` (ADO.NET, bez Entity Framework), klasa `Repository` z pełnym CRUD |
| 8 | Niepowtarzalny temat | temat zgłoszony na forum Moodle |

## Stos technologiczny

- C#, .NET 10 (SDK 10.0.402), `LangVersion` — najnowsza obsługiwana wersja
- Windows Forms (`net10.0-windows`)
- SQLite — `Microsoft.Data.Sqlite` 11.0.0, zapytania parametryzowane (`SqliteCommand.Parameters`)
- xUnit 2.9.3 — testy jednostkowe (19 testów)
- Git + GitHub — kontrola wersji, gałąź główna zabezpieczona, przegląd przez pull requesty

## Struktura rozwiązania

```
HomeBudgetManager/
├── HomeBudgetManager.sln
├── HomeBudgetManager.Core/            (net10.0, bez interfejsu graficznego)
│   ├── Models/          encje domenowe (9 klas)
│   ├── Data/            połączenie ze schematem i cały SQL (2 klasy)
│   ├── Services/        reguły biznesowe i zestawienia (2 klasy)
│   └── Common/          formatowanie wartości dla interfejsu (1 klasa)
├── HomeBudgetManager.WinForms/        (net10.0-windows)
│   ├── Program.cs       punkt wejścia i miejsce składania zależności (1 klasa)
│   ├── MainForm.cs      okno główne — wspólna część (1 klasa, 7 plików)
│   ├── MainForm.*.cs    zakładki: Operacje, Budżet, Oszczędności, Portfele, Raporty, Kategorie
│   ├── TransactionDialog.cs   okno dodawania i edycji operacji (1 klasa)
│   └── ContributionDialog.cs  okno rejestracji wpłaty na cel (1 klasa)
├── HomeBudgetManager.Tests/           (net10.0, xUnit)
│   ├── ModelTests.cs        testy modeli domenowych (1 klasa)
│   └── RepositoryTests.cs   testy warstwy danych na bazie tymczasowej (1 klasa)
└── data/                              (lokalna baza SQLite — poza kontrolą wersji)
```

Podział odpowiedzialności: `Formularze → Usługi → Repozytorium → SQLite`.
Interfejs graficzny nie wykonuje zapytań SQL, warstwa danych nie zna formularzy.
Błędy przekazywane są **wyjątkami z polskimi komunikatami** — okno główne przechwytuje je
i pokazuje użytkownikowi w postaci `MessageBox`.

## Architektura

```mermaid
graph TD
    UI[WinForms: MainForm + 2 okna dialogowe] --> SVC[Core/Services: BudgetService, SavingsService]
    SVC --> REP[Core/Data: Repository]
    REP --> DB[(SQLite: budget.db)]
    UI -.->|Program: punkt składania| REP
```

Schemat dziedziczenia modeli:

```mermaid
classDiagram
    class Transaction {
        <<abstrakcyjna>>
        +Money Amount
        +int CategoryId
        +int Sign
        +TransactionKind Kind
        +ApplyTo(Wallet)
        +RevertFrom(Wallet)
    }
    class Expense
    class Income
    Transaction <|-- Expense
    Transaction <|-- Income

    class Money {
        +decimal Value
        +Plus(Money)
        +Minus(Money)
    }
    class Period {
        +DateTime From
        +DateTime To
        +Contains(DateTime)
    }
    class Wallet {
        +Money Balance
        +Apply(Money, int)
    }
```

## Model obiektowy — 20 klas

| Klasa | Warstwa | Rola |
|---|---|---|
| `Transaction` (abstrakcyjna) | Models | wspólna baza transakcji, abstrakcyjne `Sign`, `Kind`, `ApplyTo`, `RevertFrom` |
| `Expense`, `Income` | Models | dziedziczenie i polimorfizm — różny wpływ na saldo portfela |
| `Category` | Models | kategoria przychodów lub wydatków (pole `CategoryKind`) |
| `Money`, `Period` | Models | niezmienne typy wartościowe z walidacją |
| `Wallet` | Models | portfel i jego bieżące saldo |
| `SavingsGoal`, `SavingsContribution` | Models | cel oszczędnościowy i wpłata |
| `Database` | Data | połączenie ze SQLite, schemat, kopia zapasowa, migracja wersji |
| `Repository` | Data | cały SQL projektu w jednej klasie: CRUD dla sześciu tabel |
| `BudgetService` | Services | podsumowanie okresu, plan kontra wykonanie, zestawienia kategorii |
| `SavingsService` | Services | cele oszczędnościowe, wpłaty, historia |
| `UiFormatter` | Common | formatowanie kwot, dat i procentów po polsku oraz odczyt kwot z pól tekstowych |
| `Program` | WinForms | punkt wejścia i miejsce składania zależności |
| `MainForm` | WinForms | okno główne z sześcioma zakładkami (klasa częściowa, 7 plików) |
| `TransactionDialog` | WinForms | okno dialogowe dodawania i edycji operacji |
| `ContributionDialog` | WinForms | okno dialogowe wpłaty na cel oszczędnościowy |
| `ModelTests` | Tests | testy modeli domenowych |
| `RepositoryTests` | Tests | testy warstwy danych na bazie tymczasowej |

Oprócz klas projekt zawiera trzy typy wyliczeniowe (`CategoryKind`, `TransactionKind`,
`WalletType`) oraz krotki (tuple) używane zamiast dodatkowych klas DTO.

### Jak utrzymano małą liczbę klas

- **Jedna klasa `Repository`** zamiast uogólnionego `Repository<T>` i sześciu klas pochodnych.
- **Jedna klasa `Database`** — połączenie, schemat, kopia zapasowa i migracja wersji schematu.
- **Dwie klasy usług** — podsumowania zwraca `BudgetService`, cele obsługuje `SavingsService`.
- **Krotki zamiast klas DTO** — wyniki zestawień to `(Money Income, Money Expenses, …)`.
- **`MainForm` jako klasa częściowa** — sześć zakładek w siedmiu plikach, ale wciąż jedna klasa.
- **Błędy jako wyjątki** zamiast klasy `OperationResult<T>` — komunikaty niosą polskie opisy,
  a okno główne je przechwytuje.
- **Brak osobnych klas okien dialogowych** — zatwierdzone dane to zwykłe właściwości okna.

## Autor

Projekt indywidualny autorstwa **Vadym438** (<https://github.com/Vadym438>).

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
| `categories` | nazwa i rodzaj kategorii (`income` / `expense`) |
| `wallets` | rachunki („portfele”), rodzaj i bieżące saldo |
| `transactions` | przychody i wydatki: kwota, kategoria, portfel, data, opis |
| `savings_goals` | cele oszczędnościowe: kwota docelowa, zgromadzona, termin |
| `savings_contributions` | wpłaty na cele oszczędnościowe |
| `budget_plan` | plan budżetu na miesiąc (`month` w formacie `YYYY-MM`) — klucz główny `(month, category_id)` |

Wszystkie zapytania są parametryzowane, operacje na wielu tabelach (np. zapis operacji wraz
z korektą salda portfela albo wpłata na cel oszczędnościowy) wykonywane są w jednej transakcji
`BEGIN/COMMIT` z `ROLLBACK` w razie błędu.

Przed zmianą schematu aplikacja tworzy kopię zapasową bazy (`VACUUM INTO` → `budget.db.bak`),
a starsze tabele są usuwane i tworzone od nowa — migracja jest automatyczna.

## Zakładki aplikacji

| Zakładka | Zawartość |
|---|---|
| Operacje | lista przychodów i wydatków za miesiąc, dodawanie, edycja, usuwanie, podsumowanie okresu |
| Budżet | planowana kwota w kolumnie do edycji, faktycznie wydane, różnica i informacja o przekroczeniu |
| Oszczędności | cele z postępem realizacji, dodawanie i edycja celu, rejestracja wpłat, historia wpłat |
| Portfele | słownik rachunków z rodzajem i saldem, które zmienia się wraz z operacjami |
| Raporty | wydatki i przychody w podziale na kategorie oraz stan celów oszczędnościowych |
| Kategorie | słownik kategorii przychodów i wydatków: dodawanie, edycja, usuwanie |

## Status realizacji

- [x] Rozwiązanie, 3 projekty, konfiguracja pakietów i odwołań
- [x] Warstwa modeli — 9 klas domenowych
- [x] Warstwa danych — 2 klasy: schemat i cały SQL w jednym repozytorium
- [x] Usługi biznesowe — 2 klasy: budżet i oszczędności
- [x] Interfejs graficzny — 6 zakładek w jednym oknie, 2 okna dialogowe, punkt składania aplikacji
- [x] Testy jednostkowe — 19 testów modeli i warstwy danych
- [x] Kopia zapasowa bazy danych i automatyczna migracja schematu
