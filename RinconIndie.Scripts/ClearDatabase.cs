using Google.Cloud.Firestore;
using Microsoft.Extensions.DependencyInjection;

namespace RinconIndie.Scripts;

public static class ClearDatabase
{
    private static readonly string[] CollectionsToClear = ["users", "comments", "visits"];

    public static async Task RunAsync(IServiceProvider services)
    {
        var firestoreDb = services.GetRequiredService<FirestoreDb>();

        Console.WriteLine($"⚠️  Esto va a borrar TODOS los documentos de: {string.Join(", ", CollectionsToClear)}");
        Console.WriteLine($"⚠️  Proyecto de Firestore: {firestoreDb.ProjectId}");
        Console.Write("Escribe 'si' para confirmar: ");

        var confirmation = Console.ReadLine();

        if (!string.Equals(confirmation, "si", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("❌ Operación cancelada.");
            return;
        }

        try
        {
            foreach (var collectionName in CollectionsToClear)
            {
                var deletedCount = await ClearCollectionAsync(firestoreDb, collectionName);
                Console.WriteLine($"✅ {collectionName}: {deletedCount} documento(s) eliminado(s)");
            }

            Console.WriteLine("✅ Base de datos limpiada correctamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error al limpiar la base de datos: {ex.Message}");
        }
    }

    private static async Task<int> ClearCollectionAsync(FirestoreDb firestoreDb, string collectionName)
    {
        var collection = firestoreDb.Collection(collectionName);
        var documentRefs = await collection.ListDocumentsAsync().ToListAsync();

        var totalDeleted = 0;

        // Firestore permite máximo 500 operaciones por batch.
        foreach (var chunk in documentRefs.Chunk(500))
        {
            var batch = firestoreDb.StartBatch();

            foreach (var documentRef in chunk)
            {
                batch.Delete(documentRef);
            }

            await batch.CommitAsync();
            totalDeleted += chunk.Length;
        }

        return totalDeleted;
    }
}