using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Api.Controllers
{
    public class SimulacroController : BaseController<Simulacro, ISimulacroRepository>
    {
        private readonly ISimulacroRepository _repository;
        public SimulacroController(ISimulacroRepository repository) : base(repository)
        {
           _repository = repository; 
        }
    }
}