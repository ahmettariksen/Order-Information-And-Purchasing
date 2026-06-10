using Order_Information_And_Purchasing.Model;
using System.ComponentModel.DataAnnotations;

namespace Order_Information_And_Purchasing.Application.DTO.CustomerDTO
{
    public class CreateCustomerDTO
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        // İletişim Bilgileri
        public string EmailAddress { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        // Adres Bilgileri
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
    }
}
