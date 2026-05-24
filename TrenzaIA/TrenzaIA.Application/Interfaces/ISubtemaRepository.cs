using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface ISubtemaRepository : IRepository<Subtema>
    {
        Task<IEnumerable<Subtema>> GetSubtemasByMateriaIdAsync(int materiaId);
        Task<Materia> GetMateriaBySubtemaIdAsync(int subtemaId);
    }
}