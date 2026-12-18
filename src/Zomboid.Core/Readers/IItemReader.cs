using Zomboid.Core.Models;

namespace Zomboid.Core.Readers;

/// <summary>
/// Контракт читача даних. Щоб додати JSON або XML, достатньо реалізувати цей інтерфейс
/// (JsonItemReader, XmlItemReader) і зареєструвати його у <see cref="ItemReaderFactory"/>.
/// Решта бібліотеки (каталог, пошук, статистика, CLI) залишається без змін.
/// </summary>
public interface IItemReader
{
    /// <summary>Розширення файлів, які читає цей рідер, наприклад ".csv".</summary>
    IReadOnlyCollection<string> SupportedExtensions { get; }

    /// <summary>Лінивo читає предмети з потоку. Потік закриває викликач.</summary>
    IEnumerable<Item> Read(Stream stream);
}
