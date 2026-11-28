namespace TechZone.Api.Models;

public class Direccion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public string Calle { get; set; } = string.Empty;
    public string NumeroExterior { get; set; } = string.Empty;
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string? Referencias { get; set; }
    public bool Predeterminada { get; set; }

    // Campo extra: si la dirección ya se usó en un pedido no se borra, solo se oculta,
    // para que el pedido conserve a dónde se envió.
    public bool Activa { get; set; } = true;
}
