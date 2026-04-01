using TEN.Domain.Models;

namespace TEN.Application.Facilities.Interfaces;

public interface IEnergyDataProvider
{
    Task<IEnumerable<Facility>> GetFacilitiesAsync();
    Task<IEnumerable<MonthlyProduction>> GetMonthlyProductionAsync();
}
