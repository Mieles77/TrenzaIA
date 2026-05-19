using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class PreguntaRepository : BaseRepository<Pregunta>, IPreguntaRepository
    {
        public PreguntaRepository(TrenzaIADbContext context) : base(context)
        {
        }
    }
}