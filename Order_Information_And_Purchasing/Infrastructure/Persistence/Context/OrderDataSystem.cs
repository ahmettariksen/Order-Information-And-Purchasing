using Microsoft.EntityFrameworkCore;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.Persistence.Context
{
    public class OrderDataSystem : DbContext
    {
        public OrderDataSystem(DbContextOptions<OrderDataSystem> options) : base(options)
        {

        }
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fluent Api yapılandırmalarını otomatik yüklemek için tanımlanır.
            // Bu assembly (proje) içinde IEntityTypeConfiguration<T> implement eden tüm class’ları bul ve çalıştır.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderDataSystem).Assembly);
        }
    }
}
