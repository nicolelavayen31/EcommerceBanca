namespace EcommerceBanca.Application.DTOs;

public class CreateUsuarioDto
{
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public int IdRol { get; set; }
}