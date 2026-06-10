using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class CreateOrderDetailValidation:AbstractValidator<CreateOrderDetailDTO>
    {
        public CreateOrderDetailValidation()
        {
            RuleFor(x => x.ProductId).NotEmpty().WithMessage("Product ıd boş bırakılamaz");
        }
    }
}
