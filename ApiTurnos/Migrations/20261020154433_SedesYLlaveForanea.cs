using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiTurnos.Migrations
{
    /// <inheritdoc />
    public partial class SedesYLlaveForanea : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MotivoCancelacion",
                table: "Turnos",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SedeId",
                table: "Turnos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Sedes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sedes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_SedeId",
                table: "Turnos",
                column: "SedeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_Sedes_SedeId",
                table: "Turnos",
                column: "SedeId",
                principalTable: "Sedes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_Sedes_SedeId",
                table: "Turnos");

            migrationBuilder.DropTable(
                name: "Sedes");

            migrationBuilder.DropIndex(
                name: "IX_Turnos_SedeId",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "SedeId",
                table: "Turnos");

            migrationBuilder.AlterColumn<string>(
                name: "MotivoCancelacion",
                table: "Turnos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);
        }
    }
}
