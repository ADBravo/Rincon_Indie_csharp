using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Reqnroll.Microsoft.Extensions.DependencyInjection;
using RinconIndie.Api.IntegrationTests.TestInfrastructure;

namespace RinconIndie.BddTests;

/// <summary>
/// Configuración del contenedor de dependencias de Reqnroll.
/// Registra la CustomWebApplicationFactory como dependencia de escenario:
/// cada escenario recibe una instancia fresca (app en memoria con fakes
/// recién creados), lo que garantiza aislamiento total entre escenarios.
/// Las clases de binding se registran automáticamente por Reqnroll.
/// </summary>
public static class TestContainerConfiguration
{
    [ScenarioDependencies]
    public static IServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<CustomWebApplicationFactory>();
        return services;
    }
}
