using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.Persistence.Configurations
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.ProductPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Category)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(x => x.ProductStatus)
                .IsRequired();

            //Relationship
            builder.HasMany(x => x.OrderDetails)
                .WithMany(x => x.Products);

            // 🌱 SEED DATA
            builder.HasData(
                new Product
                {
                    Id = Guid.Parse("df42e65f-3f1d-48a9-8b7c-99a37e7fa9ef"),
                    ProductName = "Parfüm",
                    ProductPrice = 4580,
                    Category = "Kozmetik",
                    ProductStatus = Product.Status.Active,
                    IsDeleted = false,
                    CreatedAt = new DateTime(2026, 05, 15)
                },
                new Product
                {
                    Id = Guid.Parse("5d5e4190-4077-4697-8f6b-a9a9b1fc83ea"),
                    ProductName = "Gömlek",
                    ProductPrice = 750,
                    Category = "Giyim",
                    ProductStatus = Product.Status.Active,
                    IsDeleted = false,
                    CreatedAt = new DateTime(2026, 05, 15)
                },
                new Product
                {
                    Id = Guid.Parse("d322db7e-094d-4a89-969c-5155488c6667"),
                    ProductName = "Gözlük",
                    ProductPrice = 7000,
                    Category = "Aksesuar",
                    ProductStatus = Product.Status.Active,
                    IsDeleted = false,
                    CreatedAt = new DateTime(2026, 05, 15)
                },
                 new Product
                 {
                     Id = Guid.Parse("a5a402f4-2de4-491c-bac8-de44796f59e6"),
                     ProductName = "Tişört",
                     ProductPrice = 1100,
                     Category = "Giyim",
                     ProductStatus = Product.Status.Active,
                     IsDeleted = false,
                     CreatedAt = new DateTime(2026, 05, 15)
                 },
                  new Product
                  {
                      Id = Guid.Parse("2f53ca1d-141d-4daf-90d3-902955d75679"),
                      ProductName = "Çanta",
                      ProductPrice = 17000,
                      Category = "Aksesuar",
                      ProductStatus = Product.Status.Active,
                      IsDeleted = false,
                      CreatedAt = new DateTime(2026, 05, 15)
                  },
                   new Product
                   {
                       Id = Guid.Parse("89e66676-8226-4db9-9383-a062bc814b8e"),
                       ProductName = "Ayakkabı",
                       ProductPrice = 5500,
                       Category = "Giyim",
                       ProductStatus = Product.Status.Active,
                       IsDeleted = false,
                       CreatedAt = new DateTime(2026, 05, 15)
                   }, new Product
                   {
                       Id = Guid.Parse("56b01ba6-f5d1-4700-8266-3ef6eaeba05b"),
                       ProductName = "Bileklik",
                       ProductPrice = 3000,
                       Category = "Aksesuar",
                       ProductStatus = Product.Status.Active,
                       IsDeleted = false,
                       CreatedAt = new DateTime(2026, 05, 15)
                   }
            );
        }
    }
}
