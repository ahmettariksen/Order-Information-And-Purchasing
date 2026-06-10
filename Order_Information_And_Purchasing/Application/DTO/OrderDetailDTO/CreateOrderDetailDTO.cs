using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO
{
    public class CreateOrderDetailDTO
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
