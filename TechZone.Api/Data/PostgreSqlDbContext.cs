using Microsoft.EntityFrameworkCore;

namespace TechZone.Api.Data;

// Contexto de EF Core para PostgreSQL (base en la nube, Render).
// Hereda de AppDbContext: las tablas, relaciones y datos iniciales son los mismos,
// solo cambia el proveedor (Npgsql) y el dialecto SQL.
// Tener un contexto independiente mantiene separadas las migraciones de cada motor:
//   Migrations/            → SQL Server (AppDbContext)
//   MigrationsPostgreSql/  → PostgreSQL (PostgreSqlDbContext)
public class PostgreSqlDbContext : AppDbContext
{
    public PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options)
        : base(options)
    {
    }
}
