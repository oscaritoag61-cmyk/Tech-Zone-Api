using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace TechZone.Api.Auth;

// Document Transformer de OpenAPI: registra el esquema HTTP Bearer para que Swagger UI
// muestre el botón "Authorize" y envíe el JWT en el encabezado Authorization.
// Solo DOCUMENTA el esquema; quien valida el token es AddJwtBearer en Program.cs.
internal sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider proveedorEsquemas)
    : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var esquemas = await proveedorEsquemas.GetAllSchemesAsync();
        if (!esquemas.Any(e => e.Name == "Bearer"))
            return;

        document.Info = new OpenApiInfo
        {
            Title = "TechZone API",
            Version = "v1",
            Description = "API REST del e-commerce TechZone. Inicia sesión en POST /api/auth/login, " +
                          "copia el token y pégalo en el botón Authorize (sin la palabra Bearer)."
        };

        // Sin lista de servidores, Swagger usa la misma URL de la página (https en Render).
        document.Servers = [];

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Token JWT obtenido en POST /api/auth/login."
        };

        // Requisito global: Swagger envía el token en todas las peticiones
        // (los endpoints públicos lo ignoran gracias a [AllowAnonymous]).
        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
    }
}
