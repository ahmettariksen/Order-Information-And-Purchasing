using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Order_Information_And_Purchasing.Infrastructure.JsonWebToken
{
    public static class TokenHandler
    {
        public static string CreateToken(IConfiguration configuration)
        {
            // 1=>Token:SecurityKey ! = ! şifrem null gelmeyecek anlamı taşır ve appsettings.json da belirlediğimiz şifre ayarlarını temsil ediyor.
            // 2=>Bu şifreyi bilgisayarın anlayacağı byte dizisine çeviriyor.
            // 3=>Bu byte dizisini SymmetricSecurityKey ile bir güvenlik anahtarı oluşturuyor ve değişkene atıyor.
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Token:SecurityKey"]!));

            //HmacSha256 dünya tarafından kabul görmüş bir şifreleme tekniğidir, SigningCredentials oluşan şifrenin kimse tarafından değiştirilemeyeceği bir dijital imza üretir HmacSha256' da bu imza ile birlikte token' ın sonuna eklecek bir dijital imza hazırlar.
            var credentials=new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256);

            //Claim kelime anlamı iddia demektir.Kullanıcının bilgilerini beyan eder. Burada diyoruz ki kullanıcının adı admin Rolü ise Admin.Yarın birgün buraya user.ıd,user.Email gibi bilgilerde eklenebilir.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,"admin"),
                new Claim(ClaimTypes.Role,"Admin")
            };

            var token = new JwtSecurityToken(
                issuer: configuration["Token:Issuer"], //APİ uygulamasını adı nedir? appsettings.json da tanımladım.
                audience: configuration["Token:Audience"], // Bu tokenı kimler kullanabilir?
                claims: claims, // Yukarıda tanımlanan iddiaları beyan eder.
                expires: DateTime.UtcNow.AddHours(1), // Token kullanım süresi ne kadar?
                signingCredentials: credentials); // Bu tokenın taklit edilmesini önler, içinde mühür(şifre) bulunur.

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
