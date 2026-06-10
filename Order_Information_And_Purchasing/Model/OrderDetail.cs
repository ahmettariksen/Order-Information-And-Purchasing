namespace Order_Information_And_Purchasing.Model
{
    public class OrderDetail:BaseEntity
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? ProductName { get; set; }

        // Navigation Property
        // Bir sipariş detayının bir adet genel sipariş altında geçebilir
        public Order Order { get; set; } = default!;
        public Guid OrderId { get; set; }

        // Bir sipariş detayının içerisinde birden fazla ürün bulunabilir Örn: Kitap,Kalem vs.
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }
}
