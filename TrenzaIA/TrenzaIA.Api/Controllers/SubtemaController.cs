using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;

namespace TrenzaIA.Api.Controllers
{
    public class SubtemaController : BaseController<Subtema, ISubtemaRepository>
    {
        private readonly ISubtemaRepository _repository;
        public SubtemaController(ISubtemaRepository repository) : base(repository)
        {
           _repository = repository; 
        }
    }
}