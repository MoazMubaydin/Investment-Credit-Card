using InvestmentCreditCard.Application.BackgroundJobs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentCreditCard.API.Controllers;

[ApiController]
[Route("api/jobs")]
[Produces("application/json")]
public sealed class JobsController : ControllerBase
{
    private readonly ISender _sender;

    public JobsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("run-delinquency-check")]
    [ProducesResponseType<DelinquencyRunResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RunDelinquencyCheck(CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new RunDelinquencyCheckCommand(), cancellationToken));
    }
}
