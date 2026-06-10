using Order_Information_And_Purchasing.Infrastructure.GenericRepository;
using Order_Information_And_Purchasing.Infrastructure.OrderRepository;
using Order_Information_And_Purchasing.Infrastructure.Persistence.Context;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        protected readonly OrderDataSystem _context;
        public UnitOfWork(OrderDataSystem context)
        {
            _context = context;
            CustomerUOW = new EFGenericRepository<Customer>(context);
            ProductUOW = new EFGenericRepository<Product>(context);
            OrderUOW = new EFOrderRepository(context);
        }
        public IGenericRepository<Customer> CustomerUOW { get; private set; }

        public IGenericRepository<Product> ProductUOW { get; private set; }

        public IOrderRepository OrderUOW { get; private set; }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
