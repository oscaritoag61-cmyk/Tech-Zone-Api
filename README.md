# TechZone API

API REST de la tienda TechZone hecha con .NET 10 y Entity Framework Core.
En local usamos SQL Server y en Render usamos PostgreSQL, como vimos en clase.

Arquitectura: Controller → Service → IRepository → Repository → DbContext → Base de datos

## Carpetas
```
TechZone.Api/
├── Auth/                  Configuración del JWT y del botón Authorize de Swagger
├── Controllers/           Endpoints (Auth, Categorias, Productos, Direcciones, Carrito, Pedidos, Admin)
├── DTOs/                  Datos que entran y salen en JSON
├── Data/                  AppDbContext (SQL Server), PostgreSqlDbContext (PostgreSQL) y DbSeeder
├── Migrations/            Migraciones de SQL Server
├── MigrationsPostgreSql/  Migraciones de PostgreSQL
├── Models/                Las 8 entidades
├── Repositories/          Interfaces + repositorios de SQL Server y de PostgreSQL
├── Services/              Reglas de negocio
├── Validation/            Validación de la URL de la imagen
└── Program.cs
```

## Paquetes
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.*
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.*
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.*
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 10.0.*
dotnet add package Microsoft.AspNetCore.OpenApi --version 10.0.*
dotnet add package Swashbuckle.AspNetCore.SwaggerUI
dotnet add package BCrypt.Net-Next
```

## SQL Server y PostgreSQL
Cada repositorio tiene dos versiones, por ejemplo `SqlProductoRepository` y `PostgreSqlProductoRepository`.
En `appsettings.json` la clave `"BaseDeDatos"` dice cuál se usa (`SqlServer` o `PostgreSql`) y `Program.cs` registra esos repositorios.
Los servicios y controladores no cambian porque usan las interfaces.

Migraciones:
```bash
dotnet ef migrations add InicialSqlServer --context AppDbContext --output-dir Migrations
dotnet ef migrations add InicialPostgreSql --context PostgreSqlDbContext --output-dir MigrationsPostgreSql
```
Al arrancar, la API aplica las migraciones sola.

## Correr en local
1. Tener SQL Server Express (`.\SQLEXPRESS`). La base `TechZoneDb` se crea sola.
2. Guardar la clave del JWT y la contraseña del admin en user-secrets:
   ```bash
   cd TechZone.Api
   dotnet user-secrets set "Jwt:Key" "una-clave-larga-de-al-menos-32-caracteres"
   dotnet user-secrets set "AdminUser:Password" "<contraseña del admin>"
   dotnet user-secrets set "AdminUser:ClientePassword" "<contraseña del cliente de prueba>"   # opcional
   ```
3. `dotnet run` y abrir `http://localhost:5106/swagger`.

Usuarios: `admin@techzone.com` y, si se configuró su contraseña, `cliente@techzone.com`. Las contraseñas no se guardan en el repositorio.
Se crean solo si la base no tiene usuarios; sin `AdminUser:Password` la API no arranca en una base vacía.
Se crean 4 categorías iniciales; los productos los da de alta el administrador.

En Swagger: hacer login en `POST /api/auth/login`, copiar el token y pegarlo en **Authorize**.

## Endpoints
🔒 = necesita token · 🛒 = solo Cliente · 👑 = solo Administrador

| Módulo | Endpoints |
|---|---|
| Auth | `POST /api/auth/registro` · `POST /api/auth/login` · `GET /api/auth/perfil` 🔒 · `PUT /api/auth/perfil` 🔒 |
| Categorías | `GET /api/categorias` · `POST` 👑 · `PUT /{id}` 👑 · `DELETE /{id}` 👑 |
| Productos | `GET /api/productos?categoriaId=&buscar=` · `GET /{id}` · `POST` 👑 · `PUT /{id}` 👑 · `DELETE /{id}` 👑 |
| Direcciones | `GET` · `POST` · `PUT /{id}` · `DELETE /{id}` 🛒 |
| Carrito | `GET /api/carrito` · `POST /items` · `PUT /items/{id}` · `DELETE /items/{id}` 🛒 |
| Pedidos | `POST /api/pedidos` · `GET` · `GET /{id}` · `PUT /{id}/cancelar` 🛒 |
| Admin | `GET /api/admin/pedidos?estado=` · `PUT /api/admin/pedidos/{id}/estado` · `GET /api/admin/resumen` 👑 |

## Reglas de negocio
- El pedido guarda el precio del producto al momento de comprar.
- Envío de $99 si el subtotal es menor a $999; gratis desde $999.
- No se puede agregar más que el stock; un producto inactivo, de una categoría inactiva o sin stock no se puede comprar.
- Al confirmar el pedido se descuenta el stock y se vacía el carrito.
- Estados: Pendiente → Pagado → Enviado → Entregado, o Cancelado. Al cancelar se devuelve el stock.
- El cliente solo puede cancelar si el pedido está Pendiente; el administrador, si está Pendiente o Pagado (antes del envío).
- Productos y categorías no se borran, se desactivan.

## Postman
En `postman/` están la colección (`TechZone.postman_collection.json`) y el entorno (`TechZone.postman_environment.json`).
1. Importar los dos archivos en Postman y elegir el entorno **TechZone**.
2. Revisar `baseUrl` y escribir `adminPassword` (no se guarda en el repositorio).
3. Ejecutar la colección completa, en orden. Crea datos de prueba y al final desactiva los productos y la categoría que creó.

## Publicar en Render
1. Subir el repositorio a GitHub.
2. En Render: **New → Blueprint** y elegir el repo. `render.yaml` crea la base PostgreSQL y la API (con el `Dockerfile`).
3. En la base `techzone-db` → **Connections**, tomar los datos de la Internal Database URL y armar la cadena:
   `Host=HOST;Port=5432;Database=DATABASE;Username=USUARIO;Password=PASSWORD;SSL Mode=Require;`
4. Llenar las variables que pide Render:
   - `ConnectionStrings__PostgreSqlConnection`: la cadena del paso 3
   - `Cors__AllowedOrigins__0`: la URL del frontend en Vercel
   - `AdminUser__Password`: contraseña del admin
5. Probar `https://<api>.onrender.com/swagger`.

Las contraseñas y la clave JWT no se suben a GitHub, van en user-secrets o en las variables de Render.
