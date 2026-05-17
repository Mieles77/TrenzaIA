using Microsoft.EntityFrameworkCore;
using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Infrastructure.Persistencia
{
    public class TrenzaIADbContext : DbContext
    {
        public TrenzaIADbContext(DbContextOptions<TrenzaIADbContext> options) : base(options)
        {
        }

        public DbSet<Materia> Materias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Opcional: Configurar el esquema por defecto si tu usuario en Oracle lo requiere.
            // modelBuilder.HasDefaultSchema("MI_ESQUEMA_ORACLE");

            // Configuraciones adicionales de entidades pueden ir aquí
            // Ejemplo:
            // modelBuilder.Entity<Materia>().ToTable("MATERIAS");
            // modelBuilder.Entity<Materia>().Property(m => m.Id).HasColumnName("ID");
        }
    }
}