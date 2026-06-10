using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.OrderDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class UpdateOrderValidation:AbstractValidator<UpdateOrderDTO>
    {
        public UpdateOrderValidation()
        {
            RuleFor(x => x.OrderId).NotEmpty().WithMessage("Order ıd boş bırakılamaz");
            RuleFor(x => x.newStatus).IsInEnum().WithMessage("Geçersiz order status");
        }
    }
}
