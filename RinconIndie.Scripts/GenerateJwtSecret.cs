using System.Security.Cryptography;

namespace RinconIndie.Scripts;

public static class GenerateJwtSecret
{
    public static void Run()
    {
        var secretBytes = RandomNumberGenerator.GetBytes(32);
        var secretHex = Convert.ToHexStringLower(secretBytes);

        Console.WriteLine("JWT_SECRET generado:\n");
        Console.WriteLine(secretHex);
    }
}