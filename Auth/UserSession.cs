namespace StockProWeb.Auth;

public record UserSession(string Username, string Role, string Email, int UserId = 0);
