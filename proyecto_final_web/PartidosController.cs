using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.DTOs;
using TicketsAPI.Models;

namespace TicketsAPI.Controllers;

[ApiController]
[Route("api/partidos")]
public class PartidosController : ControllerBase
{
    private readonly AppDbContext _db;
    public PartidosController(AppDbContext db) => _db = db;

    /// <summary>
    /// Lista partidos con filtros opcionales y paginación.
    /// Filtros: phase (ej: Grupo, Octavos), pais (ej: USA), equipo (ej: Argentina).
    /// Paginación: page (desde 1), pageSize (default 10, máximo 200).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? phase    = null,
        [FromQuery] string? pais     = null,
        [FromQuery] string? equipo   = null,
        [FromQuery] int     page     = 1,
        [FromQuery] int     pageSize = 10)
    {
        // Validar paginación
        if (page < 1)     page     = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 200) pageSize = 200;

        var query = _db.Partidos
            .Include(p => p.Estadio)
            .Include(p => p.Tickets)
            .AsQueryable();

        // Filtro por fase (Grupo, Octavos, Cuartos, Semifinal, Final)
        if (!string.IsNullOrWhiteSpace(phase))
            query = query.Where(p => p.Phase.ToLower().Contains(phase.ToLower()));

        // Filtro por país sede del estadio (USA, MEX, CAN)
        if (!string.IsNullOrWhiteSpace(pais))
            query = query.Where(p => p.Estadio!.Pais.ToLower().Contains(pais.ToLower()));

        // Filtro por equipo (busca en TeamA y TeamB)
        if (!string.IsNullOrWhiteSpace(equipo))
            query = query.Where(p =>
                p.TeamA.ToLower().Contains(equipo.ToLower()) ||
                p.TeamB.ToLower().Contains(equipo.ToLower()));

        var total = await query.CountAsync();

        var lista = await query
            .OrderBy(p => p.MatchDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)total / pageSize),
            resultados = lista.Select(Map)
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PartidoResponse>> GetById(int id)
    {
        var p = await _db.Partidos.Include(x=>x.Estadio).Include(x=>x.Tickets)
                         .FirstOrDefaultAsync(x=>x.Id==id);
        return p is null ? NotFound(new { message=$"Partido id={id} no encontrado." }) : Ok(Map(p));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PartidoResponse>> Create([FromBody] CreatePartidoRequest req)
    {
        if (!await _db.Estadios.AnyAsync(e=>e.Id==req.EstadioId))
            return BadRequest(new { message=$"Estadio id={req.EstadioId} no existe." });

        var p = new Partido { Phase=req.Phase.Trim(), Group=req.Group?.Trim(),
            TeamA=req.TeamA.Trim(), FlagA=req.FlagA.Trim(),
            TeamB=req.TeamB.Trim(), FlagB=req.FlagB.Trim(),
            MatchDate=req.MatchDate, EstadioId=req.EstadioId };
        _db.Partidos.Add(p); await _db.SaveChangesAsync();

        var full = await _db.Partidos.Include(x=>x.Estadio).Include(x=>x.Tickets)
                            .FirstAsync(x=>x.Id==p.Id);
        return CreatedAtAction(nameof(GetById), new {id=p.Id}, Map(full));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PartidoResponse>> Update(int id, [FromBody] UpdatePartidoRequest req)
    {
        var p = await _db.Partidos.FindAsync(id);
        if (p is null) return NotFound(new { message=$"Partido id={id} no encontrado." });
        if (!await _db.Estadios.AnyAsync(e=>e.Id==req.EstadioId))
            return BadRequest(new { message=$"Estadio id={req.EstadioId} no existe." });

        p.Phase=req.Phase.Trim(); p.Group=req.Group?.Trim();
        p.TeamA=req.TeamA.Trim(); p.FlagA=req.FlagA.Trim();
        p.TeamB=req.TeamB.Trim(); p.FlagB=req.FlagB.Trim();
        p.MatchDate=req.MatchDate; p.EstadioId=req.EstadioId;
        p.ScoreA=req.ScoreA; p.ScoreB=req.ScoreB;
        await _db.SaveChangesAsync();

        var full = await _db.Partidos.Include(x=>x.Estadio).Include(x=>x.Tickets)
                            .FirstAsync(x=>x.Id==id);
        return Ok(Map(full));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Partidos.Include(x=>x.Tickets).FirstOrDefaultAsync(x=>x.Id==id);
        if (p is null) return NotFound(new { message=$"Partido id={id} no encontrado." });
        if (p.Tickets.Any(t=>t.Estado!="Cancelado"))
            return BadRequest(new { message="No se puede eliminar un partido con tickets activos." });
        _db.Partidos.Remove(p); await _db.SaveChangesAsync();
        return Ok(new { message="Partido eliminado.", id });
    }

    internal static PartidoResponse Map(Partido p)
    {
        var e = p.Estadio;
        return new PartidoResponse
        {
            Id=p.Id, Phase=p.Phase, Group=p.Group,
            TeamA=p.TeamA, FlagA=p.FlagA, ScoreA=p.ScoreA,
            TeamB=p.TeamB, FlagB=p.FlagB, ScoreB=p.ScoreB,
            Date=p.MatchDate.ToString("yyyy-MM-dd"), Time=p.MatchDate.ToString("HH:mm"),
            EstadioId=p.EstadioId,
            Stadium=e?.Nombre ?? "", City=e?.Ciudad ?? "", Country=e?.Pais ?? "",
            Capacity=e?.Capacidad ?? 0, TotalTickets=p.Tickets?.Count(t=>t.Estado!="Cancelado") ?? 0,
            TicketsAvailable = p.Tickets==null ? "available"
                : p.Tickets.Count(t=>t.Estado!="Cancelado") >= (e?.Capacidad??0) ? "soldout"
                : p.Tickets.Count(t=>t.Estado!="Cancelado") >= (e?.Capacidad??0)*0.9 ? "limited"
                : "available",
        };
    }
}