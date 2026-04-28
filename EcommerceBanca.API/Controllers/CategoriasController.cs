using EcommerceBanca.Infrastructure.Persistence;
using EcommerceBanca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace EcommerceBanca.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriasController(AppDbContext context)
    {
        _context = context;
    }

    // CUALQUIERA puede ver las categorías (para los filtros de la tienda)
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCategorias()
    {
        return Ok(await _context.Categorias.Where(c => c.EsActivo).ToListAsync());
    }

    // SOLO EL GERENTE puede crear categorías
    [HttpPost]
    [Authorize(Roles = "GERENTE")]
    public async Task<IActionResult> CreateCategoria(Categoria categoria)
    {
        categoria.EsActivo = true;
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        
        return Ok(categoria);
    }
}