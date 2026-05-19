using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface ISimulacroRepository : IRepository<Simulacro>
    {
        Task<IEnumerable<Simulacro>> GetSimulacrosByUsuarioIdAsync(int usuarioId);
        Task<float> GetPuntajeTotalBySimulacroIdAsync(int simulacroId);
    }
}