using TEN.Application.Facilities.Interfaces;
using TEN.Domain.Models;

namespace TEN.Infrastructure;

public class EnergyDataProvider : IEnergyDataProvider
{
    // TODO: replace with EF Core / PostgreSQL queries (see branch 006-database-driven-energy)
    private static readonly List<Facility> Facilities =
    [
        new Facility { Id = 1,  Name = "Qatar North Field LNG Train A",             Location = "Ras Laffan, Qatar",                       Type = "LNG",                Status = "active",      CapacityMW = 420 },
        new Facility { Id = 2,  Name = "Qatar North Field LNG Train B",             Location = "Ras Laffan, Qatar",                       Type = "LNG",                Status = "active",      CapacityMW = 430 },
        new Facility { Id = 3,  Name = "Northern Lights CO2 Export Terminal",       Location = "Oygarden, Norway",                        Type = "Carbon Capture",     Status = "active",      CapacityMW = 95  },
        new Facility { Id = 4,  Name = "Oslo Waste-to-Energy Carbon Capture Plant", Location = "Oslo, Norway",                            Type = "Carbon Capture",     Status = "active",      CapacityMW = 110 },
        new Facility { Id = 5,  Name = "Sines Advanced Biofuels Unit",              Location = "Sines, Portugal",                         Type = "Sustainable Fuels",  Status = "active",      CapacityMW = 160 },
        new Facility { Id = 6,  Name = "Sines Renewable Hydrogen Electrolyzer",     Location = "Sines, Portugal",                         Type = "Hydrogen",           Status = "active",      CapacityMW = 100 },
        new Facility { Id = 7,  Name = "Ruwais Low-Carbon LNG Train 1",             Location = "Ruwais, Abu Dhabi, UAE",                  Type = "LNG",                Status = "active",      CapacityMW = 390 },
        new Facility { Id = 8,  Name = "Teesside NZT Power CCS Station",            Location = "Teesside, United Kingdom",                Type = "Carbon Capture",     Status = "maintenance", CapacityMW = 310 },
        new Facility { Id = 9,  Name = "Donaldsonville Blue Ammonia Complex",       Location = "Donaldsonville, Louisiana, United States", Type = "Ammonia",            Status = "active",      CapacityMW = 275 },
        new Facility { Id = 10, Name = "Reju Textile Regeneration Plant",           Location = "France",                                  Type = "Circular Materials", Status = "maintenance", CapacityMW = 45  },
    ];

    private static readonly List<MonthlyProduction> MonthlyData =
    [
        new MonthlyProduction { Month = "Jul", ProductionMWh = 12410, ConsumptionMWh = 10557 },
        new MonthlyProduction { Month = "Aug", ProductionMWh = 12925, ConsumptionMWh = 11088 },
        new MonthlyProduction { Month = "Sep", ProductionMWh = 12051, ConsumptionMWh = 10300 },
        new MonthlyProduction { Month = "Oct", ProductionMWh = 11306, ConsumptionMWh = 9547  },
        new MonthlyProduction { Month = "Nov", ProductionMWh = 10831, ConsumptionMWh = 9130  },
        new MonthlyProduction { Month = "Dec", ProductionMWh = 10415, ConsumptionMWh = 8747  },
        new MonthlyProduction { Month = "Jan", ProductionMWh = 10659, ConsumptionMWh = 8966  },
        new MonthlyProduction { Month = "Feb", ProductionMWh = 11199, ConsumptionMWh = 9438  },
        new MonthlyProduction { Month = "Mar", ProductionMWh = 11760, ConsumptionMWh = 9937  },
    ];

    public Task<IEnumerable<Facility>> GetFacilitiesAsync()
        => Task.FromResult<IEnumerable<Facility>>(Facilities);

    public Task<IEnumerable<MonthlyProduction>> GetMonthlyProductionAsync()
        => Task.FromResult<IEnumerable<MonthlyProduction>>(MonthlyData);
}
