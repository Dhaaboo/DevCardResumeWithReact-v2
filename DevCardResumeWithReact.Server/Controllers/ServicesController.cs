using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ServicesController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Service packages and the feature comparison matrix.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ServicesDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServicesDto>> Get(CancellationToken cancellationToken) =>
        Ok(await data.GetServicesAsync(cancellationToken));
}
