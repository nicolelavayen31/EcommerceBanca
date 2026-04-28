namespace EcommerceBanca.Domain.Entities;

public class Categoria
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsActivo { get; set; } = true;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}