using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Api.Controllers
{
    public class RespuestaEstudianteController : BaseController<RespuestaEstudiante, IRespuestaEstudianteRepository>
    {
        private readonly IRespuestaEstudianteRepository _repository;
        public RespuestaEstudianteController(IRespuestaEstudianteRepository repository) : base(repository)
        {
           _repository = repository; 
        }
    }
}