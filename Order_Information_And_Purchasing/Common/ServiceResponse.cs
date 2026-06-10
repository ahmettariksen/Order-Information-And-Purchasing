namespace Order_Information_And_Purchasing.Common
{
    // Bu sınıf bir ResultPattern' dir.
    public class ServiceResponse<T>
    {
        public T? Data { get; set; } // Generic çünkü hangi modele göre çalışacağı belli değil Product,Order,Customer değişebilir
        public bool IsSuccess { get; set; } // İşlemin başarılı mı başarısız mı olduğunu söyler
        public string? Message { get; set; } // Başarılı veya başarısızı string olarak gösterir
        public List<string>? Errors { get; set; } // İşlem başarısız ise neden başarısız olduğunu bir liste şeklinde dönmesi için

        //Başarılı sonuçlar için
        public static ServiceResponse<T> Success(T data, string message = "işlem Başarılı")
        {
            var result = new ServiceResponse<T> { Data = data, IsSuccess = true, Message = message };

            return result;
        }

        //Başarısız sonuçlar için
        public static ServiceResponse<T> Fail(string message = "İşlem Başarısız", List<string>? errors = null)

            => new ServiceResponse<T> { IsSuccess = false, Message = message, Errors = errors };
    }
}
