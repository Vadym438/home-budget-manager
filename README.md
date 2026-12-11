# Menedżer budżetu domowego i oszczędności

Aplikacja desktopowa do prowadzenia budżetu domowego: przychody i wydatki, plan budżetu
miesięcznego, cele oszczędnościowe oraz zestawienia.

## Technologie

- C# / .NET 10
- Windows Forms
- SQLite (`Microsoft.Data.Sqlite`)
- Git + GitHub — gałąź `main`, cały projekt w jednym pull requescie

## Uruchomienie

```powershell
dotnet restore
dotnet build
dotnet run --project HomeBudgetManager.WinForms
```

Baza danych `data/budget.db` tworzy się automatycznie przy pierwszym uruchomieniu.

## Struktura

```
HomeBudgetManager/
├── HomeBudgetManager.sln
├── HomeBudgetManager.Core/      # modele, repozytorium (SQL), usługi, formatowanie kwot
└── HomeBudgetManager.WinForms/  # okno główne z sześcioma zakładkami
```

## Zrzuty ekranu

**Operacje** — przychody i wydatki w miesiącu, dodawanie, poprawianie i usuwanie.

![Operacje](screenshots/okno-operacje.jpg)

**Budżet** — plan miesięczny kontra faktycznie wydane.

![Budżet](screenshots/okno-budzet.jpg)

**Oszczędności** — cele oszczędnościowe, postęp i historia wpłat.

![Oszczędności](screenshots/okno-oszczednosci.jpg)

**Portfele** — rachunki wraz z bieżącym saldem.

![Portfele](screenshots/okno-portfele.jpg)

**Raporty** — zestawienia kategorii i stan celów oszczędnościowych.

![Raporty](screenshots/okno-raporty.jpg)

## Autor

Projekt indywidualny autorstwa **Vadym438** (<https://github.com/Vadym438>).
