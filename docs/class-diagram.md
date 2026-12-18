# Діаграма класів (MermaidJS)

```mermaid
classDiagram
    direction LR

    namespace Zomboid.Core.Models {
        class Item {
            <<record>>
            +int Id
            +string Name
            +string Type
            +Condition Condition
            +int Amount
        }
        class Condition {
            <<enumeration>>
            Mint
            Good
            Average
            Bad
        }
        class Page~T~ {
            +IReadOnlyList~T~ Items
            +int PageNumber
            +int PageSize
            +int TotalItems
            +int TotalPages
            +Create(source, pageNumber, pageSize)$ Page~T~
        }
        class ConditionShare {
            <<record>>
            +Condition Condition
            +int Amount
            +double Percent
        }
        class ConditionReport {
            <<record>>
            +int TotalAmount
            +IReadOnlyList~ConditionShare~ Shares
        }
    }

    namespace Zomboid.Core.Readers {
        class IItemReader {
            <<interface>>
            +IReadOnlyCollection~string~ SupportedExtensions
            +Read(Stream stream) IEnumerable~Item~
        }
        class CsvItemReader {
            +Read(Stream stream) IEnumerable~Item~
        }
        class JsonItemReader {
            <<planned>>
            +Read(Stream stream) IEnumerable~Item~
        }
        class XmlItemReader {
            <<planned>>
            +Read(Stream stream) IEnumerable~Item~
        }
        class CsvParser {
            <<internal static>>
            +Parse(TextReader reader, char delimiter)$ IEnumerable~CsvRecord~
        }
        class ItemReaderFactory {
            +CreateDefault()$ ItemReaderFactory
            +Register(IItemReader reader)
            +GetReader(string path) IItemReader
            +ReadAll(string path) IReadOnlyList~Item~
        }
        class ItemFormatException {
            +int LineNumber
        }
    }

    namespace Zomboid.Core.Services {
        class ItemCatalog {
            +int Count
            +IReadOnlyList~Item~ Items
            +LoadFromFile(string path, ItemReaderFactory factory)$ ItemCatalog
            +GetPage(int pageNumber, int pageSize) Page~Item~
            +GetById(int id) IReadOnlyList~Item~
            +SearchByName(string query) IReadOnlyList~Item~
            +GetConditionReport() ConditionReport
            +GetConditionReport(string itemName) ConditionReport
        }
    }

    namespace Zomboid.Cli {
        class CliApp {
            +Run(string[] args) int
        }
        class CliOptions {
            <<internal>>
            +Parse(args, allowed)$ CliOptions
            +GetString(string key) string
            +GetInt(string key) int?
        }
        class TableFormatter {
            <<internal static>>
            +Format(IReadOnlyList~Item~ items)$ string
        }
    }

    IItemReader <|.. CsvItemReader
    IItemReader <|.. JsonItemReader : майбутнє
    IItemReader <|.. XmlItemReader : майбутнє
    CsvItemReader ..> CsvParser : uses
    CsvItemReader ..> ItemFormatException : throws
    ItemReaderFactory o-- "*" IItemReader : реєструє
    ItemCatalog ..> ItemReaderFactory : LoadFromFile
    ItemCatalog "1" o-- "*" Item
    ItemCatalog ..> Page~T~ : creates
    ItemCatalog ..> ConditionReport : creates
    ConditionReport "1" *-- "4" ConditionShare
    ConditionShare --> Condition
    Item --> Condition
    CliApp ..> ItemCatalog : uses
    CliApp ..> ItemReaderFactory : uses
    CliApp ..> CliOptions : uses
    CliApp ..> TableFormatter : uses
```

## Як додати JSON / XML

1. Створити клас `JsonItemReader : IItemReader` (`SupportedExtensions = [".json"]`).
2. Зареєструвати його: `factory.Register(new JsonItemReader())` (або додати в `ItemReaderFactory.CreateDefault()`).

`ItemCatalog`, CLI та решта коду не змінюються: вони працюють лише з `Item` та `IItemReader`.
Це принцип відкритості/закритості (OCP): бібліотека відкрита для розширення, закрита для змін.
