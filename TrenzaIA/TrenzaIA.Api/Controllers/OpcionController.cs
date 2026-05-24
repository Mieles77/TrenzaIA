using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TrenzaIA.Api.Controllers
{
    public class OpcionController : BaseController<Opcion, IOpcionRepository>
    {
        private readonly IOpcionRepository _repository;
        public OpcionController(IOpcionRepository repository) : base(repository)
        {
           _repository = repository; 
        }

        [HttpGet]
        [Route("pregunta/{preguntaId}")]
        public async Task<IActionResult> GetByPreguntaId(int preguntaId)
        {
            var opciones = await _repository.GetByPreguntaIdAsync(preguntaId);
            if (opciones == null || !opciones.Any())
            {
                return NotFound();
            }
            return Ok(opciones);
        }
    }
}