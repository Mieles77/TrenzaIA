using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface IPreguntaRepository : IRepository<Pregunta>
    {
        Task<IEnumerable<Pregunta>> GetBySubtemaIdAsync(int subtemaId);
        Task<IEnumerable<Pregunta>> GetByMateriaIdAsync(int materiaId, int n);
        Task<IEnumerable<Pregunta>> GetRandomByN(int n);
        Task<IEnumerable<Pregunta>> GetRandomBySubtemaId(int subtemaId, int n);
    }
}