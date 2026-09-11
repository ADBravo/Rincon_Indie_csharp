using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RinconIndie.Infrastructure;
using RinconIndie.Scripts;

if (args.Length == 0)
{
    PrintUsage();
    return;
}

var command = args[0].ToLowerInvariant();

if (command == "generate-jwt")
{
    GenerateJwtSecret.Run();
    return;
}

var scriptsProjectPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = scriptsProjectPath,
});

builder.Services.AddInfrastructure(builder.Configuration);

using var host = builder.Build();

switch (command)
{
    case "seed":
        await SeedDatabase.RunAsync(host.Services);
        break;

    case "set-visit-count":
        var desiredCount = args.Length > 1 && int.TryParse(args[1], out var parsed) ? parsed : 50;
        await SetVisitCount.RunAsync(host.Services, desiredCount);
        break;

    case "clear-database":
        await ClearDatabase.RunAsync(host.Services);
        break;

    default:
        PrintUsage();
        break;
}

static void PrintUsage()
{
    Console.WriteLine("""
        Uso: dotnet run --project RinconIndie.Scripts -- <comando> [argumentos (si aplica)]

        Comandos disponibles:
          generate-jwt              Genera un JWT_SECRET aleatorio
          seed                      Crea usuarios y comentarios para alimentar Firestore
          set-visit-count <numero>  Fija el contador de visitas (por defecto 50)
          clear-database            Borra TODOS los documentos (users, comments, visits) — pide confirmación
        """);
}