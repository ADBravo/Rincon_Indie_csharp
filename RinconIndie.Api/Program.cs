using RinconIndie.Api.Endpoints;
using RinconIndie.Api.Extensions;
using RinconIndie.Application;
using RinconIndie.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddApiRateLimiting();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseRateLimiter();
}

var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
});

app.UseAuthentication();
app.UseAuthorization();

IEndpointModule[] endpointModules =
[
    new VisitEndpointModule(),
    new UserEndpointModule(),
    new CommentEndpointModule(),
    new EmailEndpointModule(),
    new IaEndpointModule(),
];

foreach (var module in endpointModules)
{
    module.MapEndpoints(app);
}

app.Run();

public partial class Program { }