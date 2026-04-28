using EcommerceBanca.Infrastructure.Persistence;
using EcommerceBanca.Application.DTOs;
using EcommerceBanca.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace EcommerceBanca.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    [HttpPost("login")]
public async Task<IActionResult> Login(LoginDto dto)
{
    var usuario = await _context.Usuarios
        .Include(x => x.Rol)
        .FirstOrDefaultAsync(x => x.Correo == dto.Correo);

    if (usuario == null)
        return Unauthorized(new { mensaje = "El usuario no existe, mana." });

    // --- 🔍 BLOQUE DE DEBUG FORZADO ---
    // Esto va a imprimir un hash que SÍ funciona con tu código actual
    string hashFresco = BCrypt.Net.BCrypt.HashPassword(dto.Clave);
    Console.WriteLine("\n============================================================");
    Console.WriteLine("🔑 NICOLE, COPIA ESTE HASH EXACTO:");
    Console.WriteLine(hashFresco);
    Console.WriteLine("============================================================\n");
    // -------------------------------------

    bool esValida = BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.ClaveHash);

    if (!esValida)
        return Unauthorized(new { mensaje = "Contraseña incorrecta. Copia el hash de arriba y ponlo en la DB." });

    var token = GenerateToken(usuario);

    return Ok(new { token, usuario = usuario.UsuarioNombre, rol = usuario.Rol.Nombre });
}

    private string GenerateToken(Usuario usuario)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, usuario.UsuarioNombre),
            new Claim(ClaimTypes.Role, usuario.Rol.Nombre),
            new Claim(ClaimTypes.Email, usuario.Correo)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}