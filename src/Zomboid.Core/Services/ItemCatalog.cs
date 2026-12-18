using Zomboid.Core.Models;
using Zomboid.Core.Readers;

namespace Zomboid.Core.Services;

/// <summary>
/// Каталог предметів у пам'яті. Не залежить від формату файлу: отримує готові <see cref="Item"/>.
/// Пошук за ID — O(1) через словник; пошук за назвою — лінійний прохід.
/// </summary>
public sealed class ItemCatalog
{
    private readonly List<Item> _items;
    private readonly Dictionary<int, List<Item>> _byId = new();

    public ItemCatalog(IEnumerable<Item> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = items.ToList();
        foreach (var item in _items)
        {
            if (!_byId.TryGetValue(item.Id, out var list))
                _byId[item.Id] = list = new List<Item>(1);
            list.Add(item);
        }
    }

    /// <summary>Читає файл (формат визначається за розширенням) і будує каталог.</summary>
    public static ItemCatalog LoadFromFile(string path, ItemReaderFactory? factory = null)
        => new((factory ?? ItemReaderFactory.CreateDefault()).ReadAll(path));

    public int Count => _items.Count;

    public IReadOnlyList<Item> Items => _items;

    /// <summary>Посторінковий вивід усіх предметів (сторінки нумеруються з 1).</summary>
    public Page<Item> GetPage(int pageNumber, int pageSize)
        => Page<Item>.Create(_items, pageNumber, pageSize);

    /// <summary>Усі рядки з цим ID (один предмет може мати кілька станів). Порожній список, якщо ID немає.</summary>
    public IReadOnlyList<Item> GetById(int id)
        => _byId.TryGetValue(id, out var list) ? list : Array.Empty<Item>();

    /// <summary>Пошук за назвою: без урахування регістру, за входженням підрядка.</summary>
    public IReadOnlyList<Item> SearchByName(string query)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        string q = query.Trim();
        return _items.Where(i => i.Name.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    /// <summary>Відсоток по станах для всіх предметів (вага рядка = Amount).</summary>
    public ConditionReport GetConditionReport() => BuildReport(_items);

    /// <summary>Відсоток по станах для предметів з точною назвою (без урахування регістру).</summary>
    public ConditionReport GetConditionReport(string itemName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(itemName);
        string n = itemName.Trim();
        return BuildReport(_items.Where(i => i.Name.Equals(n, StringComparison.OrdinalIgnoreCase)));
    }

    private static ConditionReport BuildReport(IEnumerable<Item> items)
    {
        var totals = Enum.GetValues<Condition>().ToDictionary(c => c, _ => 0L);
        foreach (var item in items)
            totals[item.Condition] += item.Amount;

        long total = totals.Values.Sum();
        var shares = totals
            .Select(kv => new ConditionShare(kv.Key, (int)kv.Value, total == 0 ? 0 : kv.Value * 100.0 / total))
            .ToList();
        return new ConditionReport((int)total, shares);
    }
}
