namespace RinconIndie.Web.Models;

// ---------- Peticiones (lo que el front ENVÍA a la API) ----------

/// <summary>POST /api/user/register</summary>
public record RegisterRequest(
    string Username,
    string Email,
    string FirstName,
    string LastName,
    DateTime BirthDate,
    string FavoriteGenre,
    string Password);

/// <summary>POST /api/user/login</summary>
public record LoginRequest(string Email, string Password);

/// <summary>PUT /api/user/profile (los campos que no se envían quedan en null y no se modifican)</summary>
public record UpdateProfileRequest(
    string? Username,
    string? FirstName,
    string? LastName,
    DateTime? BirthDate,
    string? FavoriteGenre);

// ---------- Respuestas (lo que la API DEVUELVE) ----------

/// <summary>Datos básicos del usuario: es lo que devuelven el login y el registro.</summary>
public record UserSummary(string Id, string Username, string Email);

/// <summary>Perfil completo del usuario.</summary>
public record UserProfile(
    string Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    DateTime? BirthDate,
    string? FavoriteGenre);

/// <summary>Respuesta de POST /api/user/login</summary>
public record LoginResponse(string Token, UserSummary User);

/// <summary>Respuesta de POST /api/user/register (no trae token)</summary>
public record RegisterResponse(UserSummary User);

/// <summary>Respuesta de GET /api/user/profile</summary>
public record ProfileResponse(UserProfile Profile);

/// <summary>Respuesta de PUT /api/user/profile</summary>
public record UpdateProfileResponse(UserProfile User);

/// <summary>Error estándar de la API (RFC 9457 Problem Details). El mensaje viene en "title".</summary>
public record ApiProblem(string? Title, int? Status);

// ---------- Resultado interno del front ----------

/// <summary>Resultado de una operación de autenticación, listo para mostrar en pantalla.</summary>
public record AuthResult(bool Success, string? Message = null);
