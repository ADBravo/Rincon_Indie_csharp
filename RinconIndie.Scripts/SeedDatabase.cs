using Microsoft.Extensions.DependencyInjection;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Comments;
using RinconIndie.Domain.Users;

namespace RinconIndie.Scripts;

public static class SeedDatabase
{
    private sealed record SeedUser(
        string Username, string Email, string Password,
        string FirstName, string LastName, DateTime BirthDate, string FavoriteGenre);

    public static async Task RunAsync(IServiceProvider services)
    {
        var userRepository = services.GetRequiredService<IUserRepository>();
        var commentRepository = services.GetRequiredService<ICommentRepository>();
        var passwordHasher = services.GetRequiredService<IPasswordHasher>();

        var usersData = new List<SeedUser>
        {
            new("marcos92", "marcos.santana92@gmail.com", "clave123", "Marcos", "Santana", new DateTime(1992, 3, 15), "Roguelike"),
            new("diegorivera", "diegorivera.juegos@outlook.com", "clave456", "Diego", "Rivera", new DateTime(1989, 7, 22), "Indie"),
            new("lauramendoza", "laura_mendoza87@hotmail.com", "clave789", "Laura", "Mendoza", new DateTime(1987, 11, 5), "Plataformas"),
        };

        var createdUsers = new List<User>();

        try
        {
            foreach (var seedUser in usersData)
            {
                var hashedPassword = passwordHasher.Hash(seedUser.Password);

                var user = User.Register(
                    seedUser.Username,
                    seedUser.Email,
                    seedUser.FirstName,
                    seedUser.LastName,
                    DateTime.SpecifyKind(seedUser.BirthDate, DateTimeKind.Utc),
                    seedUser.FavoriteGenre,
                    hashedPassword);

                var savedUser = await userRepository.AddAsync(user, CancellationToken.None);
                createdUsers.Add(savedUser);
            }

            Console.WriteLine($"✅ Usuarios creados: {string.Join(", ", createdUsers.Select(u => u.Email))}");

            var commentsData = new (string Text, string? ImageUrl, User User)[]
            {
                ("Inscryption me voló la cabeza. Pensé que era solo un juego de cartas, pero terminó siendo una experiencia oscura, extraña y llena de giros que no veía venir.", "/uploads/img1.jpg", createdUsers[0]),
                ("The Binding of Isaac es de esos juegos que empiezas \"para una partida rápida\" y terminas jugando horas. Cada run es distinta, llena de objetos rarísimos.", "/uploads/img2.jpg", createdUsers[1]),
                ("Celeste me enseñó que escalar una montaña es tan difícil como enfrentar tus propios miedos… y que vale la pena intentarlo una y otra vez.", null, createdUsers[2]),
            };

            foreach (var (text, imageUrl, user) in commentsData)
            {
                var comment = Comment.Create(text, imageUrl, user.Id);
                await commentRepository.AddAsync(comment, CancellationToken.None);
            }

            Console.WriteLine("✅ Comentarios creados correctamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error al generar usuarios y comentarios: {ex.Message}");
        }
    }
}