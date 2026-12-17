using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProjectsController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>All projects. Optional <c>category</c> filter: webapp, mobileapp, frontend, backend.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectSummary>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProjectSummary>>> GetAll(
        [FromQuery] string? category, CancellationToken cancellationToken)
    {
        var projects = await data.GetProjectsAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(category))
        {
            projects = projects
                .Where(p => p.Categories.Contains(category, StringComparer.OrdinalIgnoreCase))
                .ToList();
        }

        return Ok(projects);
    }

    /// <summary>A single project with its full case study.</summary>
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(ProjectDetail), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDetail>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var project = await data.GetProjectDetailAsync(slug, cancellationToken);
        return project is null ? NotFound() : Ok(project);
    }
}
