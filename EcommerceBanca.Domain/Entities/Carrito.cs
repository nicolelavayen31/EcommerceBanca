using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceBanca.Domain.Entities;

public class Carrito
{
    public int IdCarrito { get; set; }
    public int IdCliente { get; set; }
    public DateTime FeCreacion { get; set; } = DateTime.UtcNow;
    public bool EsActivo { get; set; } = true;

    // Relaciones
    public virtual ICollection<CarritoDetalle> Detalles { get; set; } = new List<CarritoDetalle>();
}

public class CarritoDetalle
{
    public int IdCarritoDetalle { get; set; }
    public int IdCarrito { get; set; }
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    // Navigation
    [ForeignKey("IdCarrito")]
    public virtual Carrito Carrito { get; set; } = null!;
}