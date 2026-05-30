using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class CarreraRepository : BaseRepository<Carrera>, ICarreraRepository
    {
        public CarreraRepository(TrenzaIADbContext context) : base(context)
        {
        }
    }
}