using System.Net.Http.Json;
using RinconIndie.Web.Models;

namespace RinconIndie.Web.Services;

/// <summary>Resultado de leer o guardar el perfil, listo para mostrar en pantalla.</summary>
public record ProfileResult(bool Success, UserProfile? Profile = null, string? Message = null);

/// <summary>Leer y actualizar el perfil del usuario (GET/PUT /api/user/profile).</summary>
public class ProfileService(HttpClient http, SessionState session)
{
    public async Task<ProfileResult> GetAsync()
    {
        try
        {
            var response = await http.GetAsync("api/user/profile");
            if (!response.IsSuccessStatusCode)
            {
                return new ProfileResult(false, Message: await ApiErrors.ReadAsync(response, "Error al cargar perfil"));
            }

            var data = await response.Content.ReadFromJsonAsync<ProfileResponse>();
            return data?.Profile is null
                ? new ProfileResult(false, Message: "Respuesta inesperada del servidor.")
                : new ProfileResult(true, data.Profile);
        }
        catch (HttpRequestException)
        {
            return new ProfileResult(false, Message: "No se pudo conectar con el servidor.");
        }
    }

    public async Task<ProfileResult> UpdateAsync(UpdateProfileRequest request)
    {
        try
        {
            var response = await http.PutAsJsonAsync("api/user/profile", request);
            if (!response.IsSuccessStatusCode)
            {
                return new ProfileResult(false, Message: await ApiErrors.ReadAsync(response, "Error al actualizar perfil"));
            }

            var data = await response.Content.ReadFromJsonAsync<UpdateProfileResponse>();
            if (data?.User is null)
            {
                return new ProfileResult(false, Message: "Respuesta inesperada del servidor.");
            }

            // Actualiza también la sesión, para que la barra de navegación muestre el nombre nuevo.
            var user = data.User;
            await session.SetUserAsync(new UserSummary(user.Id, user.Username, user.Email));

            return new ProfileResult(true, user);
        }
        catch (HttpRequestException)
        {
            return new ProfileResult(false, Message: "No se pudo conectar con el servidor.");
        }
    }
}
