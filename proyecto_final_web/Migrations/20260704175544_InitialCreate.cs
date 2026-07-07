using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TicketsAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Estadios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacidad = table.Column<int>(type: "int", nullable: false),
                    ImagenUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estadios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DNI = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Partidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Phase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Group = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeamA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FlagA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScoreA = table.Column<int>(type: "int", nullable: true),
                    TeamB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FlagB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScoreB = table.Column<int>(type: "int", nullable: true),
                    MatchDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Partidos_Estadios_EstadioId",
                        column: x => x.EstadioId,
                        principalTable: "Estadios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartidoId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Sector = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fila = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Asiento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCompra = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CodigoQR = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Partidos_PartidoId",
                        column: x => x.PartidoId,
                        principalTable: "Partidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Estadios",
                columns: new[] { "Id", "Capacidad", "Ciudad", "ImagenUrl", "Nombre", "Pais" },
                values: new object[,]
                {
                    { 1, 82500, "East Rutherford, NJ", null, "MetLife Stadium", "USA" },
                    { 2, 87523, "Ciudad de México", null, "Estadio Azteca", "MEX" },
                    { 3, 70240, "Inglewood, CA", null, "SoFi Stadium", "USA" },
                    { 4, 45000, "Guadalajara", null, "Estadio Akron", "MEX" },
                    { 5, 54500, "Vancouver", null, "BC Place", "CAN" },
                    { 6, 30000, "Toronto", null, "BMO Field", "CAN" },
                    { 7, 80000, "Arlington, TX", null, "AT&T Stadium", "USA" },
                    { 8, 65878, "Foxborough, MA", null, "Gillette Stadium", "USA" },
                    { 9, 68500, "Santa Clara, CA", null, "Levi's Stadium", "USA" },
                    { 10, 64767, "Miami, FL", null, "Hard Rock Stadium", "USA" },
                    { 11, 71000, "Atlanta, GA", null, "Mercedes-Benz Stadium", "USA" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Activo", "DNI", "Email", "FechaRegistro", "Nombre", "PasswordHash", "Rol" },
                values: new object[] { 1, true, "00000001", "admin@tuinc.com", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Administrador", "$2a$11$SFLfGA5b9SWxHIrJpBF7JeGHidP8cYGzSoPhOK3NuggUAY0NOHuaq", "Admin" });

            migrationBuilder.InsertData(
                table: "Partidos",
                columns: new[] { "Id", "EstadioId", "FlagA", "FlagB", "Group", "MatchDate", "Phase", "ScoreA", "ScoreB", "TeamA", "TeamB" },
                values: new object[,]
                {
                    { 1, 1, "🇦🇷", "🇲🇦", "A", new DateTime(2026, 6, 12, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Argentina", "Marruecos" },
                    { 2, 2, "🇧🇷", "🇪🇸", "B", new DateTime(2026, 6, 13, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Brasil", "España" },
                    { 3, 3, "🇫🇷", "🇩🇪", "C", new DateTime(2026, 6, 14, 21, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Francia", "Alemania" },
                    { 4, 4, "🇵🇹", "🇲🇽", "D", new DateTime(2026, 6, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Portugal", "México" },
                    { 5, 5, "🏴󠁧󠁢󠁥󠁮󠁧󠁿", "🇳🇱", "E", new DateTime(2026, 6, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Inglaterra", "Países Bajos" },
                    { 6, 6, "🇺🇾", "🇧🇪", "F", new DateTime(2026, 6, 17, 21, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Uruguay", "Bélgica" },
                    { 7, 7, "🇮🇹", "🇨🇴", "G", new DateTime(2026, 6, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Italia", "Colombia" },
                    { 8, 8, "🇯🇵", "🇸🇳", "H", new DateTime(2026, 6, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Japón", "Senegal" },
                    { 9, 9, "🏆", "🥈", null, new DateTime(2026, 7, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador A", "Segundo B" },
                    { 10, 10, "🔢", "🔢", null, new DateTime(2026, 7, 8, 20, 0, 0, 0, DateTimeKind.Unspecified), "Cuartos", null, null, "Por definir", "Por definir" },
                    { 11, 11, "🔢", "🔢", null, new DateTime(2026, 7, 14, 20, 0, 0, 0, DateTimeKind.Unspecified), "Semifinal", null, null, "Por definir", "Por definir" },
                    { 12, 1, "🏆", "🏆", null, new DateTime(2026, 7, 19, 18, 0, 0, 0, DateTimeKind.Unspecified), "Final", null, null, "Por definir", "Por definir" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Partidos_EstadioId",
                table: "Partidos",
                column: "EstadioId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_PartidoId",
                table: "Tickets",
                column: "PartidoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_UsuarioId",
                table: "Tickets",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Partidos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Estadios");
        }
    }
}
