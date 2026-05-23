using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TrenzaIA.Api.Controllers
{
    public class UsuarioController : BaseController<Usuario, IUsuarioRepository>
    {
        private readonly IUsuarioRepository _repository;
        public UsuarioController(IUsuarioRepository repository) : base(repository)
        {
           _repository = repository; 
        }

        [HttpPost("login")]
        public override async Task<IActionResult> Create([FromBody] Usuario entity)
        {
            if (entity == null) return BadRequest();

            if(!string.IsNullOrEmpty(entity.Contraseña))
            {
                entity.Contraseña = BCrypt.Net.BCrypt.HashPassword(entity.Contraseña);
            }

            return await base.Create(entity);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] Usuario entity)
        {
            if (entity == null) return BadRequest();

            if (!string.IsNullOrEmpty(entity.Contraseña))
            {
                bool isAlreadyHashed = entity.Contraseña.StartsWith("$2a$") ||
                                       entity.Contraseña.StartsWith("$2b$") ||
                                       entity.Contraseña.StartsWith("$2x$") ||
                                       entity.Contraseña.StartsWith("$2y$");
                if (!isAlreadyHashed)
                    entity.Contraseña = BCrypt.Net.BCrypt.HashPassword(entity.Contraseña);
            }
            else
            {
                var existing = await _repository.GetByIdAsync(id);
                entity.Contraseña = existing.Contraseña;
            }

            return await base.Update(id, entity);
        }
    }
}