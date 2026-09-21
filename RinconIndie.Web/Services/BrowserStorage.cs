using System.Text.Json;
using Microsoft.JSInterop;

namespace RinconIndie.Web.Services;

/// <summary>
/// Acceso al localStorage del navegador desde C#. Blazor llama directamente a las funciones que
/// el navegador ya trae (localStorage.getItem, etc.): no hace falta escribir JavaScript ni instalar paquetes.
/// </summary>
public class BrowserStorage(IJSRuntime js)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public ValueTask<string?> GetStringAsync(string key) =>
        js.InvokeAsync<string?>("localStorage.getItem", key);

    public ValueTask SetStringAsync(string key, string value) =>
        js.InvokeVoidAsync("localStorage.setItem", key, value);

    public ValueTask RemoveAsync(string key) =>
        js.InvokeVoidAsync("localStorage.removeItem", key);

    /// <summary>Lee un valor guardado como JSON. Devuelve null si no existe.</summary>
    public async ValueTask<T?> GetAsync<T>(string key)
    {
        var json = await GetStringAsync(key);
        return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    /// <summary>Guarda un objeto como JSON.</summary>
    public ValueTask SetAsync<T>(string key, T value) =>
        SetStringAsync(key, JsonSerializer.Serialize(value, JsonOptions));
}
