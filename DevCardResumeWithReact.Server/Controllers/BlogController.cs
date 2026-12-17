using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BlogController(IPortfolioDataService data) : ControllerBase
{
    /// <summary>Blog post listing (without bodies).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BlogSummary>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BlogSummary>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await data.GetBlogPostsAsync(cancellationToken));

    /// <summary>A single blog post, including its body and optional code sample.</summary>
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(BlogPost), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BlogPost>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var post = await data.GetBlogPostAsync(slug, cancellationToken);
        return post is null ? NotFound() : Ok(post);
    }
}
