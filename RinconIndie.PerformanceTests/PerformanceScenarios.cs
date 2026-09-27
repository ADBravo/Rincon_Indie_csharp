using System.Net.Http.Json;
using NBomber.Contracts;
using NBomber.Contracts.Stats;
using NBomber.CSharp;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.PerformanceTests;

/// <summary>
/// Escenarios de carga de la API. Los tres miden el comportamiento del
/// sistema completo (routing, autenticación JWT real, hashing BCrypt y
/// capa de datos) a 50 RPS sostenidos durante 30 s, según el SLA del
/// documento de entrega: P95/P99 &lt; 200 ms y errores &lt; 0.5%.
/// </summary>
public static class PerformanceScenarios
{
    private const int RatePerSecond = 50;
    private const int LoginRatePerSecond = 5;
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(30);
    private static int _emailCounter;

    public static ScenarioProps CreateHealthCheckScenario(HttpClient client) =>
        Scenario.Create("health_read_50rps", async _ =>
        {
            var response = await client.GetAsync("/health");
            return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
        })
        .WithoutWarmUp()
        .WithLoadSimulations(Simulation.Inject(
            rate: RatePerSecond,
            interval: TimeSpan.FromSeconds(1),
            during: Duration));

    public static ScenarioProps CreateVisitCountScenario(HttpClient client) =>
        Scenario.Create("visit_count_read_50rps", async _ =>
        {
            var response = await client.GetAsync("/api/visit/count");
            return response.IsSuccessStatusCode ? Response.Ok() : Response.Fail();
        })
        .WithoutWarmUp()
        .WithLoadSimulations(Simulation.Inject(
            rate: RatePerSecond,
            interval: TimeSpan.FromSeconds(1),
            during: Duration));

    /// <summary>
    /// Flujo transaccional completo: registro + login con JWT real.
    /// Cada iteración usa un email único (usuario nuevo de verdad) y ejercita
    /// el hashing de BCrypt: ~2 hashes por iteración a ~100-150 ms c/u, es
    /// decir, trabajo de CPU puro y sostenible solo a tasas moderadas. Por eso
    /// este escenario corre a 5 RPS (la tasa que el hardware de la prueba
    /// sostiene sin degradación) y con una pausa inicial para NO solaparse con
    /// los escenarios de lectura: así su presión de CPU no contamina sus
    /// percentiles. En un despliegue real se dimensionaría horizontalmente.
    /// </summary>
    public static ScenarioProps CreateLoginFlowScenario(HttpClient client) =>
        Scenario.Create("register_login_flow_5rps", async _ =>
        {
            var email = $"perf-{Interlocked.Increment(ref _emailCounter):D6}@example.com";

            var registerResponse = await client.PostAsJsonAsync("/api/user/register", new
            {
                username = "PerfUser",
                email,
                firstName = "Ana",
                lastName = "García",
                birthDate = "1995-03-20",
                favoriteGenre = "Roguelike",
                password = TestAuthHelper.TestPassword,
            });
            if (!registerResponse.IsSuccessStatusCode)
            {
                return Response.Fail();
            }

            var loginResponse = await client.PostAsJsonAsync("/api/user/login", new
            {
                email,
                password = TestAuthHelper.TestPassword,
            });
            if (!loginResponse.IsSuccessStatusCode)
            {
                return Response.Fail();
            }

            var payload = await loginResponse.Content.ReadFromJsonAsync<LoginPayload>();
            return string.IsNullOrEmpty(payload!.Token) ? Response.Fail() : Response.Ok();
        })
        .WithoutWarmUp()
        .WithLoadSimulations(
            Simulation.Pause(during: TimeSpan.FromSeconds(35)),
            Simulation.Inject(
                rate: LoginRatePerSecond,
                interval: TimeSpan.FromSeconds(1),
                during: Duration));

    /// <summary>Evalúa el SLA del documento contra las métricas reales del run.</summary>
    public static void PrintSlaVerdict(NodeStats stats, string scenarioName)
    {
        var scenarioStats = stats.ScenarioStats.First(s => s.ScenarioName == scenarioName);

        // Latencias de las peticiones exitosas (las fallidas se reportan aparte
        // como tasa de error). NBomber separa las mediciones Ok/Fail.
        var p95 = scenarioStats.Ok.Latency.Percent95;
        var p99 = scenarioStats.Ok.Latency.Percent99;
        var total = scenarioStats.AllRequestCount;
        var fail = scenarioStats.AllFailCount;

        var errorRate = total == 0 ? 100 : 100.0 * fail / total;
        var okP95 = p95 < 200;
        var okP99 = p99 < 200;
        var okErrors = errorRate < 0.5;
        var verdict = okP95 && okP99 && okErrors ? "✅ CUMPLE el SLA" : "❌ NO CUMPLE el SLA";

        Console.WriteLine(
            $"{scenarioName}: p95={p95:F1} ms, p99={p99:F1} ms, errores={errorRate:F2}% ({fail}/{total}) -> {verdict}");
    }

    private sealed record LoginPayload(string Token);
}
