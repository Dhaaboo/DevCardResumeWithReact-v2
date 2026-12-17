using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProfileController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Owner profile, social links, and skill groups.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProfileDto>> Get(CancellationToken cancellationToken) =>
        Ok(await data.GetProfileAsync(cancellationToken));
}
