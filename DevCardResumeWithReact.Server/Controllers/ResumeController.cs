using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ResumeController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Resume: experience timeline, projects, skills, education, awards, languages, interests.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ResumeDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumeDto>> Get(CancellationToken cancellationToken) =>
        Ok(await data.GetResumeAsync(cancellationToken));
}
