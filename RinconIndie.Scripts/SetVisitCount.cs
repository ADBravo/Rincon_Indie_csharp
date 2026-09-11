using Microsoft.Extensions.DependencyInjection;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Visits;

namespace RinconIndie.Scripts;

public static class SetVisitCount
{
    public static async Task RunAsync(IServiceProvider services, int desiredCount)
    {
        var visitRepository = services.GetRequiredService<IVisitRepository>();

        try
        {
            var visit = Visit.Restore(desiredCount);
            await visitRepository.SaveAsync(visit, CancellationToken.None);

            Console.WriteLine($"✅ Contador actualizado a: {desiredCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error al establecer el contador: {ex.Message}");
        }
    }
}