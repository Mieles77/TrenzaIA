using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Api.Controllers
{
    public class PreguntaController : BaseController<Pregunta, IPreguntaRepository>
    {
        private readonly IPreguntaRepository _repository;
        public PreguntaController(IPreguntaRepository repository) : base(repository)
        {
           _repository = repository; 
        }
    }
}