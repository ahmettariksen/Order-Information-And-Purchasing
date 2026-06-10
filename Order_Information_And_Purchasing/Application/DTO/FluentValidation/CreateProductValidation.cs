using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.ProductDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class CreateProductValidation : AbstractValidator<CreateProductDTO>
    {
        public CreateProductValidation()
        {
            RuleFor(x => x.ProductName)
                    .NotEmpty()
                    .WithMessage("Product name boş bırakılamaz")
                    .MaximumLength(100)
                    .WithMessage("Product name 100 karakterden fazla olamaz");

            RuleFor(x => x.ProductPrice)
                .NotEmpty()
                .WithMessage("Product price boş bırakılamaz")
                .GreaterThan(0)
                .WithMessage("Product price 0' dan büyük olmalıdır");

            RuleFor(x => x.Category)
                .NotEmpty()
                .WithMessage("Category boş bırakılamaz");
        }
    }
}
