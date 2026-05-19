using TrenzaIA.Domain.Entities;
using TrenzaIA.Infrastructure.Persistencia;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class MateriaRepository : BaseRepository<Materia>, IMateriaRepository
    {
        public MateriaRepository(TrenzaIADbContext context) : base(context)
        {            
        }
    }
}