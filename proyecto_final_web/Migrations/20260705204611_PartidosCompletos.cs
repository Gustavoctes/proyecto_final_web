using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TicketsAPI.Migrations
{
    /// <inheritdoc />
    public partial class PartidosCompletos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Estadios",
                columns: new[] { "Id", "Capacidad", "Ciudad", "ImagenUrl", "Nombre", "Pais" },
                values: new object[,]
                {
                    { 12, 69000, "Seattle, WA", null, "Lumen Field", "USA" },
                    { 13, 76416, "Kansas City, MO", null, "Arrowhead Stadium", "USA" },
                    { 14, 69796, "Philadelphia, PA", null, "Lincoln Financial Field", "USA" },
                    { 15, 72220, "Houston, TX", null, "NRG Stadium", "USA" },
                    { 16, 53500, "Monterrey", null, "Estadio BBVA", "MEX" }
                });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FlagA", "FlagB", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇲🇽", "🇿🇦", new DateTime(2026, 6, 11, 18, 0, 0, 0, DateTimeKind.Unspecified), "México", "Sudáfrica" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇰🇷", "🇨🇿", "A", new DateTime(2026, 6, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), "Corea del Sur", "Chequia" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇲🇽", "🇰🇷", "A", new DateTime(2026, 6, 11, 18, 0, 0, 0, DateTimeKind.Unspecified), "México", "Corea del Sur" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇿🇦", "🇨🇿", "A", new DateTime(2026, 6, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), "Sudáfrica", "Chequia" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇲🇽", "🇨🇿", "A", new DateTime(2026, 6, 12, 18, 0, 0, 0, DateTimeKind.Unspecified), "México", "Chequia" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇿🇦", "🇰🇷", "A", new DateTime(2026, 6, 12, 15, 0, 0, 0, DateTimeKind.Unspecified), "Sudáfrica", "Corea del Sur" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇨🇦", "🇨🇭", "B", new DateTime(2026, 6, 12, 18, 0, 0, 0, DateTimeKind.Unspecified), "Canadá", "Suiza" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇧🇦", "🇶🇦", "B", new DateTime(2026, 6, 12, 15, 0, 0, 0, DateTimeKind.Unspecified), "Bosnia", "Qatar" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { "🇨🇦", "🇧🇦", "B", new DateTime(2026, 6, 12, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", "Canadá", "Bosnia" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { "🇨🇭", "🇶🇦", "B", new DateTime(2026, 6, 13, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", "Suiza", "Qatar" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { "🇨🇦", "🇶🇦", "B", new DateTime(2026, 6, 13, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", "Canadá", "Qatar" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "EstadioId", "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { 12, "🇨🇭", "🇧🇦", "B", new DateTime(2026, 6, 13, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", "Suiza", "Bosnia" });

            migrationBuilder.InsertData(
                table: "Partidos",
                columns: new[] { "Id", "EstadioId", "FlagA", "FlagB", "Group", "MatchDate", "Phase", "ScoreA", "ScoreB", "TeamA", "TeamB" },
                values: new object[,]
                {
                    { 17, 1, "🇧🇷", "🏴󠁧󠁢󠁳󠁣󠁴󠁿", "C", new DateTime(2026, 6, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Brasil", "Escocia" },
                    { 18, 2, "🇭🇷", "🇬🇭", "C", new DateTime(2026, 6, 14, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Croacia", "Ghana" },
                    { 19, 3, "🇺🇸", "🇵🇾", "D", new DateTime(2026, 6, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Estados Unidos", "Paraguay" },
                    { 20, 4, "🇦🇺", "🇹🇷", "D", new DateTime(2026, 6, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Australia", "Turquía" },
                    { 21, 5, "🇺🇸", "🇦🇺", "D", new DateTime(2026, 6, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Estados Unidos", "Australia" },
                    { 22, 6, "🇵🇾", "🇹🇷", "D", new DateTime(2026, 6, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Paraguay", "Turquía" },
                    { 23, 7, "🇺🇸", "🇹🇷", "D", new DateTime(2026, 6, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Estados Unidos", "Turquía" },
                    { 24, 8, "🇵🇾", "🇦🇺", "D", new DateTime(2026, 6, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Paraguay", "Australia" },
                    { 25, 9, "🇪🇸", "🇨🇮", "E", new DateTime(2026, 6, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "España", "Costa de Marfil" },
                    { 26, 10, "🇺🇿", "🇵🇦", "E", new DateTime(2026, 6, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Uzbekistán", "Panamá" },
                    { 27, 11, "🇪🇸", "🇺🇿", "E", new DateTime(2026, 6, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "España", "Uzbekistán" },
                    { 33, 1, "🇦🇷", "🇦🇹", "F", new DateTime(2026, 6, 17, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Argentina", "Austria" },
                    { 34, 2, "🇩🇿", "🇯🇴", "F", new DateTime(2026, 6, 17, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Algeria", "Jordania" },
                    { 35, 3, "🇦🇷", "🇯🇴", "F", new DateTime(2026, 6, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Argentina", "Jordania" },
                    { 36, 4, "🇩🇿", "🇦🇹", "F", new DateTime(2026, 6, 18, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Algeria", "Austria" },
                    { 37, 5, "🇵🇹", "🇨🇴", "G", new DateTime(2026, 6, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Portugal", "Colombia" },
                    { 38, 6, "🇺🇿", "🇪🇬", "G", new DateTime(2026, 6, 18, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Uzbekistán2", "Egipto" },
                    { 39, 7, "🇵🇹", "🇺🇿", "G", new DateTime(2026, 6, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Portugal", "Uzbekistán2" },
                    { 40, 8, "🇨🇴", "🇪🇬", "G", new DateTime(2026, 6, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Colombia", "Egipto" },
                    { 41, 9, "🇵🇹", "🇪🇬", "G", new DateTime(2026, 6, 19, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Portugal", "Egipto" },
                    { 42, 10, "🇨🇴", "🇺🇿", "G", new DateTime(2026, 6, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Colombia", "Uzbekistán2" },
                    { 43, 11, "🇫🇷", "🇸🇳", "H", new DateTime(2026, 6, 19, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Francia", "Senegal" },
                    { 49, 1, "🏴󠁧󠁢󠁥󠁮󠁧󠁿", "🇨🇼", "I", new DateTime(2026, 6, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Inglaterra", "Curazao" },
                    { 50, 2, "🇳🇿", "🇨🇷", "I", new DateTime(2026, 6, 21, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Nueva Zelanda", "Costa Rica" },
                    { 51, 3, "🏴󠁧󠁢󠁥󠁮󠁧󠁿", "🇳🇿", "I", new DateTime(2026, 6, 21, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Inglaterra", "Nueva Zelanda" },
                    { 52, 4, "🇨🇼", "🇨🇷", "I", new DateTime(2026, 6, 21, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Curazao", "Costa Rica" },
                    { 53, 5, "🏴󠁧󠁢󠁥󠁮󠁧󠁿", "🇨🇷", "I", new DateTime(2026, 6, 21, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Inglaterra", "Costa Rica" },
                    { 54, 6, "🇨🇼", "🇳🇿", "I", new DateTime(2026, 6, 21, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Curazao", "Nueva Zelanda" },
                    { 55, 7, "🇧🇪", "🇲🇦", "J", new DateTime(2026, 6, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Bélgica", "Marruecos" },
                    { 56, 8, "🇨🇻", "🇭🇹", "J", new DateTime(2026, 6, 22, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Cabo Verde", "Haití" },
                    { 57, 9, "🇧🇪", "🇨🇻", "J", new DateTime(2026, 6, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Bélgica", "Cabo Verde" },
                    { 58, 10, "🇲🇦", "🇭🇹", "J", new DateTime(2026, 6, 22, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Marruecos", "Haití" },
                    { 59, 11, "🇧🇪", "🇭🇹", "J", new DateTime(2026, 6, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Bélgica", "Haití" },
                    { 65, 1, "🇩🇪", "🇨🇩", "K", new DateTime(2026, 6, 24, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Alemania", "RD Congo" },
                    { 66, 2, "🇪🇨", "🇯🇵", "K", new DateTime(2026, 6, 24, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Ecuador", "Japón" },
                    { 67, 3, "🇳🇱", "🇺🇾", "L", new DateTime(2026, 6, 24, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Países Bajos", "Uruguay" },
                    { 68, 4, "🇹🇳", "🇸🇦", "L", new DateTime(2026, 6, 24, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Túnez", "Arabia Saudita" },
                    { 69, 5, "🇳🇱", "🇹🇳", "L", new DateTime(2026, 6, 24, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Países Bajos", "Túnez" },
                    { 70, 6, "🇺🇾", "🇸🇦", "L", new DateTime(2026, 6, 25, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Uruguay", "Arabia Saudita" },
                    { 71, 7, "🇳🇱", "🇸🇦", "L", new DateTime(2026, 6, 25, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Países Bajos", "Arabia Saudita" },
                    { 72, 8, "🇺🇾", "🇹🇳", "L", new DateTime(2026, 6, 25, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Uruguay", "Túnez" },
                    { 73, 9, "🏆", "🥈", null, new DateTime(2026, 6, 28, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GA", "2do Grupo D" },
                    { 74, 10, "🏆", "🥈", null, new DateTime(2026, 6, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GB", "2do Grupo E" },
                    { 75, 11, "🏆", "🥈", null, new DateTime(2026, 6, 29, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GC", "2do Grupo F" },
                    { 81, 1, "🏆", "🥈", null, new DateTime(2026, 7, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GE", "2do Grupo H" },
                    { 82, 2, "🏆", "🥈", null, new DateTime(2026, 7, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GF", "2do Grupo I" },
                    { 83, 3, "🏆", "🥈", null, new DateTime(2026, 7, 2, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GG", "2do Grupo J" },
                    { 84, 4, "🏆", "🥈", null, new DateTime(2026, 7, 2, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GH", "2do Grupo K" },
                    { 85, 5, "🏆", "🥈", null, new DateTime(2026, 7, 3, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GI", "2do Grupo L" },
                    { 86, 6, "🏆", "🥈", null, new DateTime(2026, 7, 3, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GJ", "2do Grupo A" },
                    { 87, 7, "🏆", "🥈", null, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GK", "2do Grupo B" },
                    { 88, 8, "🏆", "🥈", null, new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GL", "2do Grupo C" },
                    { 89, 9, "🔥", "🔥", null, new DateTime(2026, 7, 4, 13, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D1", "Ganador D2" },
                    { 90, 10, "🔥", "🔥", null, new DateTime(2026, 7, 4, 16, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D3", "Ganador D4" },
                    { 91, 11, "🔥", "🔥", null, new DateTime(2026, 7, 4, 19, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D5", "Ganador D6" },
                    { 97, 1, "⭐", "⭐", null, new DateTime(2026, 7, 9, 15, 0, 0, 0, DateTimeKind.Unspecified), "Cuartos", null, null, "Ganador O1", "Ganador O2" },
                    { 98, 2, "⭐", "⭐", null, new DateTime(2026, 7, 9, 19, 0, 0, 0, DateTimeKind.Unspecified), "Cuartos", null, null, "Ganador O3", "Ganador O4" },
                    { 99, 3, "⭐", "⭐", null, new DateTime(2026, 7, 10, 15, 0, 0, 0, DateTimeKind.Unspecified), "Cuartos", null, null, "Ganador O5", "Ganador O6" },
                    { 100, 4, "⭐", "⭐", null, new DateTime(2026, 7, 10, 19, 0, 0, 0, DateTimeKind.Unspecified), "Cuartos", null, null, "Ganador O7", "Ganador O8" },
                    { 101, 7, "🌟", "🌟", null, new DateTime(2026, 7, 14, 15, 0, 0, 0, DateTimeKind.Unspecified), "Semifinal", null, null, "Ganador C1", "Ganador C2" },
                    { 102, 11, "🌟", "🌟", null, new DateTime(2026, 7, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "Semifinal", null, null, "Ganador C3", "Ganador C4" },
                    { 103, 10, "🥉", "🥉", null, new DateTime(2026, 7, 18, 15, 0, 0, 0, DateTimeKind.Unspecified), "TercerPuesto", null, null, "Perdedor S1", "Perdedor S2" },
                    { 104, 1, "🏆", "🏆", null, new DateTime(2026, 7, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), "Final", null, null, "Ganador S1", "Ganador S2" },
                    { 13, 13, "🇧🇷", "🇭🇷", "C", new DateTime(2026, 6, 13, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Brasil", "Croacia" },
                    { 14, 14, "🇬🇭", "🏴󠁧󠁢󠁳󠁣󠁴󠁿", "C", new DateTime(2026, 6, 13, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Ghana", "Escocia" },
                    { 15, 15, "🇧🇷", "🇬🇭", "C", new DateTime(2026, 6, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Brasil", "Ghana" },
                    { 16, 16, "🇭🇷", "🏴󠁧󠁢󠁳󠁣󠁴󠁿", "C", new DateTime(2026, 6, 14, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Croacia", "Escocia" },
                    { 28, 12, "🇨🇮", "🇵🇦", "E", new DateTime(2026, 6, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Costa de Marfil", "Panamá" },
                    { 29, 13, "🇪🇸", "🇵🇦", "E", new DateTime(2026, 6, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "España", "Panamá" },
                    { 30, 14, "🇨🇮", "🇺🇿", "E", new DateTime(2026, 6, 17, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Costa de Marfil", "Uzbekistán" },
                    { 31, 15, "🇦🇷", "🇩🇿", "F", new DateTime(2026, 6, 17, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Argentina", "Algeria" },
                    { 32, 16, "🇦🇹", "🇯🇴", "F", new DateTime(2026, 6, 17, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Austria", "Jordania" },
                    { 44, 12, "🇳🇴", "🇮🇶", "H", new DateTime(2026, 6, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Noruega", "Irak" },
                    { 45, 13, "🇫🇷", "🇳🇴", "H", new DateTime(2026, 6, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Francia", "Noruega" },
                    { 46, 14, "🇸🇳", "🇮🇶", "H", new DateTime(2026, 6, 20, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Senegal", "Irak" },
                    { 47, 15, "🇫🇷", "🇮🇶", "H", new DateTime(2026, 6, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Francia", "Irak" },
                    { 48, 16, "🇸🇳", "🇳🇴", "H", new DateTime(2026, 6, 20, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Senegal", "Noruega" },
                    { 60, 12, "🇲🇦", "🇨🇻", "J", new DateTime(2026, 6, 23, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Marruecos", "Cabo Verde" },
                    { 61, 13, "🇩🇪", "🇪🇨", "K", new DateTime(2026, 6, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Alemania", "Ecuador" },
                    { 62, 14, "🇯🇵", "🇨🇩", "K", new DateTime(2026, 6, 23, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Japón", "RD Congo" },
                    { 63, 15, "🇩🇪", "🇯🇵", "K", new DateTime(2026, 6, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Alemania", "Japón" },
                    { 64, 16, "🇪🇨", "🇨🇩", "K", new DateTime(2026, 6, 23, 15, 0, 0, 0, DateTimeKind.Unspecified), "Grupo", null, null, "Ecuador", "RD Congo" },
                    { 76, 12, "🏆", "🥈", null, new DateTime(2026, 6, 29, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GD", "2do Grupo G" },
                    { 77, 13, "🏆", "🥈", null, new DateTime(2026, 6, 30, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GE", "2do Grupo H" },
                    { 78, 14, "🏆", "🥈", null, new DateTime(2026, 6, 30, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GF", "2do Grupo I" },
                    { 79, 15, "🏆", "🥈", null, new DateTime(2026, 7, 1, 15, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GG", "2do Grupo J" },
                    { 80, 16, "🏆", "🥈", null, new DateTime(2026, 7, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), "Dieciseisavos", null, null, "Ganador GH", "2do Grupo K" },
                    { 92, 12, "🔥", "🔥", null, new DateTime(2026, 7, 5, 13, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D7", "Ganador D8" },
                    { 93, 13, "🔥", "🔥", null, new DateTime(2026, 7, 5, 16, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D9", "Ganador D10" },
                    { 94, 14, "🔥", "🔥", null, new DateTime(2026, 7, 5, 19, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D11", "Ganador D12" },
                    { 95, 15, "🔥", "🔥", null, new DateTime(2026, 7, 6, 13, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D13", "Ganador D14" },
                    { 96, 16, "🔥", "🔥", null, new DateTime(2026, 7, 6, 16, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", null, null, "Ganador D15", "Ganador D16" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Estadios",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Estadios",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Estadios",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Estadios",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Estadios",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FlagA", "FlagB", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇦🇷", "🇲🇦", new DateTime(2026, 6, 12, 18, 0, 0, 0, DateTimeKind.Unspecified), "Argentina", "Marruecos" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇧🇷", "🇪🇸", "B", new DateTime(2026, 6, 13, 15, 0, 0, 0, DateTimeKind.Unspecified), "Brasil", "España" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇫🇷", "🇩🇪", "C", new DateTime(2026, 6, 14, 21, 0, 0, 0, DateTimeKind.Unspecified), "Francia", "Alemania" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇵🇹", "🇲🇽", "D", new DateTime(2026, 6, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), "Portugal", "México" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🏴󠁧󠁢󠁥󠁮󠁧󠁿", "🇳🇱", "E", new DateTime(2026, 6, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), "Inglaterra", "Países Bajos" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇺🇾", "🇧🇪", "F", new DateTime(2026, 6, 17, 21, 0, 0, 0, DateTimeKind.Unspecified), "Uruguay", "Bélgica" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇮🇹", "🇨🇴", "G", new DateTime(2026, 6, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), "Italia", "Colombia" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "TeamA", "TeamB" },
                values: new object[] { "🇯🇵", "🇸🇳", "H", new DateTime(2026, 6, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), "Japón", "Senegal" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { "🏆", "🥈", null, new DateTime(2026, 7, 1, 18, 0, 0, 0, DateTimeKind.Unspecified), "Octavos", "Ganador A", "Segundo B" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { "🔢", "🔢", null, new DateTime(2026, 7, 8, 20, 0, 0, 0, DateTimeKind.Unspecified), "Cuartos", "Por definir", "Por definir" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { "🔢", "🔢", null, new DateTime(2026, 7, 14, 20, 0, 0, 0, DateTimeKind.Unspecified), "Semifinal", "Por definir", "Por definir" });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "EstadioId", "FlagA", "FlagB", "Group", "MatchDate", "Phase", "TeamA", "TeamB" },
                values: new object[] { 1, "🏆", "🏆", null, new DateTime(2026, 7, 19, 18, 0, 0, 0, DateTimeKind.Unspecified), "Final", "Por definir", "Por definir" });
        }
    }
}
