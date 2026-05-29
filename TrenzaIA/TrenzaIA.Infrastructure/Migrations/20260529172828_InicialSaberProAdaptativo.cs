using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrenzaIA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InicialSaberProAdaptativo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_USUARIOS_SUBTEMAS_SubtemaId",
                table: "USUARIOS");

            migrationBuilder.DropColumn(
                name: "SubtemaDesentajaId",
                table: "USUARIOS");

            migrationBuilder.RenameColumn(
                name: "SubtemaId",
                table: "USUARIOS",
                newName: "SubtemaDesventajaId");

            migrationBuilder.RenameIndex(
                name: "IX_USUARIOS_SubtemaId",
                table: "USUARIOS",
                newName: "IX_USUARIOS_SubtemaDesventajaId");

            migrationBuilder.AddColumn<int>(
                name: "dificultadPregunta",
                table: "PREGUNTAS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "PREGUNTAS",
                keyColumn: "Id",
                keyValue: 1,
                column: "dificultadPregunta",
                value: 0);

            migrationBuilder.UpdateData(
                table: "PREGUNTAS",
                keyColumn: "Id",
                keyValue: 2,
                column: "dificultadPregunta",
                value: 0);

            migrationBuilder.UpdateData(
                table: "PREGUNTAS",
                keyColumn: "Id",
                keyValue: 3,
                column: "dificultadPregunta",
                value: 0);

            migrationBuilder.UpdateData(
                table: "PREGUNTAS",
                keyColumn: "Id",
                keyValue: 4,
                column: "dificultadPregunta",
                value: 0);

            migrationBuilder.UpdateData(
                table: "PREGUNTAS",
                keyColumn: "Id",
                keyValue: 5,
                column: "dificultadPregunta",
                value: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIOS_SUBTEMAS_SubtemaDesventajaId",
                table: "USUARIOS",
                column: "SubtemaDesventajaId",
                principalTable: "SUBTEMAS",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_USUARIOS_SUBTEMAS_SubtemaDesventajaId",
                table: "USUARIOS");

            migrationBuilder.DropColumn(
                name: "dificultadPregunta",
                table: "PREGUNTAS");

            migrationBuilder.RenameColumn(
                name: "SubtemaDesventajaId",
                table: "USUARIOS",
                newName: "SubtemaId");

            migrationBuilder.RenameIndex(
                name: "IX_USUARIOS_SubtemaDesventajaId",
                table: "USUARIOS",
                newName: "IX_USUARIOS_SubtemaId");

            migrationBuilder.AddColumn<int>(
                name: "SubtemaDesentajaId",
                table: "USUARIOS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "USUARIOS",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubtemaDesentajaId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "USUARIOS",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubtemaDesentajaId",
                value: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIOS_SUBTEMAS_SubtemaId",
                table: "USUARIOS",
                column: "SubtemaId",
                principalTable: "SUBTEMAS",
                principalColumn: "Id");
        }
    }
}
