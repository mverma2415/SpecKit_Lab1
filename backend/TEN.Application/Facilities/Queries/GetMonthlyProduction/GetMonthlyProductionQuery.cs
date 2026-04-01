using MediatR;
using TEN.Domain.Models;

namespace TEN.Application.Facilities.Queries.GetMonthlyProduction;

public record GetMonthlyProductionQuery : IRequest<IEnumerable<MonthlyProduction>>;
