namespace BudgetCalculator.Models;

/// <summary>
/// Входные данные, которые клиент передаёт для расчёта стоимости.
/// </summary>
public class BudgetRequest
{
    public decimal DailyCost { get; set; }

    public int Days { get; set; }

    public bool IncludeInsurance { get; set; }
}
