using TrenzaIA.Application.Interfaces;
using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Api.Controllers
{
    public class MateriaController : BaseController<Materia, IMateriaRepository>
    {
        private readonly IMateriaRepository _repository;
        public MateriaController(IMateriaRepository repository) : base(repository)
        {
           _repository = repository; 
        }
    }
}