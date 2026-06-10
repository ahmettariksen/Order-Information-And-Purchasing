# 🛒 Sipariş Bilgi ve Satın Alma Sistemi (Order Information & Purchasing)

Bu proje, **.NET 8/9** kullanılarak geliştirilmiş gelişmiş, ölçeklenebilir ve kurumsal düzeyde bir E-Ticaret ve Sipariş Yönetimi Backend API'sidir. İleride kurulacak SaaS (Yazılım Servisi) projelerine güçlü bir omurga oluşturması amacıyla modern yazılım mimarisi prensiplerine uygun olarak tasarlanmıştır.

---

## 🚀 Öne Çıkan Özellikler

* **Esnek Kısmi Güncellemeler (PATCH Mantığında PUT):** DTO ve AutoMapper entegrasyonu sayesinde, bir kaydı güncellerken tüm JSON alanlarını göndermek zorunda kalmazsınız. Sadece değiştirmek istediğiniz alanları seçip güncelleyebilirsiniz; sistem diğer veritabanı alanlarını korur.
* **Güçlü Validasyon (Doğrulama):** FluentValidation katmanı ile veriler çekirdek iş mantığına (Core Logic) girmeden önce tip güvenliği ve iş kuralları sıkı bir şekilde denetlenir.
* **Veritabanı ve Seed Data (Örnek Veri):** Entity Framework Core aracılığıyla otomatik veritabanı şeması oluşturulur ve sistem ilk ayağa kalktığında örnek ürünler ve müşteriler (Seed Data) otomatik olarak yüklenir.
* **Katmanlı Mimari:** Sorumlulukların net bir şekilde ayrıldığı (Application, Domain, Infrastructure, WebAPI) sürdürülebilir bir mimari yapı.

---

## 🛠️ Kullanılan Teknolojiler ve Kütüphaneler

* **Backend:** .NET Web API
* **ORM:** Entity Framework Core (Code First)
* **Validasyon:** FluentValidation
* **Nesne Eşleme (Mapping):** AutoMapper
* **Veritabanı:** Microsoft SQL Server
* **API Dokümantasyonu:** Swagger / OpenAPI

---

## 📦 Proje Klasör Yapısı

```text
Order-Information-And-Purchasing/
│
├── Order_Information_And_Purchasing.Presantation/      # API Controller'ları ve Yapılandırmalar
├── Order_Information_And_Purchasing.Application/ # DTO'lar, Mapping Profilleri, Validasyonlar, Servisler
├── Order_Information_And_Purchasing.Model/      # Entity'ler (Varlıklar), Enum'lar ve Çekirdek Arayüzler
└── Order_Information_And_Purchasing.Infrastructure/ # DbContext, Unit of Work ve Repository Katmanları