using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockProWeb.Data;
using StockProWeb.Models;
using BCrypt.Net;

namespace StockProWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public UsersController(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var users = await context.Users
            .OrderByDescending(u => u.Id)
            .ToListAsync();

        // Remove password before returning
        foreach (var user in users)
        {
            user.Password = "";
        }

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var user = await context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.Password = "";
        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<User>> CreateUser([FromBody] CreateUserRequest request)
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (existingUser != null)
            return BadRequest("Username already exists");

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            Role = request.Role ?? "User",
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        user.Password = "";
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var user = await context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        user.Email = request.Email;
        user.Role = request.Role;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var user = await context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        context.Users.Remove(user);
        await context.SaveChangesAsync();
        return NoContent();
    }

    public class CreateUserRequest
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string? Role { get; set; }
    }

    public class UpdateUserRequest
    {
        public string Email { get; set; } = "";
        public string Role { get; set; } = "User";
    }
}
