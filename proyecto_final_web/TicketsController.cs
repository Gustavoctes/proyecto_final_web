using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.DTOs;
using TicketsAPI.Models;
using TicketsAPI.Services;

namespace TicketsAPI.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TicketsController(AppDbContext db) => _db = db;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetAll(
        [FromQuery] int? partidoId, [FromQuery] int? usuarioId,
        [FromQuery] string? estado, [FromQuery] string? sector)
    {
        var q = _db.Tickets.Include(t=>t.Partido).ThenInclude(p=>p!.Estadio)
                           .Include(t=>t.Usuario).AsQueryable();
        if (partidoId.HasValue) q = q.Where(t=>t.PartidoId==partidoId);
        if (usuarioId.HasValue) q = q.Where(t=>t.UsuarioId==usuarioId);
        if (!string.IsNullOrWhiteSpace(estado)) q = q.Where(t=>t.Estado==estado);
        if (!string.IsNullOrWhiteSpace(sector)) q = q.Where(t=>t.Sector==sector.ToUpper());
        var lista = await q.OrderByDescending(t=>t.FechaCompra).ToListAsync();
        return Ok(lista.Select(t => Map(t, t.Partido!, t.Usuario!)));
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<TicketResponse>> Comprar([FromBody] ComprarTicketRequest req)
    {
        var userId  = JwtService.ObtenerUsuarioId(User);
        var usuario = await _db.Usuarios.FindAsync(userId);
        if (usuario is null) return Unauthorized();

        var partido = await _db.Partidos.Include(p=>p.Estadio).FirstOrDefaultAsync(p=>p.Id==req.PartidoId);
        if (partido is null) return NotFound(new { message=$"Partido id={req.PartidoId} no encontrado." });

        var ocupado = await _db.Tickets.AnyAsync(t =>
            t.PartidoId==req.PartidoId && t.Sector==req.Sector.ToUpper() &&
            t.Fila==req.Fila.ToUpper() && t.Asiento==req.Asiento && t.Estado!="Cancelado");
        if (ocupado) return Conflict(new { message="Ese asiento ya está reservado." });

        decimal precio = req.Sector.ToUpper() switch
        { "VIP"=>"VIP", "PLATEA"=>"PLATEA", _=>"POPULAR" } switch
        { "VIP"=>800m, "PLATEA"=>400m, _=>150m };

        var ticket = new Ticket { PartidoId=req.PartidoId, UsuarioId=usuario.Id,
            Sector=req.Sector.ToUpper(), Fila=req.Fila.ToUpper(), Asiento=req.Asiento,
            Precio=precio, Estado="Confirmado", FechaCompra=DateTime.UtcNow,
            CodigoQR=Codigo(usuario.Id, req) };
        _db.Tickets.Add(ticket); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new {id=ticket.Id}, Map(ticket, partido, usuario));
    }

    [HttpGet("mis-tickets")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> MisTickets()
    {
        var uid = JwtService.ObtenerUsuarioId(User);
        var lista = await _db.Tickets.Include(t=>t.Partido).ThenInclude(p=>p!.Estadio)
            .Include(t=>t.Usuario).Where(t=>t.UsuarioId==uid)
            .OrderByDescending(t=>t.FechaCompra).ToListAsync();
        return Ok(lista.Select(t=>Map(t,t.Partido!,t.Usuario!)));
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<TicketResponse>> GetById(int id)
    {
        var t = await _db.Tickets.Include(x=>x.Partido).ThenInclude(p=>p!.Estadio)
                         .Include(x=>x.Usuario).FirstOrDefaultAsync(x=>x.Id==id);
        if (t is null) return NotFound(new { message=$"Ticket id={id} no encontrado." });
        var uid = JwtService.ObtenerUsuarioId(User);
        if (t.UsuarioId!=uid && !User.IsInRole("Admin")) return Forbid();
        return Ok(Map(t,t.Partido!,t.Usuario!));
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Cancelar(int id)
    {
        var t = await _db.Tickets.FindAsync(id);
        if (t is null) return NotFound(new { message=$"Ticket id={id} no encontrado." });
        if (t.Estado=="Cancelado") return BadRequest(new { message="Ya está cancelado." });
        var uid = JwtService.ObtenerUsuarioId(User);
        if (t.UsuarioId!=uid && !User.IsInRole("Admin")) return Forbid();
        t.Estado="Cancelado"; await _db.SaveChangesAsync();
        return Ok(new { message="Ticket cancelado.", id });
    }

    private static string Codigo(int uid, ComprarTicketRequest req) =>
        Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(
            $"FIFA2026-U{uid}-P{req.PartidoId}-{req.Sector}-{req.Fila}{req.Asiento}-{DateTime.UtcNow.Ticks}"))
        [..16].ToUpper();

    internal static TicketResponse Map(Ticket t, Partido p, Usuario u) => new()
    {
        Id=t.Id, PartidoId=t.PartidoId,
        PartidoDesc=$"{p.TeamA} vs {p.TeamB}",
        Fecha=p.MatchDate.ToString("yyyy-MM-dd HH:mm"),
        Estadio=p.Estadio?.Nombre ?? "",
        NombreComprador=u.Nombre, Email=u.Email, UsuarioId=u.Id,
        Sector=t.Sector, Fila=t.Fila, Asiento=t.Asiento,
        Precio=t.Precio, Estado=t.Estado, CodigoQR=t.CodigoQR, FechaCompra=t.FechaCompra,
    };
}
