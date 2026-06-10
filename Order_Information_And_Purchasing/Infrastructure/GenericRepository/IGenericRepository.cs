using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Infrastructure.GenericRepository
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        // Birden fazla Model entity classlarım olduğundan dolayı ve yarın birgün farklı projelerde yer alamam gerekirse her model için bir metot ve bağımlılığı oluşturmaktan ve kod tekrarına düşmemek için T tipinde bir generic ınterface classı oluşturuyoruz ve iş kurallarımızı tanımlıyoruz.

        // Paramtere olarak T tipi verdik bir daha geri dönüş tipi olarak T vermemize gerek yok.
        Task AddAsync(T entity);

        //Task<List<T>> bütün veriyi önce RAM'e çeker ve orada filte yapar eğer veri sayısı çoksa uygulama yavaşlayabilir ancak IQUERYABLE' da ise önce sorgu yazılur ve sorgu neticesinde bize veri gelir.
        IQueryable<T> GetAll();

        // ? koyduk çünkü eğer girilen id değeri yoksa kod çökmesin onun yerine null dönsün dedik
        Task<T?> GetByIdAsync(Guid id);

        // Update ve delete metotları(dbSet.Update(),dbSet.Remove()) veritabanına gitmez.Sadece ilgili nesnenin durumunu(State) işaretler.Bu işlemde bellekte(RAM) nanosaniyede olduğu için bellekte yer tutmalarını gerek yok ve asenkron(async) yapıda olmalarına gerek yok. 
        // Paramtre olarak guid id yerine T entity veridik, id paramtresi için bizim first yada find metotları kullanılması gerekir buda arka planda arama yapacağı için zaman alacaktı ve bu yüzden async/await kullanılması gerek.Oysa silme ve update async olması zorunda bile değildir ayrıca veritabanında fazladan sorgu yazmak gerekiyor
        void Update(T entity);
        void Delete(T entity);
    }
}
