using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiTurnos.Migrations
{
    /// <inheritdoc />
    public partial class TurnosInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Turnos",
                columns: table => new
                {
                    NumeroTurno = table.Column<int>(type: "INTEGER", nullable: false),
                    HoraLlamado = table.Column<DateTime>(type: "TEXT", nullable: true),
                    MotivoCancelacion = table.Column<string>(type: "TEXT", nullable: true),
                    Estado = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turnos", x => x.NumeroTurno);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Turnos");
        }
    }
}
