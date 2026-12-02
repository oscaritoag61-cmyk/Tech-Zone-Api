namespace TechZone.Api.Auth;

// Configuración del token. Issuer, Audience y ExpirationMinutes viven en appsettings.json;
// Key (la clave de firma) NO va en el repositorio: se lee de user-secrets o de la
// variable de entorno Jwt__Key.
public class JwtSettings
{
    public const string Section = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 480;
}

// Administrador inicial que se crea al arrancar si no existe ningún usuario.
// La contraseña se lee de user-secrets o de la variable de entorno AdminUser__Password.
public class AdminUserSettings
{
    public const string Section = "AdminUser";

    public string Email { get; set; } = "admin@techzone.com";
    public string Password { get; set; } = string.Empty;

    // Opcional: contraseña del cliente de prueba (AdminUser__ClientePassword). Vacía = no se crea.
    public string ClientePassword { get; set; } = string.Empty;
}
