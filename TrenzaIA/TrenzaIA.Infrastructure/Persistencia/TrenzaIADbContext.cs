using Microsoft.EntityFrameworkCore;
using TrenzaIA.Domain.Entities;
using System;

namespace TrenzaIA.Infrastructure.Persistencia
{
    public class TrenzaIADbContext : DbContext
    {
        public TrenzaIADbContext(DbContextOptions<TrenzaIADbContext> options) : base(options)
        {
        }

        public DbSet<Materia> Materias { get; set; }
        public DbSet<Subtema> Subtemas { get; set; }
        public DbSet<Pregunta> Preguntas { get; set; }
        public DbSet<Opcion> Opciones { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<RespuestaEstudiante> RespuestasEstudiantes { get; set; }
        public DbSet<Simulacro> Simulacros { get; set; }
        public DbSet<Carrera> Carreras {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Configuración de Esquema y Mapeo de Tablas a Mayúsculas para Oracle ───────────────────
            modelBuilder.Entity<Carrera>(entity =>
            {
                entity.ToTable("CARRERAS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            });
            
            modelBuilder.Entity<Materia>(entity =>
            {
                entity.ToTable("MATERIAS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
                entity.HasOne(m => m.Carrera)
                      .WithMany()
                      .HasForeignKey(m => m.CarreraId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Subtema>(entity =>
            {
                entity.ToTable("SUBTEMAS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);

                entity.HasOne(s => s.Materia)
                      .WithMany()
                      .HasForeignKey(s => s.MateriaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Pregunta>(entity =>
            {
                entity.ToTable("PREGUNTAS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Enunciado).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.justificacion).HasMaxLength(1000);

                entity.HasOne(p => p.Subtema)
                      .WithMany()
                      .HasForeignKey(p => p.SubtemaId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.dificultadPregunta).IsRequired();
            });

            modelBuilder.Entity<Opcion>(entity =>
            {
                entity.ToTable("OPCIONES");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Texto).IsRequired().HasMaxLength(500);
                entity.Property(e => e.EsCorrecta).HasColumnType("NUMBER(1)"); // Compatible con Oracle 18c (las booleanas nativas son de 23c en adelante)

                entity.HasOne(o => o.Pregunta)
                      .WithMany()
                      .HasForeignKey(o => o.PreguntaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("USUARIOS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
                entity.Property(e => e.CorreoElectronico).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Contraseña).IsRequired().HasMaxLength(255);
                entity.HasOne(c => c.Carrera)
                      .WithMany()
                      .HasForeignKey(c => c.CarreraId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RespuestaEstudiante>(entity =>
            {
                entity.ToTable("RESPUESTAS_ESTUDIANTES");
                entity.HasKey(e => e.Id);

                // Configurar relaciones con DeleteBehavior.Restrict para evitar ciclos de eliminación en cascada en Oracle
                entity.HasOne(r => r.Pregunta)
                      .WithMany()
                      .HasForeignKey(r => r.PreguntaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Opcion)
                      .WithMany()
                      .HasForeignKey(r => r.OpcionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Usuario)
                      .WithMany()
                      .HasForeignKey(r => r.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Simulacro>(entity =>
            {
                entity.ToTable("SIMULACROS");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);

                entity.HasOne(s => s.Usuario)
                      .WithMany()
                      .HasForeignKey(s => s.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.Materia)
                      .WithMany()
                      .HasForeignKey(s => s.MateriaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            // ── DATOS DE PRUEBA (SEEDING) ──────────────────────────────────────────────────────────

            var seedDate = new DateTime(2026, 5, 17, 0, 0, 0, DateTimeKind.Utc);

            // 1. Materias
            modelBuilder.Entity<Materia>().HasData(
                new Materia { Id = 1, Nombre = "Inteligencia Artificial", CreatedAt = seedDate, UpdatedAt = seedDate },
                new Materia { Id = 2, Nombre = "Programación en C#", CreatedAt = seedDate, UpdatedAt = seedDate },
                new Materia { Id = 3, Nombre = "Bases de Datos Oracle", CreatedAt = seedDate, UpdatedAt = seedDate }
            );

            // 2. Subtemas
            modelBuilder.Entity<Subtema>().HasData(
                new Subtema { Id = 1, Nombre = "Redes Neuronales", MateriaId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Subtema { Id = 2, Nombre = "Procesamiento del Lenguaje Natural (PLN)", MateriaId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Subtema { Id = 3, Nombre = "Entity Framework Core", MateriaId = 2, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Subtema { Id = 4, Nombre = "Delegados y Eventos", MateriaId = 2, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Subtema { Id = 5, Nombre = "Procedimientos Almacenados y Triggers", MateriaId = 3, CreatedAt = seedDate, UpdatedAt = seedDate }
            );

            // 3. Preguntas
            modelBuilder.Entity<Pregunta>().HasData(
                new Pregunta
                {
                    Id = 1,
                    SubtemaId = 1,
                    Nombre = "Función de activación",
                    Enunciado = "¿Cuál es el propósito principal de una función de activación en una red neuronal artificial?",
                    justificacion = "La función de activación introduce no linealidad en la red, lo que permite aprender relaciones complejas entre los datos de entrada y salida.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Pregunta
                {
                    Id = 2,
                    SubtemaId = 2,
                    Nombre = "Tokenización",
                    Enunciado = "¿Qué proceso consiste en dividir un texto continuo en unidades individuales más pequeñas como palabras o subpalabras?",
                    justificacion = "La tokenización es el paso fundamental en PLN donde el texto se segmenta en tokens.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Pregunta
                {
                    Id = 3,
                    SubtemaId = 3,
                    Nombre = "Carga diferida vs Carga ansiosa",
                    Enunciado = "¿Qué método de carga se utiliza en EF Core al emplear el método Include para traer entidades relacionadas de inmediato?",
                    justificacion = "El método Include realiza una Carga Ansiosa (Eager Loading) para traer los datos relacionados en la misma consulta SQL.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Pregunta
                {
                    Id = 4,
                    SubtemaId = 4,
                    Nombre = "Delegado Func",
                    Enunciado = "¿Qué firma de delegado representa una función que acepta dos parámetros enteros y retorna un booleano?",
                    justificacion = "Func<int, int, bool> representa un delegado que recibe dos enteros y devuelve un valor booleano.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new Pregunta
                {
                    Id = 5,
                    SubtemaId = 5,
                    Nombre = "Triggers Oracle",
                    Enunciado = "¿Qué tipo de trigger en Oracle se ejecuta para cada fila afectada por una instrucción DML?",
                    justificacion = "Un trigger con la cláusula FOR EACH ROW es un trigger de fila (Row-level trigger) que se ejecuta por cada fila afectada.",
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );

            // 4. Opciones (Usando objetos anónimos con 1 y 0 para asegurar compatibilidad de tipos con Oracle 18c en la siembra)
            modelBuilder.Entity<Opcion>().HasData(
                // Pregunta 1
                new { Id = 1, PreguntaId = 1, Texto = "Introducir no linealidades en el modelo", EsCorrecta = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 2, PreguntaId = 1, Texto = "Normalizar los pesos a cero", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 3, PreguntaId = 1, Texto = "Reducir la dimensión de los datos", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 4, PreguntaId = 1, Texto = "Acelerar únicamente el entrenamiento por lotes", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },

                // Pregunta 2
                new { Id = 5, PreguntaId = 2, Texto = "Lematización", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 6, PreguntaId = 2, Texto = "Tokenización", EsCorrecta = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 7, PreguntaId = 2, Texto = "Stemming", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 8, PreguntaId = 2, Texto = "Parsing sintáctico", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },

                // Pregunta 3
                new { Id = 9, PreguntaId = 3, Texto = "Carga Diferida (Lazy Loading)", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 10, PreguntaId = 3, Texto = "Carga Ansiosa (Eager Loading)", EsCorrecta = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 11, PreguntaId = 3, Texto = "Carga Explícita (Explicit Loading)", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 12, PreguntaId = 3, Texto = "Carga bajo demanda", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },

                // Pregunta 4
                new { Id = 13, PreguntaId = 4, Texto = "Action<int, int>", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 14, PreguntaId = 4, Texto = "Predicate<int, int>", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 15, PreguntaId = 4, Texto = "Func<int, int, bool>", EsCorrecta = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 16, PreguntaId = 4, Texto = "Func<bool, int, int>", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },

                // Pregunta 5
                new { Id = 17, PreguntaId = 5, Texto = "Trigger a nivel de instrucción (Statement-level)", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 18, PreguntaId = 5, Texto = "Trigger de fila (Row-level trigger) con FOR EACH ROW", EsCorrecta = true, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 19, PreguntaId = 5, Texto = "Trigger de base de datos (Database-level)", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate },
                new { Id = 20, PreguntaId = 5, Texto = "Trigger de esquema (Schema-level)", EsCorrecta = false, CreatedAt = seedDate, UpdatedAt = seedDate }
            );

            // 5. Usuarios
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, Nombre = "Carlos Mieles", CorreoElectronico = "carlos.mieles@trenzaia.com", Contraseña = "password123", CreatedAt = seedDate, UpdatedAt = seedDate },
                new Usuario { Id = 2, Nombre = "Ana Gomez", CorreoElectronico = "ana.gomez@trenzaia.com", Contraseña = "secure456", CreatedAt = seedDate, UpdatedAt = seedDate }
            );

            modelBuilder.Entity<Simulacro>().HasData(
                new Simulacro { Id = 1, Nombre = "Simulacro de Inteligencia Artificial - Mayo 2026", UsuarioId = 1, MateriaId = 1, CreatedAt = seedDate, UpdatedAt = seedDate }
            );

            // 6. RespuestaEstudiante
            modelBuilder.Entity<RespuestaEstudiante>().HasData(
                new RespuestaEstudiante { Id = 1, PreguntaId = 1, OpcionId = 1, UsuarioId = 1, tiempoSegundos = 15, SimulacroId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new RespuestaEstudiante { Id = 2, PreguntaId = 3, OpcionId = 9, UsuarioId = 1, tiempoSegundos = 25, SimulacroId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new RespuestaEstudiante { Id = 3, PreguntaId = 1, OpcionId = 1, UsuarioId = 2, tiempoSegundos = 12, SimulacroId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new RespuestaEstudiante { Id = 4, PreguntaId = 2, OpcionId = 6, UsuarioId = 2, tiempoSegundos = 8, SimulacroId = 1, CreatedAt = seedDate, UpdatedAt = seedDate }
            );
        }
    }
}