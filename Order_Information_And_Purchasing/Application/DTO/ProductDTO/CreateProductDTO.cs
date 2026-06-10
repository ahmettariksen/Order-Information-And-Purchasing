using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Application.DTO.ProductDTO
{
    public class CreateProductDTO
    {
        public string ProductName { get; set; } = default!;
        public decimal ProductPrice { get; set; } = default!;
        public string Category { get; set; } = default!;
    }
}
