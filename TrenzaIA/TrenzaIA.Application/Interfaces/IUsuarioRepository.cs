using TrenzaIA.Domain.Entities;

namespace TrenzaIA.Application.Interfaces
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<Usuario?> GetByEmailAsync(string email);
        Task<Usuario?> GetByNameAsync(string name);
    }
}