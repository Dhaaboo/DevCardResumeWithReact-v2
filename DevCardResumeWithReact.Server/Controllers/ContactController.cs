using Microsoft.AspNetCore.Mvc;
using DevCardResumeWithReact.Server.Models;
using DevCardResumeWithReact.Server.Services;

namespace DevCardResumeWithReact.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContactController(IPortfolioDataService data, ILogger<ContactController> logger) : ControllerBase
{
    /// <summary>
    /// Saves a contact message to SQL Server. Invalid input returns 400 Bad Request with a ProblemDetails
    /// body listing each field error (data annotations, handled by [ApiController]).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ContactResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Submit([FromBody] ContactRequest request, CancellationToken cancellationToken)
    {
        var reference = await data.SaveContactMessageAsync(request, cancellationToken);
        logger.LogInformation("Contact message {Reference} saved", reference);

        return Accepted(new ContactResponse("Thanks, your message has been received.", reference));
    }
}
