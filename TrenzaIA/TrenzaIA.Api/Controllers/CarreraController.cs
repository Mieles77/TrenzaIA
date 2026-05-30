using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Api.Controllers
{
    public class CarreraController : BaseController<Carrera, ICarreraRepository>
    {
        private readonly ICarreraRepository _repository;
        public CarreraController(ICarreraRepository repository) : base(repository)
        {
            _repository = repository;
        }
    }
}