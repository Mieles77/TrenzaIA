using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class PreguntaRepository : BaseRepository<Pregunta>, IPreguntaRepository
    {
        public PreguntaRepository(TrenzaIADbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Pregunta>> GetBySubtemaIdAsync(int subtemaId)
        {
            return await _context.Preguntas.Where(p => p.SubtemaId == subtemaId).ToListAsync();
        }

        public async Task<IEnumerable<Pregunta>> GetByMateriaIdAsync(int materiaId, int n)
        {
            return await _context.Preguntas
                .OrderBy(p => Guid.NewGuid())
                .Include(p => p.Subtema)
                .Where(p => p.Subtema.MateriaId == materiaId)
                .Take(n)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pregunta>> GetRandomByN(int n)
        {
            return await _context.Preguntas.OrderBy(p => Guid.NewGuid()).Take(n).ToListAsync();
        }

        public async Task<IEnumerable<Pregunta>> GetRandomBySubtemaId(int subtemaId, int n)
        {
            return await _context.Preguntas
                .OrderBy(p => Guid.NewGuid())
                .Where(p => p.SubtemaId == subtemaId)
                .Take(n)
                .ToListAsync();
        }
    }
}