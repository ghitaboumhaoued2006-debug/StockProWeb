using BCrypt.Net;
using StockProWeb.Data;
using StockProWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace StockProWeb.Auth;

public interface IAuthenticationService
{
    Task<AuthResult> AuthenticateAsync(string username, string password);
    Task<(bool Success, string Message)> RegisterAsync(string username, string email, string password);
    Task<User?> GetUserByIdAsync(int id);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public AuthenticationService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<AuthResult> AuthenticateAsync(string username, string password)
    {
        try
        {
            using var context = await _dbFactory.CreateDbContextAsync();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username || u.Email == username);

            if (user == null)
                return new AuthResult { Success = false, Message = "Utilisateur non trouvé" };

            // Vérifier le mot de passe
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
                return new AuthResult { Success = false, Message = "Mot de passe incorrect" };

            return new AuthResult
            {
                Success = true,
                Message = "Connexion réussie",
                User = new UserSession(user.Username, user.Role, user.Email, user.Id)
            };
        }
        catch (Exception ex)
        {
            return new AuthResult { Success = false, Message = $"Erreur: {ex.Message}" };
        }
    }

    public async Task<(bool Success, string Message)> RegisterAsync(string username, string email, string password)
    {
        try
        {
            using var context = await _dbFactory.CreateDbContextAsync();

            // Vérifier si l'utilisateur existe déjà
            if (await context.Users.AnyAsync(u => u.Username == username))
                return (false, "Cet utilisateur existe déjà");

            if (await context.Users.AnyAsync(u => u.Email == email))
                return (false, "Cet email est déjà utilisé");

            // Valider la longueur du mot de passe
            if (password.Length < 6)
                return (false, "Le mot de passe doit contenir au moins 6 caractères");

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Username = username,
                Email = email,
                Password = hashedPassword,
                Role = "User"
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync();

            return (true, "Inscription réussie");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur: {ex.Message}");
        }
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        return await context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }
}

public class AuthResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public UserSession? User { get; set; }
}
