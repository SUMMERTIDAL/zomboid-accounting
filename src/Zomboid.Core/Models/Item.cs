namespace Zomboid.Core.Models;

/// <summary>
/// Один рядок таблиці обліку. Один і той самий ID може зустрічатися кілька разів
/// з різним станом (Condition), тому ID не є унікальним ключем рядка.
/// </summary>
public sealed record Item(int Id, string Name, string Type, Condition Condition, int Amount);
