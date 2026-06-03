using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TrenzaIA.Api.Controllers
{
    public class PreguntaController : BaseController<Pregunta, IPreguntaRepository>
    {
        private readonly IPreguntaRepository _repository;
        public PreguntaController(IPreguntaRepository repository) : base(repository)
        {
           _repository = repository; 
        }

        [HttpGet]
        [Route("subtema/{subtemaId}")]
        public async Task<IActionResult> GetBySubtemaId(int subtemaId)
        {
            var preguntas = await _repository.GetBySubtemaIdAsync(subtemaId);
            if (preguntas == null || !preguntas.Any())
            {
                return NotFound();
            }
            return Ok(preguntas);
        }

        [HttpGet]
        [Route("materia/{materiaId}/random/{n}")]
        public async Task<IActionResult> GetByMateriaId(int materiaId, int n)
        {
            var preguntas = await _repository.GetByMateriaIdAsync(materiaId, n);
            if (preguntas == null || !preguntas.Any())
            {
                return NotFound();
            }
            return Ok(preguntas);
        }

        [HttpGet]
        [Route("random/{n}")]
        public async Task<IActionResult> GetRandomByN(int n)
        {
            var preguntas = await _repository.GetRandomByN(n);
            if (preguntas == null || !preguntas.Any())
            {
                return NotFound();
            }
            return Ok(preguntas);
        }

        [HttpGet]
        [Route("subtema/{id}/random/{n}")]
        public async Task<IActionResult> GetRandomBySubtemaId(int subtemaId, int n)
        {
            var preguntas = await _repository.GetRandomBySubtemaId(subtemaId, n);
            if(preguntas == null || !preguntas.Any())
            {
                return NotFound();
            }
            return Ok(preguntas);
        }
    }
}