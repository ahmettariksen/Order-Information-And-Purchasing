# 🛒 Sipariş Bilgi ve Satın Alma Sistemi (Order Information & Purchasing)

Bu proje, **.NET 8/9** kullanılarak geliştirilmiş gelişmiş, ölçeklenebilir ve kurumsal düzeyde bir E-Ticaret ve Sipariş Yönetimi Backend API'sidir. İleride kurulacak SaaS (Yazılım Servisi) projelerine güçlü bir omurga oluşturması amacıyla modern yazılım mimarisi prensiplerine uygun olarak tasarlanmıştır.

---

## 🔄 Temel İş Akışı (Business Flow)

Uygulama içerisindeki servislerin kullanılabilmesi için aşağıdaki akış sırasıyla işletilmelidir:

1. **Müşteri Kaydı (Registration):** Sisteme sipariş verebilmek için öncelikle `POST /api/Customers` endpoint'i ile geçerli bir müşteri kaydı oluşturulur.
2. **Kimlik Doğrulama (Authentication):** Kayıtlı müşteri bilgileriyle sistemden bir **JWT (JSON Web Token)** alınır.
3. **Güvenli Erişim & Sipariş:** Alınan JWT, sonraki tüm isteklere (Ürün listeleme, sipariş verme, geçmişi sorgulama) eklenerek sistem güvenli şekilde tetiklenir.

## 🚀 Öne Çıkan Özellikler

* **JWT (JSON Web Token) Koruması:** Güvenlik amacıyla tüm CRUD operasyonları ve sipariş yönetim kapıları JWT kontrolüne tabidir. Geçerli token'ı olmayan istekler `401 Unauthorized` ile reddedilir.
* **Esnek Kısmi Güncellemeler (PATCH Mantığında PUT):** AutoMapper entegrasyonu sayesinde, bir nesneyi güncellerken tüm JSON alanlarını göndermek zorunda kalmazsınız. Sadece değişen alanlar veritabanına yansıtılır.
* **Erken Hata Yönetimi (Fail-Fast):** FluentValidation filter mimarisi sayesinde, hatalı veya eksik istekler (örn: negatif fiyat, boş isim) daha servis katmanına ulaşmadan API kapısında engellenir.
* **Code-First ve Örnek Veri (Seed Data):** Entity Framework Core aracılığıyla otomatik veritabanı şeması oluşturulur ve sistem ilk açıldığında örnek ürünler ve müşteriler otomatik yüklenir.

---

## 🛠️ Kullanılan Teknolojiler ve Kütüphaneler

* **Backend:** .NET Web API
* **ORM:** Entity Framework Core (Code First)
* **Validasyon:** FluentValidation
* **Nesne Eşleme (Mapping):** AutoMapper
* **Veritabanı:** Microsoft SQL Server
* **API Dokümantasyonu:** Swagger / OpenAPI

---

## 🗄️ Veritabanı Modeli ve İlişkiler

Projede veritabanı bütünlüğü ve ilişkisel modelleme Entity Framework Core Fluent API ile yönetilmektedir.

* **Müşteri (Customer):** Benzersiz bir `Guid` ile tanımlanır. Ad, Soyad, E-posta ve durum bilgilerini tutar.
* **Ürün (Product):** Fiyat hassasiyeti için `decimal(18,2)` hassasiyetinde tutulur. Kategori ve silinme durumu (`IsDeleted`) yönetilir.
* **Sipariş Detayları (OrderDetail) & Ürün İlişkisi:** Ürünler ve Sipariş Detayları arasında Fluent API ile yapılandırılmış **Çoktan Çoğa (Many-to-Many)** bir ilişki bulunmaktadır:
  ```csharp
  builder.HasMany(x => x.OrderDetails)
         .WithMany(x => x.Products);

## 📦 Proje Klasör Yapısı

```text
Order-Information-And-Purchasing/
│
├── Order_Information_And_Purchasing.Presantation/      # API Controller'ları ve Yapılandırmalar
├── Order_Information_And_Purchasing.Application/ # DTO'lar, Mapping Profilleri, Validasyonlar, Servisler
├── Order_Information_And_Purchasing.Model/      # Entity'ler (Varlıklar), Enum'lar ve Çekirdek Arayüzler
└── Order_Information_And_Purchasing.Infrastructure/ # DbContext, Unit of Work ve Repository Katmanları

## TEST İÇİN
1-) Bu komut ile bilgisayarınıza indirmelisini< => git clone https://github.com/ahmettariksen/Order-Information-And-Purchasing.git
cd Order-Information-And-Purchasing

2-) Veri tabanı ayarı => Order_Information_And_Purchasing klasöründeki appsettings.json dosyasını açmalı.

3-) Buradaki ConnectionStrings kısmını kendi bilgisayarındaki SQL Server ayarlarına göre değiştirmeli => "ConnectionStrings": {
  "DefaultConnection": "Server=KENDI_PC_ADI\\SQLEXPRESS;Database=OrderPurchasingDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

4-) Veritabanını ve seed dataları oluşturmak => Bağlantı dizesini kaydettikten sonra, Visual Studio'yu açıp Package Manager Console (Paket Yöneticisi Konsolu) ekranına şu komutu yazmalı: Update-Database

5-) Uygulamay çalıştırmak => http://localhost:PORT_NUMARASI/swagger