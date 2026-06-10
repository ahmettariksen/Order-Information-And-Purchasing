namespace Order_Information_And_Purchasing.Model
{
    public class Customer : BaseEntity
    {
        // Kişisel Bilgiler
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateTime? BirthDate { get; set; }
        public string? FullName { get; private set; }
        public Status_Gender Gender { get; set; } = Status_Gender.Unspecified;
        public Status_MemberShip MemberShip { get; set; } = Status_MemberShip.Active;

        // İletişim Bilgileri
        public string EmailAddress { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        // Adres Bilgileri
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }

        // Navigation Property
        // Bir kullanıcının sistemde birden fazla siparişi olabilir
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();

        // Cinsiyet Enum
        public enum Status_Gender
        {
            Male = 0,
            Female = 1,
            Unspecified = 2
        }
        public enum Status_MemberShip
        {
            Active = 1,
            Passive = 2
        }
    }
}
