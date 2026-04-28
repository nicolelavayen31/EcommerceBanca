using EcommerceBanca.Infrastructure.Persistence;
using EcommerceBanca.Domain.Entities;
using EcommerceBanca.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace EcommerceBanca.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] //  TODO protegido
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    //  GET (sin ciclos usando DTO manual)
    [HttpGet]
    [Authorize(Roles = "GERENTE,CLIENTE")]
    public async Task<IActionResult> GetUsuarios()
    {
        var usuarios = await _context.Usuarios
            .Include(x => x.Rol)
            .Select(u => new
            {
                u.IdUsuario,
                u.UsuarioNombre,
                u.Correo,
                Rol = u.Rol.Nombre,
                u.EsActivo
            })
            .ToListAsync();

        return Ok(usuarios);
    }

    //  POST
    [HttpPost]
    [Authorize(Roles = "GERENTE")]
    public async Task<IActionResult> CreateUsuario(CreateUsuarioDto dto)
    {
        var usuario = new Usuario
        {
            UsuarioNombre = dto.UsuarioNombre,
            Correo = dto.Correo,
            ClaveHash = HashPassword(dto.Clave),
            IdRol = dto.IdRol,
            EsActivo = true
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return Ok(usuario);
    }

    //  PUT
    [HttpPut("{id}")]
    [Authorize(Roles = "GERENTE")]
    public async Task<IActionResult> UpdateUsuario(int id, UpdateUsuarioDto dto)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return NotFound("Usuario no existe");

        usuario.UsuarioNombre = dto.UsuarioNombre;
        usuario.Correo = dto.Correo;
        usuario.IdRol = dto.IdRol;
        usuario.EsActivo = dto.EsActivo;

        await _context.SaveChangesAsync();

        return Ok(usuario);
    }

    //  DELETE
    [HttpDelete("{id}")]
    [Authorize(Roles = "GERENTE")]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return NotFound("Usuario no existe");

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        return Ok("Usuario eliminado");
    }

    // 🔒 HASH
    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}