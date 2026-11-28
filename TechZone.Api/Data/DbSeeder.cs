using TechZone.Api.Auth;
using TechZone.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TechZone.Api.Data;

// Crea el administrador y un cliente de prueba al arrancar (solo si no hay usuarios).
// No se hace con HasData porque la contraseña se debe cifrar con BCrypt y viene de la configuración.
public static class DbSeeder
{
    public static async Task SembrarUsuariosAsync(AppDbContext context, AdminUserSettings admin)
    {
        if (await context.Usuarios.AnyAsync()) return;

        var passwordAdmin = string.IsNullOrWhiteSpace(admin.Password) ? "Admin123!" : admin.Password;

        context.Usuarios.AddRange(
            new Usuario
            {
                Nombre = "Administrador",
                Apellidos = "TechZone",
                Email = admin.Email.Trim().ToLower(),
                Telefono = "4770000000",
                Rol = Rol.Administrador,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordAdmin)
            },
            new Usuario
            {
                Nombre = "Cliente",
                Apellidos = "Demo",
                Email = "cliente@techzone.com",
                Telefono = "4771111111",
                Rol = Rol.Cliente,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Cliente123!"),
                Carrito = new Carrito()
            });

        await context.SaveChangesAsync();
    }
}
