using System.Net.Http.Json;
using NBomber.Contracts;
using NBomber.Contracts.Stats;
using NBomber.CSharp;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;
using RinconIndie.PerformanceTests;

// ============================================================
// Pruebas de rendimiento (NBomber) — Rincón Indie API
// ============================================================
// Modo por defecto: host EN MEMORIA (CustomWebApplicationFactory en
// entorno "Testing"), que desactiva el rate limiting y usa los fakes
// de los repositorios. Ideal para evidencia reproducible:
//   dotnet run --project RinconIndie.PerformanceTests -c Release
//
// Modo URL real (API desplegada o en local):
//   dotnet run --project RinconIndie.PerformanceTests -c Release -- --url https://localhost:7142
// (en este modo el rate limiting de producción estará activo y
//  condicionará los resultados; documentado como limitación)
//
// SLA objetivo del documento de entrega:
//   - Carga sostenida de 50 RPS por escenario durante 30 s
//   - Latencia P95 y P99 < 200 ms
//   - Tasa de errores HTTP 5xx < 0.5%

var argsList = new List<string>(args);
var urlIndex = argsList.IndexOf("--url");

NodeStats stats;
if (urlIndex >= 0 && urlIndex + 1 < argsList.Count)
{
    // Modo URL real: la API ya debe estar corriendo en esa dirección.
    var baseUrl = new Uri(argsList[urlIndex + 1]);
    using var httpClient = new HttpClient { BaseAddress = baseUrl };
    Console.WriteLine($"Modo URL real: {baseUrl}");
    stats = PerformanceRunner.Run(httpClient);
}
else
{
    // Modo host en memoria: sin rate limiting, con fakes (Testing).
    using var factory = new CustomWebApplicationFactory();
    using var httpClient = factory.CreateClient();
    Console.WriteLine("Modo host en memoria (Testing: sin rate limiting, fakes de repositorios)");
    stats = PerformanceRunner.Run(httpClient);
}

Console.WriteLine();
Console.WriteLine("========== VEREDICTO SLA (P95/P99 < 200 ms, fallos < 0.5%) ==========");
PerformanceScenarios.PrintSlaVerdict(stats, "health_read_50rps");
PerformanceScenarios.PrintSlaVerdict(stats, "visit_count_read_50rps");
PerformanceScenarios.PrintSlaVerdict(stats, "register_login_flow_5rps");
Console.WriteLine($"Reportes generados en: {Path.Combine(Directory.GetCurrentDirectory(), "reports")}");

namespace RinconIndie.PerformanceTests
{
    /// <summary>Registro y ejecución de los escenarios de carga.</summary>
    internal static class PerformanceRunner
    {
        public static NodeStats Run(HttpClient httpClient)
        {
            var healthScenario = PerformanceScenarios.CreateHealthCheckScenario(httpClient);
            var visitScenario = PerformanceScenarios.CreateVisitCountScenario(httpClient);
            var loginScenario = PerformanceScenarios.CreateLoginFlowScenario(httpClient);

            return NBomberRunner
                .RegisterScenarios(healthScenario, visitScenario, loginScenario)
                .WithMinimumLogLevel(Serilog.Events.LogEventLevel.Warning)
                .WithReportFormats(NBomber.Contracts.Stats.ReportFormat.Html)
                .WithReportFolder("reports")
                .Run();
        }
    }
}
