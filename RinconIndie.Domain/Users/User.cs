namespace RinconIndie.Domain.Users;

public sealed class User
{
    public string Id { get; private set; } = null!;
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public DateTime BirthDate { get; private set; }
    public string FavoriteGenre { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;

    private User()
    {
    }

    public static User Register(
        string username,
        string email,
        string firstName,
        string lastName,
        DateTime birthDate,
        string favoriteGenre,
        string passwordHash) => new()
        {
            Username = username,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            BirthDate = birthDate,
            FavoriteGenre = favoriteGenre,
            PasswordHash = passwordHash,
        };

    /// <summary>
    /// Método de fábrica exclusivo para Infrastructure: reconstruye un User
    /// ya existente desde los datos guardados en Firestore.
    /// </summary>
    public static User Restore(
        string id,
        string username,
        string email,
        string firstName,
        string lastName,
        DateTime birthDate,
        string favoriteGenre,
        string passwordHash) => new()
        {
            Id = id,
            Username = username,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            BirthDate = birthDate,
            FavoriteGenre = favoriteGenre,
            PasswordHash = passwordHash,
        };

    /// <summary>
    /// Infrastructure lo usa para asignar el Id que Firestore genera
    /// al crear el documento.
    /// </summary>
    public void AssignId(string id) => Id = id;

    public void UpdateProfile(
        string? username,
        string? firstName,
        string? lastName,
        DateTime? birthDate,
        string? favoriteGenre)
    {
        if (!string.IsNullOrWhiteSpace(username)) Username = username;
        if (!string.IsNullOrWhiteSpace(firstName)) FirstName = firstName;
        if (!string.IsNullOrWhiteSpace(lastName)) LastName = lastName;
        if (birthDate.HasValue) BirthDate = birthDate.Value;
        if (!string.IsNullOrWhiteSpace(favoriteGenre)) FavoriteGenre = favoriteGenre;
    }
}