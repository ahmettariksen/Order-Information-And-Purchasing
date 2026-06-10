using Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO;
using Order_Information_And_Purchasing.Model;
using static Order_Information_And_Purchasing.Model.Order;

namespace Order_Information_And_Purchasing.Application.DTO.OrderDTO
{
    public class ResponseOrderDTO
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }
        public Order.Status OrderStatus { get; set; }
        public List<ResponseOrderDetailDTO> OrderDetailItems { get; set; } = new();

    }
}
