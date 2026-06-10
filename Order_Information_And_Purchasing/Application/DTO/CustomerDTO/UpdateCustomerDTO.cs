using Order_Information_And_Purchasing.Model;
using static Order_Information_And_Purchasing.Model.Customer;

namespace Order_Information_And_Purchasing.Application.DTO.CustomerDTO
{
        public class UpdateCustomerDTO
        {
            //public Guid Id { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public DateTime? BirthDate { get; set; }
            public Status_Gender? Gender { get; set; }
            public Status_MemberShip? MemberShip { get; set; }

            // İletişim Bilgileri
            public string? EmailAddress { get; set; }
            public string? PhoneNumber { get; set; }

            // Adres Bilgileri
            public string? City { get; set; }
            public string? Country { get; set; }
            public string? Address { get; set; }
        }
}
