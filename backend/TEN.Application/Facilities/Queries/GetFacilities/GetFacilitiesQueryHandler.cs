using MediatR;
using TEN.Application.Facilities.Interfaces;
using TEN.Domain.Models;

namespace TEN.Application.Facilities.Queries.GetFacilities;

public class GetFacilitiesQueryHandler : IRequestHandler<GetFacilitiesQuery, IEnumerable<Facility>>
{
    private readonly IEnergyDataProvider _dataProvider;

    public GetFacilitiesQueryHandler(IEnergyDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    public async Task<IEnumerable<Facility>> Handle(GetFacilitiesQuery request, CancellationToken cancellationToken)
    {
        return await _dataProvider.GetFacilitiesAsync();
    }
}
