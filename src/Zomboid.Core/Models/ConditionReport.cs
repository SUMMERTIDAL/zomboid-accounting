namespace Zomboid.Core.Models;

/// <summary>Частка предметів в одному стані (за сумою Amount).</summary>
public sealed record ConditionShare(Condition Condition, int Amount, double Percent);

/// <summary>Процентне співвідношення станів. Для порожньої вибірки TotalAmount = 0 і всі відсотки = 0.</summary>
public sealed record ConditionReport(int TotalAmount, IReadOnlyList<ConditionShare> Shares);
