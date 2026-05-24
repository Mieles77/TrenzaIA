using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class OpcionRepository : BaseRepository<Opcion>, IOpcionRepository
    {
        public OpcionRepository(TrenzaIADbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Opcion>> GetByPreguntaIdAsync(int preguntaId)
        {
            return await _context.Opciones.Where(o => o.PreguntaId == preguntaId).ToListAsync();
        }
    }
}