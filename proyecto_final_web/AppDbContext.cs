using Microsoft.EntityFrameworkCore;
using TicketsAPI.Models;

namespace TicketsAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Estadio>  Estadios  { get; set; }
    public DbSet<Partido>  Partidos  { get; set; }
    public DbSet<Ticket>   Tickets   { get; set; }
    public DbSet<Usuario>  Usuarios  { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<Ticket>().Property(t => t.Precio).HasColumnType("decimal(10,2)");
        mb.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();

        mb.Entity<Ticket>()
            .HasOne(t => t.Usuario).WithMany(u => u.Tickets)
            .HasForeignKey(t => t.UsuarioId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Ticket>()
            .HasOne(t => t.Partido).WithMany(p => p.Tickets)
            .HasForeignKey(t => t.PartidoId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Estadio>().HasData(
            new Estadio { Id=1,  Nombre="MetLife Stadium",       Ciudad="East Rutherford, NJ", Pais="USA", Capacidad=82500  },
            new Estadio { Id=2,  Nombre="Estadio Azteca",       Ciudad="Ciudad de México", Pais="MEX", Capacidad=87523  },
            new Estadio { Id=3,  Nombre="SoFi Stadium",       Ciudad="Inglewood, CA", Pais="USA", Capacidad=70240  },
            new Estadio { Id=4,  Nombre="Estadio Akron",       Ciudad="Guadalajara", Pais="MEX", Capacidad=45000  },
            new Estadio { Id=5,  Nombre="BC Place",       Ciudad="Vancouver", Pais="CAN", Capacidad=54500  },
            new Estadio { Id=6,  Nombre="BMO Field",       Ciudad="Toronto", Pais="CAN", Capacidad=30000  },
            new Estadio { Id=7,  Nombre="AT&T Stadium",       Ciudad="Arlington, TX", Pais="USA", Capacidad=80000  },
            new Estadio { Id=8,  Nombre="Gillette Stadium",       Ciudad="Foxborough, MA", Pais="USA", Capacidad=65878  },
            new Estadio { Id=9,  Nombre="Levi's Stadium",       Ciudad="Santa Clara, CA", Pais="USA", Capacidad=68500  },
            new Estadio { Id=10,  Nombre="Hard Rock Stadium",       Ciudad="Miami, FL", Pais="USA", Capacidad=64767  },
            new Estadio { Id=11,  Nombre="Mercedes-Benz Stadium",       Ciudad="Atlanta, GA", Pais="USA", Capacidad=71000  },
            new Estadio { Id=12,  Nombre="Lumen Field",       Ciudad="Seattle, WA", Pais="USA", Capacidad=69000  },
            new Estadio { Id=13,  Nombre="Arrowhead Stadium",       Ciudad="Kansas City, MO", Pais="USA", Capacidad=76416  },
            new Estadio { Id=14,  Nombre="Lincoln Financial Field",       Ciudad="Philadelphia, PA", Pais="USA", Capacidad=69796  },
            new Estadio { Id=15,  Nombre="NRG Stadium",       Ciudad="Houston, TX", Pais="USA", Capacidad=72220  },
            new Estadio { Id=16,  Nombre="Estadio BBVA",       Ciudad="Monterrey", Pais="MEX", Capacidad=53500  }
        );

        mb.Entity<Partido>().HasData(
            new Partido { Id=1, Phase="Grupo", Group="A", TeamA="México", FlagA="🇲🇽", TeamB="Sudáfrica", FlagB="🇿🇦", MatchDate=new DateTime(2026,6,11,18,0,0), EstadioId=1 },
            new Partido { Id=2, Phase="Grupo", Group="A", TeamA="Corea del Sur", FlagA="🇰🇷", TeamB="Chequia", FlagB="🇨🇿", MatchDate=new DateTime(2026,6,11,15,0,0), EstadioId=2 },
            new Partido { Id=3, Phase="Grupo", Group="A", TeamA="México", FlagA="🇲🇽", TeamB="Corea del Sur", FlagB="🇰🇷", MatchDate=new DateTime(2026,6,11,18,0,0), EstadioId=3 },
            new Partido { Id=4, Phase="Grupo", Group="A", TeamA="Sudáfrica", FlagA="🇿🇦", TeamB="Chequia", FlagB="🇨🇿", MatchDate=new DateTime(2026,6,11,15,0,0), EstadioId=4 },
            new Partido { Id=5, Phase="Grupo", Group="A", TeamA="México", FlagA="🇲🇽", TeamB="Chequia", FlagB="🇨🇿", MatchDate=new DateTime(2026,6,12,18,0,0), EstadioId=5 },
            new Partido { Id=6, Phase="Grupo", Group="A", TeamA="Sudáfrica", FlagA="🇿🇦", TeamB="Corea del Sur", FlagB="🇰🇷", MatchDate=new DateTime(2026,6,12,15,0,0), EstadioId=6 },
            new Partido { Id=7, Phase="Grupo", Group="B", TeamA="Canadá", FlagA="🇨🇦", TeamB="Suiza", FlagB="🇨🇭", MatchDate=new DateTime(2026,6,12,18,0,0), EstadioId=7 },
            new Partido { Id=8, Phase="Grupo", Group="B", TeamA="Bosnia", FlagA="🇧🇦", TeamB="Qatar", FlagB="🇶🇦", MatchDate=new DateTime(2026,6,12,15,0,0), EstadioId=8 },
            new Partido { Id=9, Phase="Grupo", Group="B", TeamA="Canadá", FlagA="🇨🇦", TeamB="Bosnia", FlagB="🇧🇦", MatchDate=new DateTime(2026,6,12,18,0,0), EstadioId=9 },
            new Partido { Id=10, Phase="Grupo", Group="B", TeamA="Suiza", FlagA="🇨🇭", TeamB="Qatar", FlagB="🇶🇦", MatchDate=new DateTime(2026,6,13,15,0,0), EstadioId=10 },
            new Partido { Id=11, Phase="Grupo", Group="B", TeamA="Canadá", FlagA="🇨🇦", TeamB="Qatar", FlagB="🇶🇦", MatchDate=new DateTime(2026,6,13,18,0,0), EstadioId=11 },
            new Partido { Id=12, Phase="Grupo", Group="B", TeamA="Suiza", FlagA="🇨🇭", TeamB="Bosnia", FlagB="🇧🇦", MatchDate=new DateTime(2026,6,13,15,0,0), EstadioId=12 },
            new Partido { Id=13, Phase="Grupo", Group="C", TeamA="Brasil", FlagA="🇧🇷", TeamB="Croacia", FlagB="🇭🇷", MatchDate=new DateTime(2026,6,13,18,0,0), EstadioId=13 },
            new Partido { Id=14, Phase="Grupo", Group="C", TeamA="Ghana", FlagA="🇬🇭", TeamB="Escocia", FlagB="🏴󠁧󠁢󠁳󠁣󠁴󠁿", MatchDate=new DateTime(2026,6,13,15,0,0), EstadioId=14 },
            new Partido { Id=15, Phase="Grupo", Group="C", TeamA="Brasil", FlagA="🇧🇷", TeamB="Ghana", FlagB="🇬🇭", MatchDate=new DateTime(2026,6,14,18,0,0), EstadioId=15 },
            new Partido { Id=16, Phase="Grupo", Group="C", TeamA="Croacia", FlagA="🇭🇷", TeamB="Escocia", FlagB="🏴󠁧󠁢󠁳󠁣󠁴󠁿", MatchDate=new DateTime(2026,6,14,15,0,0), EstadioId=16 },
            new Partido { Id=17, Phase="Grupo", Group="C", TeamA="Brasil", FlagA="🇧🇷", TeamB="Escocia", FlagB="🏴󠁧󠁢󠁳󠁣󠁴󠁿", MatchDate=new DateTime(2026,6,14,18,0,0), EstadioId=1 },
            new Partido { Id=18, Phase="Grupo", Group="C", TeamA="Croacia", FlagA="🇭🇷", TeamB="Ghana", FlagB="🇬🇭", MatchDate=new DateTime(2026,6,14,15,0,0), EstadioId=2 },
            new Partido { Id=19, Phase="Grupo", Group="D", TeamA="Estados Unidos", FlagA="🇺🇸", TeamB="Paraguay", FlagB="🇵🇾", MatchDate=new DateTime(2026,6,14,18,0,0), EstadioId=3 },
            new Partido { Id=20, Phase="Grupo", Group="D", TeamA="Australia", FlagA="🇦🇺", TeamB="Turquía", FlagB="🇹🇷", MatchDate=new DateTime(2026,6,15,15,0,0), EstadioId=4 },
            new Partido { Id=21, Phase="Grupo", Group="D", TeamA="Estados Unidos", FlagA="🇺🇸", TeamB="Australia", FlagB="🇦🇺", MatchDate=new DateTime(2026,6,15,18,0,0), EstadioId=5 },
            new Partido { Id=22, Phase="Grupo", Group="D", TeamA="Paraguay", FlagA="🇵🇾", TeamB="Turquía", FlagB="🇹🇷", MatchDate=new DateTime(2026,6,15,15,0,0), EstadioId=6 },
            new Partido { Id=23, Phase="Grupo", Group="D", TeamA="Estados Unidos", FlagA="🇺🇸", TeamB="Turquía", FlagB="🇹🇷", MatchDate=new DateTime(2026,6,15,18,0,0), EstadioId=7 },
            new Partido { Id=24, Phase="Grupo", Group="D", TeamA="Paraguay", FlagA="🇵🇾", TeamB="Australia", FlagB="🇦🇺", MatchDate=new DateTime(2026,6,15,15,0,0), EstadioId=8 },
            new Partido { Id=25, Phase="Grupo", Group="E", TeamA="España", FlagA="🇪🇸", TeamB="Costa de Marfil", FlagB="🇨🇮", MatchDate=new DateTime(2026,6,16,18,0,0), EstadioId=9 },
            new Partido { Id=26, Phase="Grupo", Group="E", TeamA="Uzbekistán", FlagA="🇺🇿", TeamB="Panamá", FlagB="🇵🇦", MatchDate=new DateTime(2026,6,16,15,0,0), EstadioId=10 },
            new Partido { Id=27, Phase="Grupo", Group="E", TeamA="España", FlagA="🇪🇸", TeamB="Uzbekistán", FlagB="🇺🇿", MatchDate=new DateTime(2026,6,16,18,0,0), EstadioId=11 },
            new Partido { Id=28, Phase="Grupo", Group="E", TeamA="Costa de Marfil", FlagA="🇨🇮", TeamB="Panamá", FlagB="🇵🇦", MatchDate=new DateTime(2026,6,16,15,0,0), EstadioId=12 },
            new Partido { Id=29, Phase="Grupo", Group="E", TeamA="España", FlagA="🇪🇸", TeamB="Panamá", FlagB="🇵🇦", MatchDate=new DateTime(2026,6,16,18,0,0), EstadioId=13 },
            new Partido { Id=30, Phase="Grupo", Group="E", TeamA="Costa de Marfil", FlagA="🇨🇮", TeamB="Uzbekistán", FlagB="🇺🇿", MatchDate=new DateTime(2026,6,17,15,0,0), EstadioId=14 },
            new Partido { Id=31, Phase="Grupo", Group="F", TeamA="Argentina", FlagA="🇦🇷", TeamB="Algeria", FlagB="🇩🇿", MatchDate=new DateTime(2026,6,17,18,0,0), EstadioId=15 },
            new Partido { Id=32, Phase="Grupo", Group="F", TeamA="Austria", FlagA="🇦🇹", TeamB="Jordania", FlagB="🇯🇴", MatchDate=new DateTime(2026,6,17,15,0,0), EstadioId=16 },
            new Partido { Id=33, Phase="Grupo", Group="F", TeamA="Argentina", FlagA="🇦🇷", TeamB="Austria", FlagB="🇦🇹", MatchDate=new DateTime(2026,6,17,18,0,0), EstadioId=1 },
            new Partido { Id=34, Phase="Grupo", Group="F", TeamA="Algeria", FlagA="🇩🇿", TeamB="Jordania", FlagB="🇯🇴", MatchDate=new DateTime(2026,6,17,15,0,0), EstadioId=2 },
            new Partido { Id=35, Phase="Grupo", Group="F", TeamA="Argentina", FlagA="🇦🇷", TeamB="Jordania", FlagB="🇯🇴", MatchDate=new DateTime(2026,6,18,18,0,0), EstadioId=3 },
            new Partido { Id=36, Phase="Grupo", Group="F", TeamA="Algeria", FlagA="🇩🇿", TeamB="Austria", FlagB="🇦🇹", MatchDate=new DateTime(2026,6,18,15,0,0), EstadioId=4 },
            new Partido { Id=37, Phase="Grupo", Group="G", TeamA="Portugal", FlagA="🇵🇹", TeamB="Colombia", FlagB="🇨🇴", MatchDate=new DateTime(2026,6,18,18,0,0), EstadioId=5 },
            new Partido { Id=38, Phase="Grupo", Group="G", TeamA="Uzbekistán2", FlagA="🇺🇿", TeamB="Egipto", FlagB="🇪🇬", MatchDate=new DateTime(2026,6,18,15,0,0), EstadioId=6 },
            new Partido { Id=39, Phase="Grupo", Group="G", TeamA="Portugal", FlagA="🇵🇹", TeamB="Uzbekistán2", FlagB="🇺🇿", MatchDate=new DateTime(2026,6,18,18,0,0), EstadioId=7 },
            new Partido { Id=40, Phase="Grupo", Group="G", TeamA="Colombia", FlagA="🇨🇴", TeamB="Egipto", FlagB="🇪🇬", MatchDate=new DateTime(2026,6,19,15,0,0), EstadioId=8 },
            new Partido { Id=41, Phase="Grupo", Group="G", TeamA="Portugal", FlagA="🇵🇹", TeamB="Egipto", FlagB="🇪🇬", MatchDate=new DateTime(2026,6,19,18,0,0), EstadioId=9 },
            new Partido { Id=42, Phase="Grupo", Group="G", TeamA="Colombia", FlagA="🇨🇴", TeamB="Uzbekistán2", FlagB="🇺🇿", MatchDate=new DateTime(2026,6,19,15,0,0), EstadioId=10 },
            new Partido { Id=43, Phase="Grupo", Group="H", TeamA="Francia", FlagA="🇫🇷", TeamB="Senegal", FlagB="🇸🇳", MatchDate=new DateTime(2026,6,19,18,0,0), EstadioId=11 },
            new Partido { Id=44, Phase="Grupo", Group="H", TeamA="Noruega", FlagA="🇳🇴", TeamB="Irak", FlagB="🇮🇶", MatchDate=new DateTime(2026,6,19,15,0,0), EstadioId=12 },
            new Partido { Id=45, Phase="Grupo", Group="H", TeamA="Francia", FlagA="🇫🇷", TeamB="Noruega", FlagB="🇳🇴", MatchDate=new DateTime(2026,6,20,18,0,0), EstadioId=13 },
            new Partido { Id=46, Phase="Grupo", Group="H", TeamA="Senegal", FlagA="🇸🇳", TeamB="Irak", FlagB="🇮🇶", MatchDate=new DateTime(2026,6,20,15,0,0), EstadioId=14 },
            new Partido { Id=47, Phase="Grupo", Group="H", TeamA="Francia", FlagA="🇫🇷", TeamB="Irak", FlagB="🇮🇶", MatchDate=new DateTime(2026,6,20,18,0,0), EstadioId=15 },
            new Partido { Id=48, Phase="Grupo", Group="H", TeamA="Senegal", FlagA="🇸🇳", TeamB="Noruega", FlagB="🇳🇴", MatchDate=new DateTime(2026,6,20,15,0,0), EstadioId=16 },
            new Partido { Id=49, Phase="Grupo", Group="I", TeamA="Inglaterra", FlagA="🏴󠁧󠁢󠁥󠁮󠁧󠁿", TeamB="Curazao", FlagB="🇨🇼", MatchDate=new DateTime(2026,6,20,18,0,0), EstadioId=1 },
            new Partido { Id=50, Phase="Grupo", Group="I", TeamA="Nueva Zelanda", FlagA="🇳🇿", TeamB="Costa Rica", FlagB="🇨🇷", MatchDate=new DateTime(2026,6,21,15,0,0), EstadioId=2 },
            new Partido { Id=51, Phase="Grupo", Group="I", TeamA="Inglaterra", FlagA="🏴󠁧󠁢󠁥󠁮󠁧󠁿", TeamB="Nueva Zelanda", FlagB="🇳🇿", MatchDate=new DateTime(2026,6,21,18,0,0), EstadioId=3 },
            new Partido { Id=52, Phase="Grupo", Group="I", TeamA="Curazao", FlagA="🇨🇼", TeamB="Costa Rica", FlagB="🇨🇷", MatchDate=new DateTime(2026,6,21,15,0,0), EstadioId=4 },
            new Partido { Id=53, Phase="Grupo", Group="I", TeamA="Inglaterra", FlagA="🏴󠁧󠁢󠁥󠁮󠁧󠁿", TeamB="Costa Rica", FlagB="🇨🇷", MatchDate=new DateTime(2026,6,21,18,0,0), EstadioId=5 },
            new Partido { Id=54, Phase="Grupo", Group="I", TeamA="Curazao", FlagA="🇨🇼", TeamB="Nueva Zelanda", FlagB="🇳🇿", MatchDate=new DateTime(2026,6,21,15,0,0), EstadioId=6 },
            new Partido { Id=55, Phase="Grupo", Group="J", TeamA="Bélgica", FlagA="🇧🇪", TeamB="Marruecos", FlagB="🇲🇦", MatchDate=new DateTime(2026,6,22,18,0,0), EstadioId=7 },
            new Partido { Id=56, Phase="Grupo", Group="J", TeamA="Cabo Verde", FlagA="🇨🇻", TeamB="Haití", FlagB="🇭🇹", MatchDate=new DateTime(2026,6,22,15,0,0), EstadioId=8 },
            new Partido { Id=57, Phase="Grupo", Group="J", TeamA="Bélgica", FlagA="🇧🇪", TeamB="Cabo Verde", FlagB="🇨🇻", MatchDate=new DateTime(2026,6,22,18,0,0), EstadioId=9 },
            new Partido { Id=58, Phase="Grupo", Group="J", TeamA="Marruecos", FlagA="🇲🇦", TeamB="Haití", FlagB="🇭🇹", MatchDate=new DateTime(2026,6,22,15,0,0), EstadioId=10 },
            new Partido { Id=59, Phase="Grupo", Group="J", TeamA="Bélgica", FlagA="🇧🇪", TeamB="Haití", FlagB="🇭🇹", MatchDate=new DateTime(2026,6,22,18,0,0), EstadioId=11 },
            new Partido { Id=60, Phase="Grupo", Group="J", TeamA="Marruecos", FlagA="🇲🇦", TeamB="Cabo Verde", FlagB="🇨🇻", MatchDate=new DateTime(2026,6,23,15,0,0), EstadioId=12 },
            new Partido { Id=61, Phase="Grupo", Group="K", TeamA="Alemania", FlagA="🇩🇪", TeamB="Ecuador", FlagB="🇪🇨", MatchDate=new DateTime(2026,6,23,18,0,0), EstadioId=13 },
            new Partido { Id=62, Phase="Grupo", Group="K", TeamA="Japón", FlagA="🇯🇵", TeamB="RD Congo", FlagB="🇨🇩", MatchDate=new DateTime(2026,6,23,15,0,0), EstadioId=14 },
            new Partido { Id=63, Phase="Grupo", Group="K", TeamA="Alemania", FlagA="🇩🇪", TeamB="Japón", FlagB="🇯🇵", MatchDate=new DateTime(2026,6,23,18,0,0), EstadioId=15 },
            new Partido { Id=64, Phase="Grupo", Group="K", TeamA="Ecuador", FlagA="🇪🇨", TeamB="RD Congo", FlagB="🇨🇩", MatchDate=new DateTime(2026,6,23,15,0,0), EstadioId=16 },
            new Partido { Id=65, Phase="Grupo", Group="K", TeamA="Alemania", FlagA="🇩🇪", TeamB="RD Congo", FlagB="🇨🇩", MatchDate=new DateTime(2026,6,24,18,0,0), EstadioId=1 },
            new Partido { Id=66, Phase="Grupo", Group="K", TeamA="Ecuador", FlagA="🇪🇨", TeamB="Japón", FlagB="🇯🇵", MatchDate=new DateTime(2026,6,24,15,0,0), EstadioId=2 },
            new Partido { Id=67, Phase="Grupo", Group="L", TeamA="Países Bajos", FlagA="🇳🇱", TeamB="Uruguay", FlagB="🇺🇾", MatchDate=new DateTime(2026,6,24,18,0,0), EstadioId=3 },
            new Partido { Id=68, Phase="Grupo", Group="L", TeamA="Túnez", FlagA="🇹🇳", TeamB="Arabia Saudita", FlagB="🇸🇦", MatchDate=new DateTime(2026,6,24,15,0,0), EstadioId=4 },
            new Partido { Id=69, Phase="Grupo", Group="L", TeamA="Países Bajos", FlagA="🇳🇱", TeamB="Túnez", FlagB="🇹🇳", MatchDate=new DateTime(2026,6,24,18,0,0), EstadioId=5 },
            new Partido { Id=70, Phase="Grupo", Group="L", TeamA="Uruguay", FlagA="🇺🇾", TeamB="Arabia Saudita", FlagB="🇸🇦", MatchDate=new DateTime(2026,6,25,15,0,0), EstadioId=6 },
            new Partido { Id=71, Phase="Grupo", Group="L", TeamA="Países Bajos", FlagA="🇳🇱", TeamB="Arabia Saudita", FlagB="🇸🇦", MatchDate=new DateTime(2026,6,25,18,0,0), EstadioId=7 },
            new Partido { Id=72, Phase="Grupo", Group="L", TeamA="Uruguay", FlagA="🇺🇾", TeamB="Túnez", FlagB="🇹🇳", MatchDate=new DateTime(2026,6,25,15,0,0), EstadioId=8 },
            new Partido { Id=73, Phase="Dieciseisavos", Group=null, TeamA="Ganador GA", FlagA="🏆", TeamB="2do Grupo D", FlagB="🥈", MatchDate=new DateTime(2026,6,28,15,0,0), EstadioId=9 },
            new Partido { Id=74, Phase="Dieciseisavos", Group=null, TeamA="Ganador GB", FlagA="🏆", TeamB="2do Grupo E", FlagB="🥈", MatchDate=new DateTime(2026,6,28,18,0,0), EstadioId=10 },
            new Partido { Id=75, Phase="Dieciseisavos", Group=null, TeamA="Ganador GC", FlagA="🏆", TeamB="2do Grupo F", FlagB="🥈", MatchDate=new DateTime(2026,6,29,15,0,0), EstadioId=11 },
            new Partido { Id=76, Phase="Dieciseisavos", Group=null, TeamA="Ganador GD", FlagA="🏆", TeamB="2do Grupo G", FlagB="🥈", MatchDate=new DateTime(2026,6,29,18,0,0), EstadioId=12 },
            new Partido { Id=77, Phase="Dieciseisavos", Group=null, TeamA="Ganador GE", FlagA="🏆", TeamB="2do Grupo H", FlagB="🥈", MatchDate=new DateTime(2026,6,30,15,0,0), EstadioId=13 },
            new Partido { Id=78, Phase="Dieciseisavos", Group=null, TeamA="Ganador GF", FlagA="🏆", TeamB="2do Grupo I", FlagB="🥈", MatchDate=new DateTime(2026,6,30,18,0,0), EstadioId=14 },
            new Partido { Id=79, Phase="Dieciseisavos", Group=null, TeamA="Ganador GG", FlagA="🏆", TeamB="2do Grupo J", FlagB="🥈", MatchDate=new DateTime(2026,7,1,15,0,0), EstadioId=15 },
            new Partido { Id=80, Phase="Dieciseisavos", Group=null, TeamA="Ganador GH", FlagA="🏆", TeamB="2do Grupo K", FlagB="🥈", MatchDate=new DateTime(2026,7,1,18,0,0), EstadioId=16 },
            new Partido { Id=81, Phase="Dieciseisavos", Group=null, TeamA="Ganador GE", FlagA="🏆", TeamB="2do Grupo H", FlagB="🥈", MatchDate=new DateTime(2026,7,1,15,0,0), EstadioId=1 },
            new Partido { Id=82, Phase="Dieciseisavos", Group=null, TeamA="Ganador GF", FlagA="🏆", TeamB="2do Grupo I", FlagB="🥈", MatchDate=new DateTime(2026,7,1,18,0,0), EstadioId=2 },
            new Partido { Id=83, Phase="Dieciseisavos", Group=null, TeamA="Ganador GG", FlagA="🏆", TeamB="2do Grupo J", FlagB="🥈", MatchDate=new DateTime(2026,7,2,15,0,0), EstadioId=3 },
            new Partido { Id=84, Phase="Dieciseisavos", Group=null, TeamA="Ganador GH", FlagA="🏆", TeamB="2do Grupo K", FlagB="🥈", MatchDate=new DateTime(2026,7,2,18,0,0), EstadioId=4 },
            new Partido { Id=85, Phase="Dieciseisavos", Group=null, TeamA="Ganador GI", FlagA="🏆", TeamB="2do Grupo L", FlagB="🥈", MatchDate=new DateTime(2026,7,3,15,0,0), EstadioId=5 },
            new Partido { Id=86, Phase="Dieciseisavos", Group=null, TeamA="Ganador GJ", FlagA="🏆", TeamB="2do Grupo A", FlagB="🥈", MatchDate=new DateTime(2026,7,3,18,0,0), EstadioId=6 },
            new Partido { Id=87, Phase="Dieciseisavos", Group=null, TeamA="Ganador GK", FlagA="🏆", TeamB="2do Grupo B", FlagB="🥈", MatchDate=new DateTime(2026,7,4,15,0,0), EstadioId=7 },
            new Partido { Id=88, Phase="Dieciseisavos", Group=null, TeamA="Ganador GL", FlagA="🏆", TeamB="2do Grupo C", FlagB="🥈", MatchDate=new DateTime(2026,7,4,18,0,0), EstadioId=8 },
            new Partido { Id=89, Phase="Octavos", Group=null, TeamA="Ganador D1", FlagA="🔥", TeamB="Ganador D2", FlagB="🔥", MatchDate=new DateTime(2026,7,4,13,0,0), EstadioId=9 },
            new Partido { Id=90, Phase="Octavos", Group=null, TeamA="Ganador D3", FlagA="🔥", TeamB="Ganador D4", FlagB="🔥", MatchDate=new DateTime(2026,7,4,16,0,0), EstadioId=10 },
            new Partido { Id=91, Phase="Octavos", Group=null, TeamA="Ganador D5", FlagA="🔥", TeamB="Ganador D6", FlagB="🔥", MatchDate=new DateTime(2026,7,4,19,0,0), EstadioId=11 },
            new Partido { Id=92, Phase="Octavos", Group=null, TeamA="Ganador D7", FlagA="🔥", TeamB="Ganador D8", FlagB="🔥", MatchDate=new DateTime(2026,7,5,13,0,0), EstadioId=12 },
            new Partido { Id=93, Phase="Octavos", Group=null, TeamA="Ganador D9", FlagA="🔥", TeamB="Ganador D10", FlagB="🔥", MatchDate=new DateTime(2026,7,5,16,0,0), EstadioId=13 },
            new Partido { Id=94, Phase="Octavos", Group=null, TeamA="Ganador D11", FlagA="🔥", TeamB="Ganador D12", FlagB="🔥", MatchDate=new DateTime(2026,7,5,19,0,0), EstadioId=14 },
            new Partido { Id=95, Phase="Octavos", Group=null, TeamA="Ganador D13", FlagA="🔥", TeamB="Ganador D14", FlagB="🔥", MatchDate=new DateTime(2026,7,6,13,0,0), EstadioId=15 },
            new Partido { Id=96, Phase="Octavos", Group=null, TeamA="Ganador D15", FlagA="🔥", TeamB="Ganador D16", FlagB="🔥", MatchDate=new DateTime(2026,7,6,16,0,0), EstadioId=16 },
            new Partido { Id=97, Phase="Cuartos", Group=null, TeamA="Ganador O1", FlagA="⭐", TeamB="Ganador O2", FlagB="⭐", MatchDate=new DateTime(2026,7,9,15,0,0), EstadioId=1 },
            new Partido { Id=98, Phase="Cuartos", Group=null, TeamA="Ganador O3", FlagA="⭐", TeamB="Ganador O4", FlagB="⭐", MatchDate=new DateTime(2026,7,9,19,0,0), EstadioId=2 },
            new Partido { Id=99, Phase="Cuartos", Group=null, TeamA="Ganador O5", FlagA="⭐", TeamB="Ganador O6", FlagB="⭐", MatchDate=new DateTime(2026,7,10,15,0,0), EstadioId=3 },
            new Partido { Id=100, Phase="Cuartos", Group=null, TeamA="Ganador O7", FlagA="⭐", TeamB="Ganador O8", FlagB="⭐", MatchDate=new DateTime(2026,7,10,19,0,0), EstadioId=4 },
            new Partido { Id=101, Phase="Semifinal", Group=null, TeamA="Ganador C1", FlagA="🌟", TeamB="Ganador C2", FlagB="🌟", MatchDate=new DateTime(2026,7,14,15,0,0), EstadioId=7 },
            new Partido { Id=102, Phase="Semifinal", Group=null, TeamA="Ganador C3", FlagA="🌟", TeamB="Ganador C4", FlagB="🌟", MatchDate=new DateTime(2026,7,15,15,0,0), EstadioId=11 },
            new Partido { Id=103, Phase="TercerPuesto", Group=null, TeamA="Perdedor S1", FlagA="🥉", TeamB="Perdedor S2", FlagB="🥉", MatchDate=new DateTime(2026,7,18,15,0,0), EstadioId=10 },
            new Partido { Id=104, Phase="Final", Group=null, TeamA="Ganador S1", FlagA="🏆", TeamB="Ganador S2", FlagB="🏆", MatchDate=new DateTime(2026,7,19,15,0,0), EstadioId=1 }
        );

        // Hash BCrypt fijo de "Admin123!" — NO usar BCrypt.HashPassword() aquí
        // porque genera un salt aleatorio en cada compilación, lo que rompe migraciones.
        // Hash generado una sola vez con BCrypt.Net-Next 4.0.3, work factor 11.
        const string adminHash = "$2a$11$SFLfGA5b9SWxHIrJpBF7JeGHidP8cYGzSoPhOK3NuggUAY0NOHuaq";

        mb.Entity<Usuario>().HasData(new Usuario
        {
            Id=1, Nombre="Administrador", Email="admin@tuinc.com",
            PasswordHash = adminHash,
            DNI="00000001", Rol="Admin",
            FechaRegistro=new DateTime(2026,1,1), Activo=true,
        });
    }
}