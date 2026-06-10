namespace Order_Information_And_Purchasing.Model
{
    public class Order : BaseEntity
    {
        public decimal TotalPrice { get; set; }
        public Status OrderStatus { get; set; } = Status.PendingPayment;

        // Navigation Property
        // Bir siparişin sadece bir vereni(Kişi) olabilir.
        public Customer Customer { get; set; } = default!;
        public Guid CustomerId { get; set; }

        // Bir siparişin birden fazla detayı(içeriği,ürün) olabilir 
        public ICollection<OrderDetail> OrderDetails { get; set; } = new HashSet<OrderDetail>();

        // Order Enum
        public enum Status
        {
            Created = 1,
            Cancelled = 2,
            Delivered = 3,
            PendingPayment = 4,
            Paid = 5,
            DeliveryFailed = 6
        }
    }
}
