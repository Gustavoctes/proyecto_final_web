using System.ComponentModel.DataAnnotations;

namespace TicketsAPI.DTOs;

public class RegistroRequest
{
    [Required][MinLength(3)] public string Nombre   { get; set; } = string.Empty;
    [Required][EmailAddress] public string Email    { get; set; } = string.Empty;
    [Required][MinLength(6)] public string Password { get; set; } = string.Empty;
    [Required]               public string DNI      { get; set; } = string.Empty;
}
public class LoginRequest
{
    [Required][EmailAddress] public string Email    { get; set; } = string.Empty;
    [Required]               public string Password { get; set; } = string.Empty;
}
public class AuthResponse
{
    public string   Token   { get; set; } = string.Empty;
    public string   Nombre  { get; set; } = string.Empty;
    public string   Email   { get; set; } = string.Empty;
    public string   Rol     { get; set; } = string.Empty;
    public DateTime Expira  { get; set; }
}
public class PerfilResponse
{
    public int      Id            { get; set; }
    public string   Nombre        { get; set; } = string.Empty;
    public string   Email         { get; set; } = string.Empty;
    public string   DNI           { get; set; } = string.Empty;
    public string   Rol           { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public bool     Activo        { get; set; }
}

public class EstadioResponse
{
    public int     Id        { get; set; }
    public string  Nombre    { get; set; } = string.Empty;
    public string  Ciudad    { get; set; } = string.Empty;
    public string  Pais      { get; set; } = string.Empty;
    public int     Capacidad { get; set; }
    public string? ImagenUrl { get; set; }
    public int     TotalPartidos { get; set; }
}
public class CreateEstadioRequest
{
    [Required][MinLength(3)] public string Nombre    { get; set; } = string.Empty;
    [Required]               public string Ciudad    { get; set; } = string.Empty;
    [Required]               public string Pais      { get; set; } = string.Empty;
    [Range(1000, 200000)]    public int    Capacidad  { get; set; }
    public string? ImagenUrl { get; set; }
}
public class UpdateEstadioRequest : CreateEstadioRequest { }

public class PartidoResponse
{
    public int     Id         { get; set; }
    public string  Phase      { get; set; } = string.Empty;
    public string? Group      { get; set; }
    public string  TeamA      { get; set; } = string.Empty;
    public string  FlagA      { get; set; } = string.Empty;
    public int?    ScoreA     { get; set; }
    public string  TeamB      { get; set; } = string.Empty;
    public string  FlagB      { get; set; } = string.Empty;
    public int?    ScoreB     { get; set; }
    public string  Date       { get; set; } = string.Empty;
    public string  Time       { get; set; } = string.Empty;
    public int     EstadioId  { get; set; }
    public string  Stadium    { get; set; } = string.Empty;
    public string  City       { get; set; } = string.Empty;
    public string  Country    { get; set; } = string.Empty;
    public int     Capacity   { get; set; }
    public string  TicketsAvailable { get; set; } = "available";
    public int     TotalTickets     { get; set; }
}
public class CreatePartidoRequest
{
    [Required] public string   Phase     { get; set; } = string.Empty;
    public string?             Group     { get; set; }
    [Required] public string   TeamA     { get; set; } = string.Empty;
    [Required] public string   FlagA     { get; set; } = string.Empty;
    [Required] public string   TeamB     { get; set; } = string.Empty;
    [Required] public string   FlagB     { get; set; } = string.Empty;
    [Required] public DateTime MatchDate { get; set; }
    [Required] public int      EstadioId { get; set; }
}
public class UpdatePartidoRequest : CreatePartidoRequest
{
    public int?  ScoreA { get; set; }
    public int?  ScoreB { get; set; }
}

public class UsuarioAdminResponse
{
    public int      Id            { get; set; }
    public string   Nombre        { get; set; } = string.Empty;
    public string   Email         { get; set; } = string.Empty;
    public string   DNI           { get; set; } = string.Empty;
    public string   Rol           { get; set; } = string.Empty;
    public bool     Activo        { get; set; }
    public DateTime FechaRegistro { get; set; }
    public int      TotalTickets  { get; set; }
}
public class UpdateUsuarioRequest
{
    [Required][MinLength(3)] public string Nombre { get; set; } = string.Empty;
    [Required][EmailAddress] public string Email  { get; set; } = string.Empty;
    [Required]               public string DNI    { get; set; } = string.Empty;
    [Required]               public string Rol    { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}

public class ComprarTicketRequest
{
    [Required] public int    PartidoId { get; set; }
    [Required] public string Sector    { get; set; } = string.Empty;
    [Required] public string Fila      { get; set; } = string.Empty;
    [Required] public string Asiento   { get; set; } = string.Empty;
}
public class TicketResponse
{
    public int      Id              { get; set; }
    public int      PartidoId       { get; set; }
    public string   PartidoDesc     { get; set; } = string.Empty;
    public string   Fecha           { get; set; } = string.Empty;
    public string   Estadio         { get; set; } = string.Empty;
    public string   NombreComprador { get; set; } = string.Empty;
    public string   Email           { get; set; } = string.Empty;
    public int      UsuarioId       { get; set; }
    public string   Sector          { get; set; } = string.Empty;
    public string   Fila            { get; set; } = string.Empty;
    public string   Asiento         { get; set; } = string.Empty;
    public decimal  Precio          { get; set; }
    public string   Estado          { get; set; } = string.Empty;
    public string   CodigoQR        { get; set; } = string.Empty;
    public DateTime FechaCompra     { get; set; }
}

public class DashboardStats
{
    public int     TotalPartidos  { get; set; }
    public int     TotalUsuarios  { get; set; }
    public int     TotalTickets   { get; set; }
    public decimal RecaudacionTotal { get; set; }
    public int     TicketsPendientes  { get; set; }
    public int     TicketsConfirmados { get; set; }
    public int     TicketsCancelados  { get; set; }
    public List<VentasPorFase>    VentasPorFase    { get; set; } = new();
    public List<VentasPorEstadio> VentasPorEstadio { get; set; } = new();
}
public class VentasPorFase
{
    public string Phase   { get; set; } = string.Empty;
    public int    Tickets { get; set; }
    public decimal Monto  { get; set; }
}
public class VentasPorEstadio
{
    public string  Estadio  { get; set; } = string.Empty;
    public int     Tickets  { get; set; }
    public decimal Monto    { get; set; }
}
