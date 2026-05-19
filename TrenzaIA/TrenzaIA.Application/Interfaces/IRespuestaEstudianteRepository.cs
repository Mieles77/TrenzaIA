using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface IRespuestaEstudianteRepository : IRepository<RespuestaEstudiante>
    {
        Task<Opcion> GetOpcionByRespuestaEstudianteIdAsync(int respuestaEstudianteId);
    }
}
        