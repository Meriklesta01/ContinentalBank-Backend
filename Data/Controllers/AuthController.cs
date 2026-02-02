using ContinentalBank.Api.Models.Dto;
using ContinentalBank.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContinentalBank.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _users;

    public AuthController(IUserService users)
    {
        _users = users;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var user = await _users.RegisterAsync(request.Username, request.Password);
            return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Username });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _users.LoginAsync(request.Username, request.Password);
        if (user is null)
            return Unauthorized(new { message = "Invalid username or password" });

        // Demo token - not real authentication. Good enough for coursework.
        var token = $"demo-token-user-{user.Id}";
        return Ok(new { token, user.Id, user.Username });
    }
}
