using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrenzaIA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ActualizacionSaberProAdaptativo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Carrera",
                table: "USUARIOS",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubtemaDesentajaId",
                table: "USUARIOS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SubtemaId",
                table: "USUARIOS",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "justificacion",
                table: "PREGUNTAS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000);

            migrationBuilder.UpdateData(
                table: "USUARIOS",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Carrera", "SubtemaDesentajaId", "SubtemaId" },
                values: new object[] { null, 0, null });

            migrationBuilder.UpdateData(
                table: "USUARIOS",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Carrera", "SubtemaDesentajaId", "SubtemaId" },
                values: new object[] { null, 0, null });

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_SubtemaId",
                table: "USUARIOS",
                column: "SubtemaId");

            migrationBuilder.AddForeignKey(
                name: "FK_USUARIOS_SUBTEMAS_SubtemaId",
                table: "USUARIOS",
                column: "SubtemaId",
                principalTable: "SUBTEMAS",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_USUARIOS_SUBTEMAS_SubtemaId",
                table: "USUARIOS");

            migrationBuilder.DropIndex(
                name: "IX_USUARIOS_SubtemaId",
                table: "USUARIOS");

            migrationBuilder.DropColumn(
                name: "Carrera",
                table: "USUARIOS");

            migrationBuilder.DropColumn(
                name: "SubtemaDesentajaId",
                table: "USUARIOS");

            migrationBuilder.DropColumn(
                name: "SubtemaId",
                table: "USUARIOS");

            migrationBuilder.AlterColumn<string>(
                name: "justificacion",
                table: "PREGUNTAS",
                type: "NVARCHAR2(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(1000)",
                oldMaxLength: 1000,
                oldNullable: true);
        }
    }
}
