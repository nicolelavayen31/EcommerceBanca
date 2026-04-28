using EcommerceBanca.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace EcommerceBanca.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "GERENTE")] // 🔐 SOLO GERENTE VE LOGS
public class LogsController : ControllerBase
{
    private readonly AppDbContext _context;

    public LogsController(AppDbContext context)
    {
        _context = context;
    }

    // 📊 VER TODOS LOS LOGS
    [HttpGet]
    public async Task<IActionResult> GetLogs()
    {
        var logs = await _context.Logs
            .OrderByDescending(x => x.Fecha)
            .ToListAsync();

        return Ok(logs);
    }

    // 🔍 FILTRAR POR USUARIO
    [HttpGet("usuario/{nombre}")]
    public async Task<IActionResult> GetLogsPorUsuario(string nombre)
    {
        var logs = await _context.Logs
            .Where(x => x.Usuario.Contains(nombre))
            .OrderByDescending(x => x.Fecha)
            .ToListAsync();

        return Ok(logs);
    }

    // 📅 FILTRAR POR FECHA
    [HttpGet("fecha")]
    public async Task<IActionResult> GetLogsPorFecha(DateTime desde, DateTime hasta)
    {
        var logs = await _context.Logs
            .Where(x => x.Fecha >= desde && x.Fecha <= hasta)
            .OrderByDescending(x => x.Fecha)
            .ToListAsync();

        return Ok(logs);
    }
}