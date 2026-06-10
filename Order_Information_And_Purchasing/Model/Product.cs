namespace Order_Information_And_Purchasing.Model
{
    public class Product:BaseEntity
    {
        public string ProductName { get; set; } = default!;
        public decimal ProductPrice { get; set; }
        public string Category { get; set; } = default!;
        public Status ProductStatus { get; set; } = Status.Active;

        // Navigation Property
        // Bir ürünün birden fazla sipariş detayı olabilir
        public ICollection<OrderDetail> OrderDetails { get; set; } = new HashSet<OrderDetail>();

        // Product Enum
        public enum Status
        {
            Active=1,
            Passive=2
        }
    }
}
