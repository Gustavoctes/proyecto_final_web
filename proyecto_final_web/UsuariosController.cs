using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.DTOs;

namespace TicketsAPI.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "Admin")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsuariosController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioAdminResponse>>> GetAll(
        [FromQuery] string? search, [FromQuery] string? rol, [FromQuery] bool? activo)
    {
        var q = _db.Usuarios.Include(u=>u.Tickets).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(u => u.Nombre.Contains(search) || u.Email.Contains(search) || u.DNI.Contains(search));
        if (!string.IsNullOrWhiteSpace(rol))
            q = q.Where(u => u.Rol == rol);
        if (activo.HasValue)
            q = q.Where(u => u.Activo == activo.Value);

        var lista = await q.OrderBy(u=>u.Nombre).ToListAsync();
        return Ok(lista.Select(u => new UsuarioAdminResponse
        {
            Id=u.Id, Nombre=u.Nombre, Email=u.Email, DNI=u.DNI,
            Rol=u.Rol, Activo=u.Activo, FechaRegistro=u.FechaRegistro,
            TotalTickets=u.Tickets?.Count(t=>t.Estado!="Cancelado") ?? 0,
        }));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioAdminResponse>> GetById(int id)
    {
        var u = await _db.Usuarios.Include(x=>x.Tickets).FirstOrDefaultAsync(x=>x.Id==id);
        if (u is null) return NotFound(new { message=$"Usuario id={id} no encontrado." });
        return Ok(new UsuarioAdminResponse { Id=u.Id, Nombre=u.Nombre, Email=u.Email, DNI=u.DNI,
            Rol=u.Rol, Activo=u.Activo, FechaRegistro=u.FechaRegistro,
            TotalTickets=u.Tickets?.Count(t=>t.Estado!="Cancelado") ?? 0 });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UsuarioAdminResponse>> Update(int id, [FromBody] UpdateUsuarioRequest req)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound(new { message=$"Usuario id={id} no encontrado." });

        var adminId = Services.JwtService.ObtenerUsuarioId(User);
        if (adminId == id && req.Rol != "Admin")
            return BadRequest(new { message="No podés cambiar tu propio rol de administrador." });

        u.Nombre=req.Nombre.Trim(); u.Email=req.Email.Trim().ToLower();
        u.DNI=req.DNI.Trim(); u.Rol=req.Rol; u.Activo=req.Activo;
        await _db.SaveChangesAsync();
        return Ok(new UsuarioAdminResponse { Id=u.Id, Nombre=u.Nombre, Email=u.Email, DNI=u.DNI,
            Rol=u.Rol, Activo=u.Activo, FechaRegistro=u.FechaRegistro });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var u = await _db.Usuarios.FindAsync(id);
        if (u is null) return NotFound(new { message=$"Usuario id={id} no encontrado." });

        var adminId = Services.JwtService.ObtenerUsuarioId(User);
        if (adminId == id) return BadRequest(new { message="No podés desactivar tu propia cuenta." });

        u.Activo = false;
        await _db.SaveChangesAsync();
        return Ok(new { message=$"Usuario {u.Email} desactivado.", id });
    }
}
