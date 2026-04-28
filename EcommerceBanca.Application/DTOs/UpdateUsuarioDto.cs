namespace EcommerceBanca.Application.DTOs;

public class UpdateUsuarioDto
{
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public bool EsActivo { get; set; }
}