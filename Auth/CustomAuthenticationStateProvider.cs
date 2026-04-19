using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace StockProWeb.Auth;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());
    private UserSession? _userSession;

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (_userSession == null)
            return Task.FromResult(new AuthenticationState(_anonymous));

        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, _userSession.UserId.ToString()),
            new Claim(ClaimTypes.Name, _userSession.Username),
            new Claim(ClaimTypes.Role, _userSession.Role),
            new Claim(ClaimTypes.Email, _userSession.Email),
        }, "CustomAuth"));

        return Task.FromResult(new AuthenticationState(claimsPrincipal));
    }

    public void UpdateAuthenticationState(UserSession? userSession)
    {
        _userSession = userSession;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
