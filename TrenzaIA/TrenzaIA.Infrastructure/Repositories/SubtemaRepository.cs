using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class SubtemaRepository : BaseRepository<Subtema>, ISubtemaRepository
    {
        public SubtemaRepository(TrenzaIADbContext context) : base(context)
        {
        }

    }
}