using Microsoft.EntityFrameworkCore;
using Order_Information_And_Purchasing.Infrastructure.Persistence.Context;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.GenericRepository
{
    public class EFGenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly OrderDataSystem _context;
        protected readonly DbSet<T> _dbSet;
        public EFGenericRepository(OrderDataSystem context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity)

          => await _context.AddAsync(entity);


        public void Delete(T entity)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;

            _dbSet.Update(entity);
        }


        public IQueryable<T> GetAll()

           => _dbSet.AsNoTracking();


        public async Task<T?> GetByIdAsync(Guid id)
           // => return görevi görür
           // asnotracking sildik sebebi takip etmediği için sonuç sqle yansımıyordu
           => await _dbSet.FirstOrDefaultAsync(x => x.Id == id);


        public void Update(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;

            _dbSet.Update(entity);
        }
    }
}
