using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class SimulacroRepository : BaseRepository<Simulacro>, ISimulacroRepository
    {
        public SimulacroRepository(TrenzaIADbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Simulacro>> GetSimulacrosByUsuarioIdAsync(int usuarioId)
        {
            return await _context.Simulacros
                .Where(s => s.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<float> GetPuntajeTotalBySimulacroIdAsync(int simulacroId)
        {
            var respuestasEstudiantes = await _context.Simulacros
                .Where(re => re.Id == simulacroId)
                .Include(re => re.puntaje)
                .ToListAsync();

            return respuestasEstudiantes.Sum(re => re.puntaje);
        }
    }
}