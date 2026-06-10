using Order_Information_And_Purchasing.Model;
using static Order_Information_And_Purchasing.Model.Product;

namespace Order_Information_And_Purchasing.Application.DTO.ProductDTO
{
    public class ResponseProductDTO
    {
        public Guid Id { get; set; }
        public string? ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string? Category { get; set; }
        public Product.Status ProductStatus { get; set; }
    }
}
