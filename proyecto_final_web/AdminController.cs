using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketsAPI.Data;
using TicketsAPI.DTOs;

namespace TicketsAPI.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardStats>> Dashboard()
    {
        var tickets = await _db.Tickets
            .Include(t => t.Partido).ThenInclude(p => p!.Estadio)
            .ToListAsync();

        var stats = new DashboardStats
        {
            TotalPartidos       = await _db.Partidos.CountAsync(),
            TotalUsuarios       = await _db.Usuarios.CountAsync(u => u.Activo),
            TotalTickets        = tickets.Count,
            RecaudacionTotal    = tickets.Where(t=>t.Estado!="Cancelado").Sum(t=>t.Precio),
            TicketsPendientes   = tickets.Count(t=>t.Estado=="Pendiente"),
            TicketsConfirmados  = tickets.Count(t=>t.Estado=="Confirmado"),
            TicketsCancelados   = tickets.Count(t=>t.Estado=="Cancelado"),

            VentasPorFase = tickets
                .Where(t=>t.Estado!="Cancelado" && t.Partido!=null)
                .GroupBy(t=>t.Partido!.Phase)
                .Select(g=>new VentasPorFase { Phase=g.Key, Tickets=g.Count(), Monto=g.Sum(t=>t.Precio) })
                .OrderByDescending(v=>v.Monto).ToList(),

            VentasPorEstadio = tickets
                .Where(t=>t.Estado!="Cancelado" && t.Partido?.Estadio!=null)
                .GroupBy(t=>t.Partido!.Estadio!.Nombre)
                .Select(g=>new VentasPorEstadio { Estadio=g.Key, Tickets=g.Count(), Monto=g.Sum(t=>t.Precio) })
                .OrderByDescending(v=>v.Monto).ToList(),
        };

        return Ok(stats);
    }
}
