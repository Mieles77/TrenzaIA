using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Api.Controllers
{
    public class OpcionController : BaseController<Opcion, IOpcionRepository>
    {
        private readonly IOpcionRepository _repository;
        public OpcionController(IOpcionRepository repository) : base(repository)
        {
           _repository = repository; 
        }
    }
}