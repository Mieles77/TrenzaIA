using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class RespuestaEstudianteRepository : BaseRepository<RespuestaEstudiante>, IRespuestaEstudianteRepository
    {
        public RespuestaEstudianteRepository(TrenzaIADbContext context) : base(context)
        {
        }

        public async Task<Opcion> GetOpcionByRespuestaEstudianteIdAsync(int respuestaEstudianteId)
        {
            var respuestaEstudiante = await _context.RespuestasEstudiantes
                .Include(re => re.Opcion)
                .FirstOrDefaultAsync(re => re.Id == respuestaEstudianteId);

            return respuestaEstudiante?.Opcion;
        }

        public async Task<IEnumerable<RespuestaEstudiante>> GetRespuestaBySimulacroIdAsync(int simulacroId)
        {
            return await _context.RespuestasEstudiantes.Where(re => re.SimulacroId == simulacroId).ToListAsync();
        }

        public async Task<RespuestaEstudiante> GetRespuestaByPreguntaByPreguntaIdAndUsuarioIdAsync(int preguntaId, int usuarioId)
        {
            return await _context.RespuestasEstudiantes
                .FirstOrDefaultAsync(re => re.PreguntaId == preguntaId && re.UsuarioId == usuarioId);
        }
    }
}