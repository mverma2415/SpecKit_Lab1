namespace TEN.Domain.Models;

public class MonthlyProduction
{
    public string Month { get; set; } = string.Empty;
    public double ProductionMWh { get; set; }
    public double ConsumptionMWh { get; set; }
}
