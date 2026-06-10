using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.OrderDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class CreateOrderValidation : AbstractValidator<CreateOrderDTO>
    {
        public CreateOrderValidation()
        {
            RuleFor(x => x.CustomerId).NotEmpty().WithMessage("Customer ıd boş bırakılamaz");
            RuleFor(x => x.OrderDetailItems).NotEmpty().WithMessage("Sipraiş detayı için en az bir ürün seçilmelidir");
        }
    }
}
