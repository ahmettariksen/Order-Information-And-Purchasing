using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.Persistence.Configurations
{
    // Customer classına özel property ve seed data konfügürasyon ayarları yapılır
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x=>x.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.FullName)
                .HasComputedColumnSql("[FirstName]+ ' ' + [LastName]");

            builder.Property(x=>x.EmailAddress)
                .IsRequired()
                .HasMaxLength (50);

            builder.Property(x => x.PhoneNumber)
                .IsRequired()
                .HasMaxLength(10);

            builder.HasIndex(x => x.EmailAddress)
                .IsUnique();

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(x => x.Gender)
                .IsRequired();

            // Relationship(ilişkiler)
            builder.HasMany(x => x.Orders)
                .WithOne(x => x.Customer)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // SEED DATA    
            builder.HasData(
               new Customer
               {
                   Id = Guid.Parse("5d53fbbc-a03f-4d2a-a19a-a4d7be6fabba"),
                   FirstName = "Ahmet",
                   LastName = "Yılmaz",
                   EmailAddress = "ahmet.yilmaz@mail.com",
                   MemberShip =Customer.Status_MemberShip.Active,
                   Gender=Customer.Status_Gender.Male,
                   BirthDate=new DateTime(1997,02,4),
                   PhoneNumber="5387114526",
                   City="İstanbul",
                   Country="Türkiye",
                   Address="İstanbul, Fatih, no:78",
                   IsDeleted = false,
                   CreatedAt = new DateTime(2026, 05, 15)
               },
               new Customer
               {
                   Id = Guid.Parse("2680892c-7a7d-46d7-978d-05423d7e8e9d"),
                   FirstName = "Mehmet",
                   LastName = "Kaya",
                   EmailAddress = "mehmet.kaya@mail.com",
                   MemberShip = Customer.Status_MemberShip.Active,
                   Gender = Customer.Status_Gender.Male,
                   BirthDate = new DateTime(1984, 07, 19),
                   PhoneNumber = "5356681436",
                   City = "Tokat",
                   Country = "Türkiye",
                   Address = "Tokat, Zile, no:1",
                   IsDeleted = false,
                   CreatedAt = new DateTime(2026, 05, 15)
               },
               new Customer
               {
                   Id = Guid.Parse("19630a66-db52-415f-9671-95d7e6f71221"),
                   FirstName = "Elif",
                   LastName = "Demir",
                   EmailAddress = "elif.demir@mail.com",
                   MemberShip = Customer.Status_MemberShip.Active,
                   Gender = Customer.Status_Gender.Female,
                   BirthDate = new DateTime(2004, 11, 27),
                   PhoneNumber = "5361148254",
                   City = "Düzce",
                   Country = "Türkiye",
                   Address = "Düzce, Gölyaka, no:22",
                   IsDeleted = false,
                   CreatedAt = new DateTime(2026, 05, 15)
               }
           );
        }
    }
}
