using EcommerceBanca.Infrastructure.Persistence;
using EcommerceBanca.Domain.Entities;
using EcommerceBanca.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace EcommerceBanca.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Productos?page=1&pageSize=10
    [HttpGet]
    [AllowAnonymous] // Cualquiera puede ver productos
    public async Task<IActionResult> GetProductos([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _context.Productos.Include(p => p.Categoria).AsQueryable();

        var totalRecords = await query.CountAsync();
        var productos = await query
            .OrderBy(p => p.Nombre)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductoDto(
                p.IdProducto,
                p.Nombre,
                p.Descripcion,
                p.Precio,
                p.Stock,
                p.Categoria.Nombre,
                p.CodigoSku
            ))
            .ToListAsync();

        return Ok(new { totalRecords, page, pageSize, data = productos });
    }

    [HttpPost]
    [Authorize(Roles = "GERENTE")] // Solo el jefe crea productos
    public async Task<IActionResult> Create(CreateProductoDto dto)
    {
        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            IdCategoria = dto.IdCategoria,
            CodigoSku = dto.CodigoSku,
            EsActivo = true,
            FeCreacion = DateTime.UtcNow
        };

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProductos), new { id = producto.IdProducto }, producto);
    }
}