
namespace TicketsAPI.Models;

public class Estadio
{
    public int    Id        { get; set; }
    public string Nombre    { get; set; } = string.Empty;
    public string Ciudad    { get; set; } = string.Empty;
    public string Pais      { get; set; } = string.Empty;
    public int    Capacidad { get; set; }
    public string? ImagenUrl{ get; set; }

    public ICollection<Partido> Partidos { get; set; } = new List<Partido>();
}
