using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TrenzaIA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InicialSaberProEstructural : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CARRERAS",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(
                        type: "NVARCHAR2(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CARRERAS", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "MATERIAS",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(
                        type: "NVARCHAR2(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    CarreraId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MATERIAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MATERIAS_CARRERAS_CarreraId",
                        column: x => x.CarreraId,
                        principalTable: "CARRERAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SUBTEMAS",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(
                        type: "NVARCHAR2(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    MateriaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBTEMAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SUBTEMAS_MATERIAS_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "MATERIAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PREGUNTAS",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    SubtemaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Enunciado = table.Column<string>(
                        type: "NVARCHAR2(1000)",
                        maxLength: 1000,
                        nullable: false
                    ),
                    justificacion = table.Column<string>(
                        type: "NVARCHAR2(1000)",
                        maxLength: 1000,
                        nullable: true
                    ),
                    dificultadPregunta = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Nombre = table.Column<string>(
                        type: "NVARCHAR2(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PREGUNTAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PREGUNTAS_SUBTEMAS_SubtemaId",
                        column: x => x.SubtemaId,
                        principalTable: "SUBTEMAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "USUARIOS",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(
                        type: "NVARCHAR2(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    CorreoElectronico = table.Column<string>(
                        type: "NVARCHAR2(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    Contraseña = table.Column<string>(
                        type: "NVARCHAR2(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    CarreraId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SubtemaDesventajaId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_USUARIOS_CARRERAS_CarreraId",
                        column: x => x.CarreraId,
                        principalTable: "CARRERAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_USUARIOS_SUBTEMAS_SubtemaDesventajaId",
                        column: x => x.SubtemaDesventajaId,
                        principalTable: "SUBTEMAS",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OPCIONES",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Texto = table.Column<string>(
                        type: "NVARCHAR2(500)",
                        maxLength: 500,
                        nullable: false
                    ),
                    EsCorrecta = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    PreguntaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPCIONES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OPCIONES_PREGUNTAS_PreguntaId",
                        column: x => x.PreguntaId,
                        principalTable: "PREGUNTAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SIMULACROS",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(
                        type: "NVARCHAR2(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    UsuarioId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MateriaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    puntaje = table.Column<float>(type: "BINARY_FLOAT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SIMULACROS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SIMULACROS_MATERIAS_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "MATERIAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_SIMULACROS_USUARIOS_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "USUARIOS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "RESPUESTAS_ESTUDIANTES",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PreguntaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    OpcionId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UsuarioId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    tiempoSegundos = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SimulacroId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RESPUESTAS_ESTUDIANTES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_OPCIONES_OpcionId",
                        column: x => x.OpcionId,
                        principalTable: "OPCIONES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_PREGUNTAS_PreguntaId",
                        column: x => x.PreguntaId,
                        principalTable: "PREGUNTAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_SIMULACROS_SimulacroId",
                        column: x => x.SimulacroId,
                        principalTable: "SIMULACROS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_USUARIOS_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "USUARIOS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_MATERIAS_CarreraId",
                table: "MATERIAS",
                column: "CarreraId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OPCIONES_PreguntaId",
                table: "OPCIONES",
                column: "PreguntaId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PREGUNTAS_SubtemaId",
                table: "PREGUNTAS",
                column: "SubtemaId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_OpcionId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "OpcionId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_PreguntaId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "PreguntaId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_SimulacroId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "SimulacroId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_UsuarioId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "UsuarioId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SIMULACROS_MateriaId",
                table: "SIMULACROS",
                column: "MateriaId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SIMULACROS_UsuarioId",
                table: "SIMULACROS",
                column: "UsuarioId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SUBTEMAS_MateriaId",
                table: "SUBTEMAS",
                column: "MateriaId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_CarreraId",
                table: "USUARIOS",
                column: "CarreraId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_SubtemaDesventajaId",
                table: "USUARIOS",
                column: "SubtemaDesventajaId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "RESPUESTAS_ESTUDIANTES");

            migrationBuilder.DropTable(name: "OPCIONES");

            migrationBuilder.DropTable(name: "SIMULACROS");

            migrationBuilder.DropTable(name: "PREGUNTAS");

            migrationBuilder.DropTable(name: "USUARIOS");

            migrationBuilder.DropTable(name: "SUBTEMAS");

            migrationBuilder.DropTable(name: "MATERIAS");

            migrationBuilder.DropTable(name: "CARRERAS");
        }
    }
}
