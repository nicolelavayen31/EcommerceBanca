namespace EcommerceBanca.Domain.Entities;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string ClaveHash { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public bool EsActivo { get; set; } = true;
    public DateTime FeCreacion { get; set; } = DateTime.UtcNow;

    public Rol Rol { get; set; } = null!;
}