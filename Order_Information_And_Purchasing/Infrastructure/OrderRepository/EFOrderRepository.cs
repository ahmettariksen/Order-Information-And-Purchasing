using Microsoft.EntityFrameworkCore;
using Order_Information_And_Purchasing.Infrastructure.GenericRepository;
using Order_Information_And_Purchasing.Infrastructure.Persistence.Context;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.OrderRepository
{
    public class EFOrderRepository : EFGenericRepository<Order>, IOrderRepository
    {
        //  EFGenericRepository<Order> bu class içerinde ctor olduğu için bu classda da ctor tanımlamalıyız yoksa uyarı verir
        public EFOrderRepository(OrderDataSystem context) : base(context)
        {

        }
        public IQueryable<Order> GetAllOrdersWithDetails()
        {
            return _dbSet.Include(x => x.Customer)
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Products)
                .AsNoTracking();
        }

        public async Task<Order?> GetOrderWithDetailByIdAsync(Guid id)
        {
            return await _dbSet.Include(x => x.Customer)
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Products)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public IQueryable<Order> GetPagedOrdersWithDetails(int numberPage, int pageSize)
        {
            return _dbSet.Include(x => x.Customer)
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Products)
                .OrderByDescending(x => x.CreatedAt)
                .Skip((numberPage - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking();
        }

        public void SoftDelete(Order order)
        {
            order.UpdatedAt = DateTime.UtcNow;
            order.IsDeleted = true;
            _dbSet.Update(order);
        }

        public void UpdateOrder(Order order)
        {
            order.UpdatedAt = DateTime.UtcNow;
            _dbSet.Update(order);
        }
    }
}
