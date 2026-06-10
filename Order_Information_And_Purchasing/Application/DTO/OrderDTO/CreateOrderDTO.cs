using Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO;
using Order_Information_And_Purchasing.Model;
using static Order_Information_And_Purchasing.Model.Order;

namespace Order_Information_And_Purchasing.Application.DTO.OrderDTO
{
    public class CreateOrderDTO
    {
        public Guid CustomerId { get; set; }
        public List<CreateOrderDetailDTO> OrderDetailItems { get; set; } = new();
    }
}
