using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TestimonialsController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Client testimonials for the carousel.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Testimonial>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Testimonial>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await data.GetTestimonialsAsync(cancellationToken));
}
