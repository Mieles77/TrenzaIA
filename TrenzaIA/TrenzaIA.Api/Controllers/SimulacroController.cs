using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TrenzaIA.Api.Controllers
{
    public class SimulacroController : BaseController<Simulacro, ISimulacroRepository>
    {
        private readonly ISimulacroRepository _repository;
        public SimulacroController(ISimulacroRepository repository) : base(repository)
        {
           _repository = repository; 
        }

        [HttpGet]
        [Route("usuario/{id}")]
        public async Task<IActionResult> GetSimulacroByUsuarioIdAsync (int id)
        {
            var simulacro = await _repository.GetSimulacrosByUsuarioIdAsync(id);

            if (simulacro == null || !simulacro.Any())
            {
                return NotFound();
            }

            return Ok(simulacro);
        }
    }
}