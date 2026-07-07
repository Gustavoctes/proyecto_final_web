using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.DTOs;
using TicketsAPI.Models;
using TicketsAPI.Services;

namespace TicketsAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService   _jwt;
    public AuthController(AppDbContext db, JwtService jwt) { _db=db; _jwt=jwt; }

    [HttpPost("registro")]
    public async Task<ActionResult<AuthResponse>> Registro([FromBody] RegistroRequest req)
    {
        if (await _db.Usuarios.AnyAsync(u => u.Email == req.Email.ToLower()))
            return Conflict(new { message = "Ya existe una cuenta con ese email." });

        var u = new Usuario { Nombre=req.Nombre.Trim(), Email=req.Email.Trim().ToLower(),
            PasswordHash=BCrypt.Net.BCrypt.HashPassword(req.Password),
            DNI=req.DNI.Trim(), Rol="Usuario", FechaRegistro=DateTime.UtcNow, Activo=true };
        _db.Usuarios.Add(u); await _db.SaveChangesAsync();
        var (tok, exp) = _jwt.GenerarToken(u);
        return Created(string.Empty,
            new AuthResponse { Token=tok, Nombre=u.Nombre, Email=u.Email, Rol=u.Rol, Expira=exp });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req)
    {
        var u = await _db.Usuarios.FirstOrDefaultAsync(x => x.Email==req.Email.ToLower() && x.Activo);
        if (u is null || !BCrypt.Net.BCrypt.Verify(req.Password, u.PasswordHash))
            return Unauthorized(new { message = "Email o contraseña incorrectos." });
        var (tok, exp) = _jwt.GenerarToken(u);
        return Ok(new AuthResponse { Token=tok, Nombre=u.Nombre, Email=u.Email, Rol=u.Rol, Expira=exp });
    }

    [HttpGet("perfil")]
    [Authorize]
    public async Task<ActionResult<PerfilResponse>> Perfil()
    {
        var id = JwtService.ObtenerUsuarioId(User);
        var u  = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound();
        return Ok(new PerfilResponse { Id=u.Id, Nombre=u.Nombre, Email=u.Email,
            DNI=u.DNI, Rol=u.Rol, FechaRegistro=u.FechaRegistro, Activo=u.Activo });
    }
}
