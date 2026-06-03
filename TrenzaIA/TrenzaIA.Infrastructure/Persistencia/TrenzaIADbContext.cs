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
                entity.Property(e => e.EsCorrecta).HasColumnType("NUMBER(1)");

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
        }
    }
}