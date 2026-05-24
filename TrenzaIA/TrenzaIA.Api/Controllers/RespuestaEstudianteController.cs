using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TrenzaIA.Api.Controllers
{
    public class RespuestaEstudianteController : BaseController<RespuestaEstudiante, IRespuestaEstudianteRepository>
    {
        private readonly IRespuestaEstudianteRepository _repository;
        public RespuestaEstudianteController(IRespuestaEstudianteRepository repository) : base(repository)
        {
           _repository = repository; 
        }

        [HttpGet]
        [Route("simulacro/{simulacroId}")]
        public async Task<IActionResult> GetBySimulacroId(int simulacroId)
        {
            var respuestas = await _repository.GetRespuestaBySimulacroIdAsync(simulacroId);
            if (respuestas == null || !respuestas.Any())
            {
                return NotFound();
            }
            return Ok(respuestas);
        }

        [HttpGet]
        [Route("pregunta/{preguntaId}/usuario/{usuarioId}")]
        public async Task<IActionResult> GetByPreguntaIdAndUsuarioId(int preguntaId, int usuarioId)
        {
            var respuesta = await _repository.GetRespuestaByPreguntaByPreguntaIdAndUsuarioIdAsync(preguntaId, usuarioId);
            if (respuesta == null)
            {
                return NotFound();
            }
            return Ok(respuesta);
        }
    }
}