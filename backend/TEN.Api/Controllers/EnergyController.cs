using MediatR;
using Microsoft.AspNetCore.Mvc;
using TEN.Application.Facilities.Queries.GetFacilities;
using TEN.Application.Facilities.Queries.GetMonthlyProduction;
using TEN.Domain.Models;

namespace TEN.Api.Controllers;

[ApiController]
[Route("api/energy")]
public class EnergyController : ControllerBase
{
    private readonly ISender _sender;

    public EnergyController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("facilities")]
    public async Task<ActionResult<IEnumerable<Facility>>> GetFacilitiesAsync()
    {
        var result = await _sender.Send(new GetFacilitiesQuery());
        return Ok(result);
    }

    [HttpGet("monthly-production")]
    public async Task<ActionResult<IEnumerable<MonthlyProduction>>> GetMonthlyProductionAsync()
    {
        var result = await _sender.Send(new GetMonthlyProductionQuery());
        return Ok(result);
    }
}
