namespace TicketsAPI.Models;

public class Partido
{
    public int      Id        { get; set; }
    public string   Phase     { get; set; } = string.Empty;
    public string?  Group     { get; set; }
    public string   TeamA     { get; set; } = string.Empty;
    public string   FlagA     { get; set; } = string.Empty;
    public int?     ScoreA    { get; set; }
    public string   TeamB     { get; set; } = string.Empty;
    public string   FlagB     { get; set; } = string.Empty;
    public int?     ScoreB    { get; set; }
    public DateTime MatchDate { get; set; }

    public int      EstadioId { get; set; }
    public Estadio? Estadio   { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
