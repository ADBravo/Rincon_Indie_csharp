using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace RinconIndie.Web.Services;

/// <summary>
/// Le dice a Blazor quién es el usuario actual, a partir de la sesión guardada.
/// Con esto funcionan [Authorize], AuthorizeView y AuthorizeRouteView.
/// </summary>
public class SessionAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private readonly SessionState session;

    public SessionAuthenticationStateProvider(SessionState session)
    {
        this.session = session;
        session.Changed += OnSessionChanged;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        await session.InitializeAsync();
        return new AuthenticationState(BuildPrincipal());
    }

    private ClaimsPrincipal BuildPrincipal()
    {
        if (!session.IsAuthenticated)
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        var user = session.User!;
        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            ],
            authenticationType: "jwt");

        return new ClaimsPrincipal(identity);
    }

    private void OnSessionChanged() =>
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal())));

    public void Dispose() => session.Changed -= OnSessionChanged;
}
