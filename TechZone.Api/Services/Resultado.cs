namespace TechZone.Api.Services;

// Resultado de una operación de negocio. Si falla, trae el código HTTP y el mensaje
// que el controlador devuelve como { "mensaje": "..." }.
public class Resultado<T>
{
    public bool Exito { get; private set; }
    public T? Datos { get; private set; }
    public int CodigoError { get; private set; }
    public string Mensaje { get; private set; } = string.Empty;

    public static Resultado<T> Ok(T datos) => new() { Exito = true, Datos = datos };
    public static Resultado<T> NoEncontrado(string mensaje) => Fallo(StatusCodes.Status404NotFound, mensaje);
    public static Resultado<T> Invalido(string mensaje) => Fallo(StatusCodes.Status400BadRequest, mensaje);
    public static Resultado<T> Conflicto(string mensaje) => Fallo(StatusCodes.Status409Conflict, mensaje);
    public static Resultado<T> NoAutorizado(string mensaje) => Fallo(StatusCodes.Status401Unauthorized, mensaje);
    public static Resultado<T> Prohibido(string mensaje) => Fallo(StatusCodes.Status403Forbidden, mensaje);

    private static Resultado<T> Fallo(int codigo, string mensaje) =>
        new() { Exito = false, CodigoError = codigo, Mensaje = mensaje };
}

// Reglas de negocio compartidas (las mismas que refleja el frontend).
public static class ReglasNegocio
{
    public const decimal CostoEnvio = 99m;
    public const decimal EnvioGratisDesde = 999m;
    public const int StockBajo = 5;

    // Envío: $99 si el subtotal es menor a $999; gratis a partir de $999.
    public static decimal CalcularEnvio(decimal subtotal)
    {
        if (subtotal <= 0) return 0;          // carrito vacío
        if (subtotal >= EnvioGratisDesde) return 0;
        return CostoEnvio;
    }
}
