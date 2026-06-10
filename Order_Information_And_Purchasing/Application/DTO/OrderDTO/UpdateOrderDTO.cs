using Order_Information_And_Purchasing.Model;
using static Order_Information_And_Purchasing.Model.Order;

namespace Order_Information_And_Purchasing.Application.DTO.OrderDTO
{
    public class UpdateOrderDTO
    {
        public Guid OrderId { get; set; }
        public Order.Status newStatus { get; set; }
    }
}
