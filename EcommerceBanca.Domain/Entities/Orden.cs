using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceBanca.Domain.Entities;

public class Orden
{
    public int IdOrden { get; set; }
    public string CodigoOrden { get; set; } = string.Empty;
    public int IdCliente { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public DateTime FeOrden { get; set; } = DateTime.UtcNow;

    // Relaciones
    public virtual ICollection<OrdenDetalle> Detalles { get; set; } = new List<OrdenDetalle>();
}

public class OrdenDetalle
{
    public int IdOrdenDetalle { get; set; }
    public int IdOrden { get; set; }
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }

    // Navigation
    [ForeignKey("IdOrden")]
    public virtual Orden Orden { get; set; } = null!;
}