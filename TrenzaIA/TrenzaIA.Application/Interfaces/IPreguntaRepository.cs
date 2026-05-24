using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface IPreguntaRepository : IRepository<Pregunta>
    {
        Task<IEnumerable<Pregunta>> GetBySubtemaIdAsync(int subtemaId);
    }
}