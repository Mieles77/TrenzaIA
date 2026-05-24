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
    }
}