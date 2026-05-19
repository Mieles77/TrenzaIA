using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class OpcionRepository : BaseRepository<Opcion>, IOpcionRepository
    {
        public OpcionRepository(TrenzaIADbContext context) : base(context)
        {
        }
    }
}