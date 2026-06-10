using Order_Information_And_Purchasing.Common;
using System.Net;
using System.Text.Json;

namespace Order_Information_And_Purchasing.Presentation
{
    public class ExceptionMiddleware
    {
        // Bu class benim global hata yönetimi classımdır merkezi try-catch kullanımı

        private readonly RequestDelegate _next; // Controllerı temsil eder => gelen istekler.
        private readonly ILogger<ExceptionMiddleware> _logger; //Hata anında loglama yapar

        public ExceptionMiddleware(RequestDelegate next,ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context) // HttpContext context => bu uygulamaya bir istek (get,post,put vb.) geldiğinde otomatik olarak tetiklenir. HttpContext ise o anki isteğe dair tüm bilgileri (istek,gelen veri,yanıt vs.) taşır.
        {
            try
            {
                await _next(context); // Uygulama normal akışında çalışır.Eğer bir problem olmazsa sonraki isteğe geçer.
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Bir sistem hatası oluştu : {message}",ex.Message);

                context.Response.StatusCode = 500;

                //Hatayı json formatında yazar
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Sunucu tarafında beklenmeyen bir hata oluştu.",
                    ıner = ex.InnerException?.Message // ?' nin anlamı eğer iç hata yoksa uygulamanın nullreferanceexception fırlatmasını engeller.
                });
            }
        }
    }
}
