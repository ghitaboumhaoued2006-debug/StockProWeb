using Microsoft.AspNetCore.Mvc;
using StockProWeb.Auth;
using System.ComponentModel.DataAnnotations;

namespace StockProWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly CustomAuthenticationStateProvider _authStateProvider;

    public AuthController(IAuthenticationService authService, CustomAuthenticationStateProvider authStateProvider)
    {
        _authService = authService;
        _authStateProvider = authStateProvider;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authService.AuthenticateAsync(request.Username, request.Password);

        if (!result.Success || result.User == null)
            return Unauthorized(new { message = result.Message });

        return Ok(new { success = true, message = result.Message, user = result.User });
    }

    public class LoginRequest
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
