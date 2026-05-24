using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface IOpcionRepository : IRepository<Opcion>
    {
        Task<IEnumerable<Opcion>> GetByPreguntaIdAsync(int preguntaId);
    }
}