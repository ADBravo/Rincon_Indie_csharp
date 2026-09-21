using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RinconIndie.Web;
using RinconIndie.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Dirección de la API (está en wwwroot/appsettings.json)
var apiUrl = builder.Configuration["ApiBaseUrl"]!;

// Sesión y autenticación
builder.Services.AddScoped<BrowserStorage>();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<SessionState>();
builder.Services.AddScoped<AuthenticationStateProvider, SessionAuthenticationStateProvider>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<VisitService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<CommunityService>();
builder.Services.AddScoped<IaService>();
builder.Services.AddScoped<ContactService>();

// HttpClient que agrega el token a cada petición y cierra la sesión si la API responde 401
builder.Services.AddScoped(sp =>
{
    var handler = new ApiAuthorizationHandler(sp.GetRequiredService<SessionState>())
    {
        InnerHandler = new HttpClientHandler()
    };
    return new HttpClient(handler) { BaseAddress = new Uri(apiUrl) };
});

await builder.Build().RunAsync();
