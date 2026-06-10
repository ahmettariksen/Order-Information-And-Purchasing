using FluentValidation;
using Order_Information_And_Purchasing.Application.DTO.ProductDTO;

namespace Order_Information_And_Purchasing.Application.DTO.FluentValidation
{
    public class UpdateProductValidation : AbstractValidator<UpdateProductDTO>
    {
        public UpdateProductValidation()
        {
            RuleFor(x => x.ProductName)
                .MaximumLength(100)
                .WithMessage("Product name 100 karakterden fazla olamaz")
                .When(x => !string.IsNullOrEmpty(x.ProductName));

            RuleFor(x => x.ProductPrice)
                .GreaterThan(0)
                .WithMessage("Product price 0' dan büyük olmalıdır")
                .When(x => x.ProductPrice.HasValue);

            RuleFor(x => x.Category)
                .MaximumLength(100)
                 .When(x => !string.IsNullOrEmpty(x.Category));

            RuleFor(x => x.ProductStatus)
                .IsInEnum().WithMessage("Lütfen geçerl bir status seçiniiz")
                .When(x => x.ProductStatus.HasValue);

            RuleFor(x => x)
                .Must(x => !string.IsNullOrEmpty(x.ProductName) ||
                x.ProductPrice.HasValue ||
                !string.IsNullOrEmpty(x.Category) ||
                x.ProductStatus.HasValue)
                .WithMessage("Güncelleme yapabilmek için en az bir alanı doldurmalısınız")
                .WithName("Form");

        }
    }
}
