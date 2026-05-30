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
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CARRERAS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MATERIAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    CarreraId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MATERIAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MATERIAS_CARRERAS_CarreraId",
                        column: x => x.CarreraId,
                        principalTable: "CARRERAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SUBTEMAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    MateriaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SUBTEMAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SUBTEMAS_MATERIAS_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "MATERIAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PREGUNTAS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    SubtemaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Enunciado = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: false),
                    justificacion = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    dificultadPregunta = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Nombre = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PREGUNTAS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PREGUNTAS_SUBTEMAS_SubtemaId",
                        column: x => x.SubtemaId,
                        principalTable: "SUBTEMAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USUARIOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    CorreoElectronico = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    Contraseña = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    CarreraId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SubtemaDesventajaId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_USUARIOS_CARRERAS_CarreraId",
                        column: x => x.CarreraId,
                        principalTable: "CARRERAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_USUARIOS_SUBTEMAS_SubtemaDesventajaId",
                        column: x => x.SubtemaDesventajaId,
                        principalTable: "SUBTEMAS",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OPCIONES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Texto = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    EsCorrecta = table.Column<bool>(type: "NUMBER(1)", nullable: false),
                    PreguntaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OPCIONES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OPCIONES_PREGUNTAS_PreguntaId",
                        column: x => x.PreguntaId,
                        principalTable: "PREGUNTAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SIMULACROS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nombre = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    UsuarioId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MateriaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    puntaje = table.Column<float>(type: "BINARY_FLOAT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SIMULACROS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SIMULACROS_MATERIAS_MateriaId",
                        column: x => x.MateriaId,
                        principalTable: "MATERIAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SIMULACROS_USUARIOS_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "USUARIOS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RESPUESTAS_ESTUDIANTES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PreguntaId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    OpcionId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    UsuarioId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    tiempoSegundos = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SimulacroId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RESPUESTAS_ESTUDIANTES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_OPCIONES_OpcionId",
                        column: x => x.OpcionId,
                        principalTable: "OPCIONES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_PREGUNTAS_PreguntaId",
                        column: x => x.PreguntaId,
                        principalTable: "PREGUNTAS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_SIMULACROS_SimulacroId",
                        column: x => x.SimulacroId,
                        principalTable: "SIMULACROS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RESPUESTAS_ESTUDIANTES_USUARIOS_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "USUARIOS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MATERIAS",
                columns: new[] { "Id", "CarreraId", "CreatedAt", "Nombre", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 0, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Inteligencia Artificial", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 0, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Programación en C#", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 0, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Bases de Datos Oracle", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "USUARIOS",
                columns: new[] { "Id", "CarreraId", "Contraseña", "CorreoElectronico", "CreatedAt", "Nombre", "SubtemaDesventajaId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 0, "password123", "carlos.mieles@trenzaia.com", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Carlos Mieles", null, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 0, "secure456", "ana.gomez@trenzaia.com", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Ana Gomez", null, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "SIMULACROS",
                columns: new[] { "Id", "CreatedAt", "MateriaId", "Nombre", "UpdatedAt", "UsuarioId", "puntaje" },
                values: new object[] { 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Simulacro de Inteligencia Artificial - Mayo 2026", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, 0f });

            migrationBuilder.InsertData(
                table: "SUBTEMAS",
                columns: new[] { "Id", "CreatedAt", "MateriaId", "Nombre", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Redes Neuronales", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Procesamiento del Lenguaje Natural (PLN)", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Entity Framework Core", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Delegados y Eventos", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Procedimientos Almacenados y Triggers", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "PREGUNTAS",
                columns: new[] { "Id", "CreatedAt", "Enunciado", "Nombre", "SubtemaId", "UpdatedAt", "dificultadPregunta", "justificacion" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "¿Cuál es el propósito principal de una función de activación en una red neuronal artificial?", "Función de activación", 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 0, "La función de activación introduce no linealidad en la red, lo que permite aprender relaciones complejas entre los datos de entrada y salida." },
                    { 2, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "¿Qué proceso consiste en dividir un texto continuo en unidades individuales más pequeñas como palabras o subpalabras?", "Tokenización", 2, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 0, "La tokenización es el paso fundamental en PLN donde el texto se segmenta en tokens." },
                    { 3, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "¿Qué método de carga se utiliza en EF Core al emplear el método Include para traer entidades relacionadas de inmediato?", "Carga diferida vs Carga ansiosa", 3, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 0, "El método Include realiza una Carga Ansiosa (Eager Loading) para traer los datos relacionados en la misma consulta SQL." },
                    { 4, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "¿Qué firma de delegado representa una función que acepta dos parámetros enteros y retorna un booleano?", "Delegado Func", 4, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Func<int, int, bool> representa un delegado que recibe dos enteros y devuelve un valor booleano." },
                    { 5, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), "¿Qué tipo de trigger en Oracle se ejecuta para cada fila afectada por una instrucción DML?", "Triggers Oracle", 5, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 0, "Un trigger con la cláusula FOR EACH ROW es un trigger de fila (Row-level trigger) que se ejecuta por cada fila afectada." }
                });

            migrationBuilder.InsertData(
                table: "OPCIONES",
                columns: new[] { "Id", "CreatedAt", "EsCorrecta", "PreguntaId", "Texto", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), true, 1, "Introducir no linealidades en el modelo", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 1, "Normalizar los pesos a cero", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 1, "Reducir la dimensión de los datos", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 1, "Acelerar únicamente el entrenamiento por lotes", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 2, "Lematización", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), true, 2, "Tokenización", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 2, "Stemming", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 2, "Parsing sintáctico", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 3, "Carga Diferida (Lazy Loading)", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), true, 3, "Carga Ansiosa (Eager Loading)", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 3, "Carga Explícita (Explicit Loading)", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 3, "Carga bajo demanda", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 4, "Action<int, int>", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 4, "Predicate<int, int>", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), true, 4, "Func<int, int, bool>", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 4, "Func<bool, int, int>", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 17, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 5, "Trigger a nivel de instrucción (Statement-level)", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 18, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), true, 5, "Trigger de fila (Row-level trigger) con FOR EACH ROW", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 5, "Trigger de base de datos (Database-level)", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 20, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), false, 5, "Trigger de esquema (Schema-level)", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "RESPUESTAS_ESTUDIANTES",
                columns: new[] { "Id", "CreatedAt", "OpcionId", "PreguntaId", "SimulacroId", "UpdatedAt", "UsuarioId", "tiempoSegundos" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, 1, 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, 15 },
                    { 2, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 9, 3, 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, 25 },
                    { 3, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 1, 1, 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 2, 12 },
                    { 4, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 6, 2, 1, new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Utc), 2, 8 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MATERIAS_CarreraId",
                table: "MATERIAS",
                column: "CarreraId");

            migrationBuilder.CreateIndex(
                name: "IX_OPCIONES_PreguntaId",
                table: "OPCIONES",
                column: "PreguntaId");

            migrationBuilder.CreateIndex(
                name: "IX_PREGUNTAS_SubtemaId",
                table: "PREGUNTAS",
                column: "SubtemaId");

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_OpcionId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "OpcionId");

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_PreguntaId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "PreguntaId");

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_SimulacroId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "SimulacroId");

            migrationBuilder.CreateIndex(
                name: "IX_RESPUESTAS_ESTUDIANTES_UsuarioId",
                table: "RESPUESTAS_ESTUDIANTES",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_SIMULACROS_MateriaId",
                table: "SIMULACROS",
                column: "MateriaId");

            migrationBuilder.CreateIndex(
                name: "IX_SIMULACROS_UsuarioId",
                table: "SIMULACROS",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_SUBTEMAS_MateriaId",
                table: "SUBTEMAS",
                column: "MateriaId");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_CarreraId",
                table: "USUARIOS",
                column: "CarreraId");

            migrationBuilder.CreateIndex(
                name: "IX_USUARIOS_SubtemaDesventajaId",
                table: "USUARIOS",
                column: "SubtemaDesventajaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RESPUESTAS_ESTUDIANTES");

            migrationBuilder.DropTable(
                name: "OPCIONES");

            migrationBuilder.DropTable(
                name: "SIMULACROS");

            migrationBuilder.DropTable(
                name: "PREGUNTAS");

            migrationBuilder.DropTable(
                name: "USUARIOS");

            migrationBuilder.DropTable(
                name: "SUBTEMAS");

            migrationBuilder.DropTable(
                name: "MATERIAS");

            migrationBuilder.DropTable(
                name: "CARRERAS");
        }
    }
}
