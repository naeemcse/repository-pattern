
using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _dbcontext;
        private readonly DbSet<T> _dbSet;

        public Repository( ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
            _dbSet = dbcontext.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
           await _dbSet.AddAsync(entity);
            await _dbcontext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
           var prevData = await GetByIdAsync(id);
            if (prevData != null)
            {
                _dbcontext.Remove(prevData);
                await _dbcontext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {

           return  await _dbSet.ToListAsync();

        }

        public async Task<T> GetByIdAsync(int id)=> await _dbSet.FindAsync(id);
        

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _dbcontext.SaveChangesAsync();
        }
    }
}
