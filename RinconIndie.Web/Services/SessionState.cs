using RinconIndie.Web.Models;

namespace RinconIndie.Web.Services;

/// <summary>
/// Guarda la sesión actual (token + usuario) en memoria y en el localStorage del navegador,
/// y avisa cuando cambia. Es el equivalente al estado de AuthContext.jsx.
/// </summary>
public class SessionState(BrowserStorage storage)
{
    private const string TokenKey = "token";
    private const string UserKey = "user";

    private Task? initTask;

    public string? Token { get; private set; }
    public UserSummary? User { get; private set; }
    public bool IsAuthenticated => User is not null && !string.IsNullOrEmpty(Token);

    /// <summary>Se dispara cada vez que se inicia o se cierra la sesión.</summary>
    public event Action? Changed;

    /// <summary>Lee la sesión guardada en el navegador. Es seguro llamarlo varias veces: solo lee una vez.</summary>
    public Task InitializeAsync() => initTask ??= LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            Token = await storage.GetStringAsync(TokenKey);
            User = await storage.GetAsync<UserSummary>(UserKey);
        }
        catch (Exception)
        {
            // Datos guardados dañados: se descartan y el usuario tendrá que iniciar sesión otra vez.
            Token = null;
            User = null;
        }

        if (!IsAuthenticated)
        {
            Token = null;
            User = null;
        }
    }

    public async Task SetAsync(string token, UserSummary user)
    {
        Token = token;
        User = user;
        await storage.SetStringAsync(TokenKey, token);
        await storage.SetAsync(UserKey, user);
        Changed?.Invoke();
    }

    /// <summary>Actualiza solo los datos del usuario (por ejemplo, tras editar el perfil).</summary>
    public async Task SetUserAsync(UserSummary user)
    {
        User = user;
        await storage.SetAsync(UserKey, user);
        Changed?.Invoke();
    }

    public async Task ClearAsync()
    {
        Token = null;
        User = null;
        await storage.RemoveAsync(TokenKey);
        await storage.RemoveAsync(UserKey);
        Changed?.Invoke();
    }
}
