namespace EcommerceBanca.Application.DTOs;

public record CreateProductoDto(
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock,
    int IdCategoria,
    string CodigoSku
);