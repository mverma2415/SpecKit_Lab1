using MediatR;
using TEN.Application.Facilities.Interfaces;
using TEN.Domain.Models;

namespace TEN.Application.Facilities.Queries.GetMonthlyProduction;

public class GetMonthlyProductionQueryHandler : IRequestHandler<GetMonthlyProductionQuery, IEnumerable<MonthlyProduction>>
{
    private readonly IEnergyDataProvider _dataProvider;

    public GetMonthlyProductionQueryHandler(IEnergyDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    public async Task<IEnumerable<MonthlyProduction>> Handle(GetMonthlyProductionQuery request, CancellationToken cancellationToken)
    {
        return await _dataProvider.GetMonthlyProductionAsync();
    }
}
