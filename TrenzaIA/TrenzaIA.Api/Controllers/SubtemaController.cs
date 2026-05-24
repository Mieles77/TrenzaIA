using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TrenzaIA.Api.Controllers
{
    public class SubtemaController : BaseController<Subtema, ISubtemaRepository>
    {
        private readonly ISubtemaRepository _repository;
        public SubtemaController(ISubtemaRepository repository) : base(repository)
        {
           _repository = repository; 
        }

        [HttpGet]
        [Route("{subtemaId}/materia")]
        public async Task<IActionResult> GetMateriaBySubtemaAsync(int subtemaId)
        {
            var materia = await _repository.GetMateriaBySubtemaIdAsync(subtemaId);
            return Ok(materia);
        }
    }
}