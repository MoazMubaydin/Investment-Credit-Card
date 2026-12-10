using InvestmentCreditCard.API.Contracts;
using InvestmentCreditCard.Application.CreditCards.Commands.CloseCreditCard;
using InvestmentCreditCard.Application.CreditCards.Commands.IssueCreditCard;
using InvestmentCreditCard.Application.CreditCards.Commands.UseCreditCard;
using InvestmentCreditCard.Application.CreditCards.DTOs;
using InvestmentCreditCard.Application.CreditCards.Queries.GetCardUsageHistory;
using InvestmentCreditCard.Application.CreditCards.Queries.GetCreditCardById;
using InvestmentCreditCard.Application.CreditCards.Queries.GetCreditCards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentCreditCard.API.Controllers;

[ApiController]
[Route("api/credit-cards")]
[Produces("application/json")]
public sealed class CreditCardsController : ControllerBase
{
    private readonly ISender _sender;

    public CreditCardsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CreditCardSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? customerId, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetCreditCardsQuery(customerId), cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CreditCardDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetCreditCardByIdQuery(id), cancellationToken));
    }

    [HttpGet("{id:guid}/usage-history")]
    [ProducesResponseType<IReadOnlyList<CardTransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUsageHistory(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetCardUsageHistoryQuery(id), cancellationToken));
    }

    [HttpPost("issue")]
    [ProducesResponseType<IssueCreditCardResult>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Issue([FromBody] IssueCreditCardRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new IssueCreditCardCommand(request.PortfolioId, request.LienAmount),
            cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.CreditCardId }, result);
    }

    [HttpPost("{id:guid}/use")]
    [ProducesResponseType<UseCreditCardResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Use(Guid id, [FromBody] UseCreditCardRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new UseCreditCardCommand(id, request.Amount), cancellationToken));
    }

    [HttpPost("{id:guid}/close")]
    [ProducesResponseType<CloseCreditCardResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new CloseCreditCardCommand(id), cancellationToken));
    }
}
