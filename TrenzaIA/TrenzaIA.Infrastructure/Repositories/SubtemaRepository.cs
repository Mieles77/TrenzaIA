using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class SubtemaRepository : BaseRepository<Subtema>, ISubtemaRepository
    {
        public SubtemaRepository(TrenzaIADbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Subtema>> GetSubtemasByMateriaIdAsync(int materiaId)
        {
            return await _context.Subtemas.Where(s => s.MateriaId == materiaId).ToListAsync();
        }
    }
}