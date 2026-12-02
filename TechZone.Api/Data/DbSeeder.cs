using TechZone.Api.Auth;
using TechZone.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TechZone.Api.Data;

// Crea el administrador al arrancar (solo si no hay usuarios) y, si se configura su contraseña, un cliente de prueba.
// No se hace con HasData porque las contraseñas se deben cifrar con BCrypt y vienen de la configuración.
public static class DbSeeder
{
    public static async Task SembrarUsuariosAsync(AppDbContext context, AdminUserSettings admin)
    {
        if (await context.Usuarios.AnyAsync()) return;

        if (string.IsNullOrWhiteSpace(admin.Password))
        {
            throw new InvalidOperationException(
                "Falta la contraseña del administrador inicial. Configúrala fuera del repositorio con:\n" +
                "  dotnet user-secrets set \"AdminUser:Password\" \"<contraseña>\"\n" +
                "o con la variable de entorno AdminUser__Password.");
        }

        context.Usuarios.Add(new Usuario
        {
            Nombre = "Administrador",
            Apellidos = "TechZone",
            Email = admin.Email.Trim().ToLower(),
            Telefono = "4770000000",
            Rol = Rol.Administrador,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(admin.Password)
        });

        // El cliente de prueba es opcional: solo se crea si su contraseña está configurada.
        if (!string.IsNullOrWhiteSpace(admin.ClientePassword))
        {
            context.Usuarios.Add(new Usuario
            {
                Nombre = "Cliente",
                Apellidos = "Demo",
                Email = "cliente@techzone.com",
                Telefono = "4771111111",
                Rol = Rol.Cliente,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(admin.ClientePassword),
                Carrito = new Carrito()
            });
        }

        await context.SaveChangesAsync();
    }
}
