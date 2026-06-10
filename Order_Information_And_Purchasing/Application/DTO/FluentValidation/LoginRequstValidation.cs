using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.AuthDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class LoginRequstValidation:AbstractValidator<LoginRequestDTO>
    {
        public LoginRequstValidation()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Kullanıcı adı boş bırakılamaz.");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre boş bırakılamaz.");
        }
    }
}
