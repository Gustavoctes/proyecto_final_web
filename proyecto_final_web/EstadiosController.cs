using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.DTOs;
using TicketsAPI.Models;

namespace TicketsAPI.Controllers;

[ApiController]
[Route("api/estadios")]
public class EstadiosController : ControllerBase
{
    private readonly AppDbContext _db;
    public EstadiosController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstadioResponse>>> GetAll()
    {
        var lista = await _db.Estadios
            .Include(e => e.Partidos)
            .OrderBy(e => e.Nombre)
            .ToListAsync();
        return Ok(lista.Select(Map));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EstadioResponse>> GetById(int id)
    {
        var e = await _db.Estadios.Include(x => x.Partidos).FirstOrDefaultAsync(x => x.Id == id);
        return e is null ? NotFound(new { message = $"Estadio id={id} no encontrado." }) : Ok(Map(e));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EstadioResponse>> Create([FromBody] CreateEstadioRequest req)
    {
        var estadio = new Estadio { Nombre=req.Nombre.Trim(), Ciudad=req.Ciudad.Trim(),
            Pais=req.Pais.ToUpper(), Capacidad=req.Capacidad, ImagenUrl=req.ImagenUrl };
        _db.Estadios.Add(estadio); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id=estadio.Id }, Map(estadio));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EstadioResponse>> Update(int id, [FromBody] UpdateEstadioRequest req)
    {
        var e = await _db.Estadios.FindAsync(id);
        if (e is null) return NotFound(new { message = $"Estadio id={id} no encontrado." });
        e.Nombre=req.Nombre.Trim(); e.Ciudad=req.Ciudad.Trim();
        e.Pais=req.Pais.ToUpper(); e.Capacidad=req.Capacidad; e.ImagenUrl=req.ImagenUrl;
        await _db.SaveChangesAsync();
        return Ok(Map(e));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await _db.Estadios.Include(x => x.Partidos).FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return NotFound(new { message = $"Estadio id={id} no encontrado." });
        if (e.Partidos.Any())
            return BadRequest(new { message = "No se puede eliminar un estadio con partidos asignados." });
        _db.Estadios.Remove(e); await _db.SaveChangesAsync();
        return Ok(new { message = "Estadio eliminado.", id });
    }

    private static EstadioResponse Map(Estadio e) => new()
    {
        Id=e.Id, Nombre=e.Nombre, Ciudad=e.Ciudad, Pais=e.Pais,
        Capacidad=e.Capacidad, ImagenUrl=e.ImagenUrl, TotalPartidos=e.Partidos?.Count ?? 0,
    };
}
