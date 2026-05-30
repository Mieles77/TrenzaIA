using TrenzaIA.Domain.Entities;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class UsuarioRepository : BaseRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(TrenzaIADbContext context) : base(context)
        {
        }

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.CorreoElectronico == email);
        }

        public async Task<Usuario?> GetByNameAsync(string name)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Nombre == name);
        }

        public async Task<IEnumerable<Usuario>> GetByCarreraAsync(int carreraId)
        {
            return await _context.Usuarios
            .Where(u => u.CarreraId == carreraId)
            .ToListAsync();
        }
        
    }
}