using Microsoft.EntityFrameworkCore;
using TrenzaIA.Application.Interfaces;
using TrenzaIA.Infrastructure.Persistencia;

namespace TrenzaIA.Infrastructure.Repositories
{
    public class BaseRepository<T> where T : class, IRepository<T>
    {
        protected readonly TrenzaIADbContext _context;

        public BaseRepository(TrenzaIADbContext context)
        {
            _context = context;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return;
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task CreateAsync(T entity)
        {
            await AddAsync(entity);
        }
    }
}