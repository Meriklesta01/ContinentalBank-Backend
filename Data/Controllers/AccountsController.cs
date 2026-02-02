using ContinentalBank.Api.Models.Dto;
using ContinentalBank.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContinentalBank.Api.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accounts;

    public AccountsController(IAccountService accounts)
    {
        _accounts = accounts;
    }

    // GET /api/accounts?userId=1
    [HttpGet]
    public async Task<IActionResult> GetByUser([FromQuery] int userId)
    {
        if (userId <= 0) return BadRequest(new { message = "userId is required" });
        var accounts = await _accounts.GetByUserAsync(userId);
        return Ok(accounts);
    }

    // GET /api/accounts/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var account = await _accounts.GetByIdAsync(id);
        return account is null ? NotFound() : Ok(account);
    }

    // POST /api/accounts
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountRequest request)
    {
        if (request.UserId <= 0) return BadRequest(new { message = "UserId must be > 0" });

        var created = await _accounts.CreateAsync(
            request.UserId,
            request.Name,
            request.Currency,
            request.InitialBalance);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/accounts/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAccountRequest request)
    {
        var updated = await _accounts.UpdateAsync(id, request.Name, request.Currency);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE /api/accounts/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _accounts.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
