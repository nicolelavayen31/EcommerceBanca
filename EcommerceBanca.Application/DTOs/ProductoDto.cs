namespace EcommerceBanca.Application.DTOs;

public record ProductoDto(
    int IdProducto,
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock,
    string CategoriaNombre,
    string CodigoSku
);