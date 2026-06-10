namespace Order_Information_And_Purchasing.Model
{
    public abstract class BaseEntity
    {
        // Base Classımızda miras almasını istediğimiz property' ler tanımlanır.
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
