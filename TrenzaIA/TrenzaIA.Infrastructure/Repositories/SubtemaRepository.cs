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

        public async Task<Materia> GetMateriaBySubtemaIdAsync(int subtemaId)
        {
            var subtema = await _context.Subtemas.Include(s => s.Materia).FirstOrDefaultAsync(s => s.Id == subtemaId);
            return subtema?.Materia;
        }
    }
}