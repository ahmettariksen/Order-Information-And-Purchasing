using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.CustomerDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class CreateCustomerValidation:AbstractValidator<CreateCustomerDTO>
    {
        public CreateCustomerValidation()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("İsim boş bırakılamaz")
                .MinimumLength(1)
                .WithMessage("İsim 1 karakterden az olamaz")
                .MaximumLength(30)
                .WithMessage("İsim 30 karakterden fazla olamaz");

            RuleFor(x=>x.LastName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Soyisim boş bırakılamaz")
                .MinimumLength(1)
                .WithMessage("Soyisim 1 karakterden az olamaz")
                .MaximumLength(40)
                .WithMessage("Soyisim 40 karakterden fazla olamaz");

            RuleFor(x => x.EmailAddress)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Lütfen geçerli bir e-posta adresi giriniz");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Telefon numarası boş bırakılamaz")
                .Matches(@"^(05|5)[0-9]{9}$")
                .WithMessage("Lütfen geçerli bir telefon numarası giriniz");
                
        }
    }
}
