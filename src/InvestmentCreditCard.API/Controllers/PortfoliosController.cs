using InvestmentCreditCard.API.Contracts;
using InvestmentCreditCard.Application.Portfolios.Commands.RedeemPortfolio;
using InvestmentCreditCard.Application.Portfolios.DTOs;
using InvestmentCreditCard.Application.Portfolios.Queries.GetPortfolioById;
using InvestmentCreditCard.Application.Portfolios.Queries.GetPortfolios;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentCreditCard.API.Controllers;

[ApiController]
[Route("api/portfolios")]
[Produces("application/json")]
public sealed class PortfoliosController : ControllerBase
{
    private readonly ISender _sender;

    public PortfoliosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PortfolioSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? customerId, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetPortfoliosQuery(customerId), cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<PortfolioDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetPortfolioByIdQuery(id), cancellationToken));
    }

    [HttpPost("{id:guid}/redeem")]
    [ProducesResponseType<RedeemPortfolioResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Redeem(Guid id, [FromBody] RedeemPortfolioRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new RedeemPortfolioCommand(id, request.Amount), cancellationToken));
    }
}
