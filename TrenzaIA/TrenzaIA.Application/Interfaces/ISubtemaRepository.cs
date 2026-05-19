using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface ISubtemaRepository : IRepository<Subtema>
    {
        Task<IEnumerable<Subtema>> GetSubtemasByTemaIdAsync(int temaId);
    }
}