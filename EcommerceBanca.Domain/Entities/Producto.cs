namespace EcommerceBanca.Domain.Entities;

public class Producto
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int IdCategoria { get; set; }
    public string CodigoSku { get; set; } = string.Empty;
    public bool EsActivo { get; set; } = true;
    public DateTime FeCreacion { get; set; } = DateTime.UtcNow;

    public Categoria Categoria { get; set; } = null!;
}