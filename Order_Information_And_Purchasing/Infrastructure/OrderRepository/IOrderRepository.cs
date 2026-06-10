using Order_Information_And_Purchasing.Infrastructure.GenericRepository;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.OrderRepository
{
    //Interface' ler birbirini kalıtım ettiği zaman implement etmeye gerek olmaz. O yüzden uyarı da vermedi.
    public interface IOrderRepository:IGenericRepository<Order>
    {
        IQueryable<Order> GetAllOrdersWithDetails();
        Task<Order?> GetOrderWithDetailByIdAsync(Guid id);
        IQueryable<Order> GetPagedOrdersWithDetails(int numberPage,int pageSize);
        void SoftDelete(Order order);
        void UpdateOrder(Order order);
    }
}
