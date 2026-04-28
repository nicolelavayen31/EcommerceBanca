using System;
using System.ComponentModel.DataAnnotations;

namespace EcommerceBanca.Domain.Entities;

public class LogAccion
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Tabla { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Accion { get; set; } = string.Empty; // Added, Modified, Deleted
    
    [Required]
    [MaxLength(100)]
    public string RegistroId { get; set; } = string.Empty;
    
    public string? DatosAnteriores { get; set; }
    
    public string? DatosNuevos { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Usuario { get; set; } = string.Empty;
    
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}