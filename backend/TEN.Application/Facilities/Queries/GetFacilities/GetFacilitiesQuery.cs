using MediatR;
using TEN.Domain.Models;

namespace TEN.Application.Facilities.Queries.GetFacilities;

public record GetFacilitiesQuery : IRequest<IEnumerable<Facility>>;
