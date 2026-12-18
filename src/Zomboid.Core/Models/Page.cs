namespace Zomboid.Core.Models;

/// <summary>Одна сторінка результатів для посторінкового виводу (нумерація сторінок з 1).</summary>
public sealed class Page<T>
{
    public IReadOnlyList<T> Items { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
    public int TotalItems { get; }
    public int TotalPages => TotalItems == 0 ? 0 : (int)Math.Ceiling(TotalItems / (double)PageSize);

    public Page(IReadOnlyList<T> items, int pageNumber, int pageSize, int totalItems)
    {
        Items = items;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalItems = totalItems;
    }

    /// <summary>Вирізає сторінку зі списку. Сторінка поза межами повертає порожній список.</summary>
    public static Page<T> Create(IReadOnlyList<T> source, int pageNumber, int pageSize)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number starts from 1.");
        if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be positive.");

        long skip = (long)(pageNumber - 1) * pageSize;
        var items = skip >= source.Count
            ? Array.Empty<T>()
            : source.Skip((int)skip).Take(pageSize).ToArray();
        return new Page<T>(items, pageNumber, pageSize, source.Count);
    }
}
