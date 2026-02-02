using ContinentalBank.Api.Models.Dto;
using ContinentalBank.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContinentalBank.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactions;

    public TransactionsController(ITransactionService transactions)
    {
        _transactions = transactions;
    }

    // GET /api/transactions?accountId=1
    [HttpGet]
    public async Task<IActionResult> GetByAccount([FromQuery] int accountId)
    {
        if (accountId <= 0) return BadRequest(new { message = "accountId is required" });
        var txs = await _transactions.GetByAccountAsync(accountId);
        return Ok(txs);
    }

    // POST /api/transactions
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionRequest request)
    {
        try
        {
            var created = await _transactions.CreateAsync(
                request.AccountId,
                request.Amount,
                request.Type,
                request.Description);

            return CreatedAtAction(nameof(GetByAccount), new { accountId = created.AccountId }, created);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
