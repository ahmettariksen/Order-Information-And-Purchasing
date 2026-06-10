using Order_Information_And_Purchasing.Infrastructure.GenericRepository;
using Order_Information_And_Purchasing.Infrastructure.OrderRepository;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.UnitOfWork
{
    public interface IUnitOfWork:IDisposable
    {
        // Bu class bizim takım çantamız GenericRepositorylermizi buradan yönetiyoruz
        // Yarın öbürgün EF yerine başka bir ORM aracı kullanırsak mesela DAPPER gibi uygulama patlar ancak UnitOfWork' de Interface yazarsak iş kuralımız zaten aynı sadece EF katmanını değiştirip yola devam edebiliriz.
        IGenericRepository<Customer> CustomerUOW {  get; }
        IGenericRepository<Product> ProductUOW { get; }
        IOrderRepository OrderUOW {  get; }

        Task<int> SaveChangesAsync();
    }
}
