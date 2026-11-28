using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TechZone.Api.Auth;
using TechZone.Api.Data;
using TechZone.Api.Repositories;
using TechZone.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Los enums viajan como texto en el JSON: "Pendiente", "Tarjeta", "Administrador"...
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ---------- Swagger y OpenAPI ----------
// OpenAPI genera el contrato (/openapi/v1.json); Swagger UI es la interfaz para probarlo.
// El Document Transformer registra el esquema Bearer para que aparezca el botón "Authorize".
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

// ---------- Persistencia: SQL Server (local) o PostgreSQL (nube) ----------
// Un contexto por motor, cada uno con su cadena de conexión y sus migraciones.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection")));

builder.Services.AddDbContext<PostgreSqlDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSqlConnection")));

// "BaseDeDatos" en appsettings.json elige qué repositorios se inyectan:
//   SqlServer  → Sql*Repository        (AppDbContext, desarrollo local)
//   PostgreSql → PostgreSql*Repository (PostgreSqlDbContext, Render)
// Los servicios dependen de las interfaces I*Repository, así que no cambian.
var usarPostgreSql = string.Equals(builder.Configuration["BaseDeDatos"], "PostgreSql", StringComparison.OrdinalIgnoreCase);

if (usarPostgreSql)
{
    builder.Services.AddScoped<IUsuarioRepository, PostgreSqlUsuarioRepository>();
    builder.Services.AddScoped<ICategoriaRepository, PostgreSqlCategoriaRepository>();
    builder.Services.AddScoped<IProductoRepository, PostgreSqlProductoRepository>();
    builder.Services.AddScoped<IDireccionRepository, PostgreSqlDireccionRepository>();
    builder.Services.AddScoped<ICarritoRepository, PostgreSqlCarritoRepository>();
    builder.Services.AddScoped<IPedidoRepository, PostgreSqlPedidoRepository>();
}
else
{
    builder.Services.AddScoped<IUsuarioRepository, SqlUsuarioRepository>();
    builder.Services.AddScoped<ICategoriaRepository, SqlCategoriaRepository>();
    builder.Services.AddScoped<IProductoRepository, SqlProductoRepository>();
    builder.Services.AddScoped<IDireccionRepository, SqlDireccionRepository>();
    builder.Services.AddScoped<ICarritoRepository, SqlCarritoRepository>();
    builder.Services.AddScoped<IPedidoRepository, SqlPedidoRepository>();
}

// Servicios (lógica de negocio)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

// ---------- Autenticación JWT ----------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.Section));
builder.Services.Configure<AdminUserSettings>(builder.Configuration.GetSection(AdminUserSettings.Section));

var jwt = builder.Configuration.GetSection(JwtSettings.Section).Get<JwtSettings>() ?? new JwtSettings();
if (string.IsNullOrWhiteSpace(jwt.Key) || Encoding.UTF8.GetByteCount(jwt.Key) < 32)
{
    throw new InvalidOperationException(
        "Falta la clave JWT (mínimo 32 caracteres). Configúrala fuera del repositorio con:\n" +
        "  dotnet user-secrets set \"Jwt:Key\" \"<clave>\"\n" +
        "o con la variable de entorno Jwt__Key.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

// ---------- CORS ----------
// Orígenes permitidos en "Cors:AllowedOrigins" (appsettings.json) o con las variables
// Cors__AllowedOrigins__0, Cors__AllowedOrigins__1... En Render se agrega la URL de Vercel.
var origenes = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(origenes)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// ---------- Base de datos: aplica migraciones y crea los usuarios iniciales ----------
using (var scope = app.Services.CreateScope())
{
    AppDbContext context = usarPostgreSql
        ? scope.ServiceProvider.GetRequiredService<PostgreSqlDbContext>()
        : scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var admin = builder.Configuration.GetSection(AdminUserSettings.Section).Get<AdminUserSettings>() ?? new AdminUserSettings();
    await context.Database.MigrateAsync();
    await DbSeeder.SembrarUsuariosAsync(context, admin);
}

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "TechZone API v1");
});

// Orden del middleware: CORS → autenticación → autorización → controladores.
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
