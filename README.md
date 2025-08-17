# Task2 - Backend API (Auth + Products)

Bu çözüm, Domain – Application – Infrastructure – API katmanlarýndan oluþan basit bir Onion Architecture örneðidir. Aþaðýdaki yetenekleri içerir:
- JWT tabanlý kimlik doðrulama (register + login)
- Ürün CRUD (Create, Read, Update, Delete)
- Redis ile cache (eriþim hatasýnda otomatik Memory Cache’e düþer)
- Global exception handling + AppData klasörüne dosya loglama
- Swagger/OpenAPI ile dokümantasyon

## Gereksinimler
- .NET 9 SDK
- SQL Server veya PostgreSQL (ikisi de desteklenir)
- Redis (opsiyonel) — yoksa uygulama otomatik olarak Memory Cache kullanýr

## Proje Yapýsý
- src/Task2.Domain — Entity
- src/Task2.Application — DTO’lar ve servisler
- src/Task2.Infrastructure — DbContext ve repository implementasyonlarý
- src/Task2.Api — API

## Yapýlandýrma (appsettings.json)
Dosya: src/Task2.Api/appsettings.json

- ConnectionStrings.SqlServer — SQL Server baðlantý dizesi
- ConnectionStrings.Postgres — PostgreSQL baðlantý dizesi
- Database.Provider — kullanmak istediðiniz veritabaný saðlayýcýsý
  - "SqlServer" veya "Postgres" deðerlerini alýr (varsayýlan: SqlServer)
- Cache.UseRedis — true ise Redis, false ise Memory Cache kullanýlýr
- ConnectionStrings.Redis — Redis baðlantýsý (örn. "localhost:6379")
- Jwt.Issuer, Jwt.Audience, Jwt.Key — JWT ayarlarý

## Çalýþtýrma
- Klasik akýþ:
  - dotnet build
  - dotnet run --project src/Task2.Api

## Kimlik Doðrulama Akýþý
- POST /api/Auth/register — Kullanýcý kaydý ve JWT token döner
- POST /api/Auth/login — Giriþ ve JWT token döner
- Yetkili istekler için Authorization: Bearer {token}

## Products API
- POST /api/Products — Ürün oluþtur
- GET /api/Products — Ürünleri listele (5 dk cache’lenir)
- GET /api/Products/{id} — Ürün detayý
- PUT /api/Products/{id} — Ürün güncelle
- DELETE /api/Products/{id} — Ürünü soft delete yap

Not: Create/Update/Delete iþlemlerinde cache otomatik temizlenir. Redis eriþimi baþarýsýz olursa Memory Cache’e otomatik geçilir ve bu durum AppData’daki log’a yazýlýr.

## Loglama
- Uygulama loglarý AppData/log-YYYYMMDD.txt dosyalarýna yazýlýr.
- GlobalExceptionHandler yakalanmayan hatalarý da ayný loga ekler.


Ýsteðe baðlý: InMemory veritabaný kullanmak isterseniz Program.cs dosyasýnda UseInMemoryDatabase satýrýný aktif edilebilir.
