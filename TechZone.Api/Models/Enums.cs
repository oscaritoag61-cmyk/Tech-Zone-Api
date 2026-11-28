namespace TechZone.Api.Models;

// Rol del usuario. Se guarda como texto en la base de datos.
public enum Rol
{
    Cliente,
    Administrador
}

// Estados del pedido: Pendiente → Pagado → Enviado → Entregado, o Cancelado.
public enum EstadoPedido
{
    Pendiente,
    Pagado,
    Enviado,
    Entregado,
    Cancelado
}

// Métodos de pago (simulados).
public enum MetodoPago
{
    Tarjeta,
    Transferencia,
    ContraEntrega
}
