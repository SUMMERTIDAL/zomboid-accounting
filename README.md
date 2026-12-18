# Zomboid Accounting System

Бібліотека, CLI та тести для обліку предметів першої необхідності (практичне завдання, кроки 1–2). C# / .NET 8.

## Структура

```
src/Zomboid.Core    бібліотека: моделі, читачі файлів (CSV), каталог, пагінація, статистика
src/Zomboid.Cli     консольний застосунок (команда `zomboid`)
tests/Zomboid.Tests юніт-тести (xUnit)
docs/class-diagram.md  діаграма класів (MermaidJS)
data/items.csv      приклад таблиці
```

## Запуск

```bash
dotnet build
dotnet test

dotnet run --project src/Zomboid.Cli -- list   data/items.csv --page 1 --page-size 5
dotnet run --project src/Zomboid.Cli -- get    data/items.csv --id 2
dotnet run --project src/Zomboid.Cli -- search data/items.csv --name nail
dotnet run --project src/Zomboid.Cli -- stats  data/items.csv
dotnet run --project src/Zomboid.Cli -- stats  data/items.csv --name Nails
```

## Функції бібліотеки (крок 1)

| Вимога | Реалізація |
|---|---|
| Прочитати .csv | `ItemCatalog.LoadFromFile(path)` / `CsvItemReader` |
| Посторінковий вивід | `ItemCatalog.GetPage(page, pageSize)` |
| Предмет за ID | `ItemCatalog.GetById(id)` (словник, O(1)) |
| Пошук за назвою | `ItemCatalog.SearchByName(text)` (без урахування регістру, за підрядком) |
| JSON/XML у майбутньому | інтерфейс `IItemReader` + `ItemReaderFactory.Register(...)` |

## CLI (крок 2)

| Команда | Дія |
|---|---|
| `list <file> [--page N] [--page-size N]` | вивід усіх предметів по сторінках (за замовчуванням 20 на сторінку) |
| `get <file> --id N` | усі рядки з цим ID |
| `search <file> --name TEXT` | пошук за назвою (теж посторінково) |
| `stats <file>` | відсоток по станах для всіх предметів |
| `stats <file> --name TEXT` | відсоток по станах для предмета з цією назвою |

Коди завершення: `0` — успіх, `1` — помилка використання, `2` — помилка файлу або даних.

## Рішення, які варто знати

- **ID не унікальний.** У прикладі завдання `Nails` має два рядки (Good та Bad) з ID = 2, тому `GetById` повертає список.
- **Відсотки рахуються за кількістю (Amount):** Mint 10 шт. і Good 90 шт. дають 10% / 90%, а не 50% / 50%.
- **Формат CSV:** перший рядок — заголовок `ID, Name, Type, Condition, Amount`; порядок колонок довільний; підтримуються лапки, коми в значеннях (`"Rope, 10m"`), UTF-8 BOM та порожні рядки з Google Sheets.
- **Помилки даних** повідомляють номер рядка: `Line 12: Invalid Amount 'abc'...`.
- **Продуктивність:** 200 000 рядків читаються і відображаються приблизно за 0,5 с.

## GitHub (крок 0)

```bash
git init
git add .
git commit -m "Zomboid Accounting System: CSV library and CLI"
git branch -M main
git remote add origin https://github.com/<your-name>/zomboid-accounting.git
git push -u origin main
```
