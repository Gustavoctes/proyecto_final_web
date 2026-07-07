namespace TicketsAPI.Models;

public class Ticket
{
    public int      Id          { get; set; }
    public int      PartidoId   { get; set; }
    public Partido? Partido     { get; set; }
    public int      UsuarioId   { get; set; }
    public Usuario? Usuario     { get; set; }
    public string   Sector      { get; set; } = string.Empty;
    public string   Fila        { get; set; } = string.Empty;
    public string   Asiento     { get; set; } = string.Empty;
    public decimal  Precio      { get; set; }
    public string   Estado      { get; set; } = "Confirmado";
    public DateTime FechaCompra { get; set; } = DateTime.UtcNow;
    public string   CodigoQR    { get; set; } = string.Empty;
}
