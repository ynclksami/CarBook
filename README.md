# 🚗 CarBook | Araç Kiralama ve Rezervasyon Platformu

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-0078D4?style=for-the-badge)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge)
![MediatR](https://img.shields.io/badge/MediatR-12.4.1-7B1FA2?style=for-the-badge)
![JWT](https://img.shields.io/badge/JWT-Kimlik%20Do%C4%9Frulama-333333?style=for-the-badge)

## 📌 Proje Hakkında

Bu projeyi, Murat Yücedağ’ın Udemy’deki **ASP.NET Core API 8.0 ve Onion Architecture** eğitimi kapsamında, araç kiralama örneğini adım adım uygulayarak geliştirdim.

CarBook, kullanıcıların kiralık araçları inceleyebildiği, konuma göre araç arayabildiği ve rezervasyon talebi oluşturabildiği bir web uygulamasıdır. Araç, marka, fiyatlandırma ve rezervasyon kayıtlarının yanı sıra blog, araç değerlendirmeleri ve iletişim gibi site modüllerini de içerir.

Projede web arayüzünü ve API’yi ayrı uygulamalar olarak geliştirdim. Veritabanına erişimi Persistence katmanında topladım ve uygulama işlemlerini CQRS yaklaşımıyla komutlar ve sorgular olarak düzenledim.

## ✨ Proje Özellikleri

| Modül | Açıklama |
| --- | --- |
| 🚘 Araç Kataloğu | Araçların, markaların ve araç özelliklerinin listelenmesi ve yönetilmesi |
| 📍 Konum ve Araç Arama | Kiralama noktalarının yönetimi ve konuma göre araç arama |
| 📅 Rezervasyon | Rezervasyon talebi oluşturma ve rezervasyon durumlarını takip etme |
| 💳 Fiyatlandırma | Fiyatlandırma türlerinin ve araçlara ait kiralama ücretlerinin yönetimi |
| ⭐ Araç Değerlendirmeleri | Araçlara ait kullanıcı değerlendirmelerinin görüntülenmesi ve kaydedilmesi |
| 📝 Blog | Yazı, yazar, kategori, etiket ve yorum işlemleri |
| 📊 İstatistikler | Yönetim ekranlarında kullanılacak özet verilerin API üzerinden sunulması |
| 👤 Hesap İşlemleri | Kullanıcı kaydı, giriş ve JWT tabanlı kimlik doğrulama |
| ✉️ İletişim ve Site İçeriği | İletişim mesajları, hizmetler, banner, adres ve sosyal medya bilgilerinin yönetimi |

## 🧱 Mimari ve Proje Yapısı

CarBook, **Onion Architecture** yaklaşımıyla geliştirildi. `Domain` katmanı araç, marka ve rezervasyon gibi temel varlıkları içerir. `Application` katmanı kullanım senaryolarını ve veri erişim arayüzlerini tanımlar. `Persistence` katmanı bu arayüzlerin veritabanı karşılıklarını sağlar.

| Proje | Sorumluluğu |
| --- | --- |
| `Core/CarBook.Domain` | Araç, marka, konum ve rezervasyon gibi temel varlıklar |
| `Core/CarBook.Application` | Komutlar, sorgular, işleyiciler, veri erişim arayüzleri ve doğrulamalar |
| `Infrastructure/Carbook.Persistence` | EF Core bağlamı, repository uygulamaları ve veritabanı işlemleri |
| `Presentation/CarBook.WebApi` | API uç noktaları, JWT Bearer yapılandırması ve Swagger |
| `Frontends/CarBook.WebUI` | Kullanıcıya açık sayfalar ve yönetim ekranları |
| `Frontends/CarBookProject.Dto` | Web arayüzünde kullanılan veri aktarım modelleri |

### 🔄 Bir rezervasyon isteği nasıl ilerler?

1. Kullanıcı araç için rezervasyon bilgilerini WebUI üzerinden gönderir.
2. WebUI, isteği Web API’deki rezervasyon uç noktasına iletir.
3. İlgili komut işleyicisi rezervasyon işlemini yürütür ve veri erişimi için repository arayüzünü kullanır.
4. Persistence katmanı kaydı Entity Framework Core üzerinden SQL Server’a yazar.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Projedeki kullanımı |
| --- | --- |
| **C# ve .NET 8** | Uygulama katmanlarının geliştirilmesi |
| **ASP.NET Core Web API** | Araç, rezervasyon ve içerik modülleri için HTTP uç noktaları |
| **ASP.NET Core MVC ve Razor** | Kullanıcı arayüzü ve yönetim ekranları |
| **Entity Framework Core ve SQL Server** | İlişkisel veri modeli ve veritabanı işlemleri |
| **CQRS ve MediatR** | Veri okuma ve yazma işlemlerinin sorgu ve komut işleyicilerine ayrılması |
| **FluentValidation** | Araç değerlendirme girdilerinin doğrulanması |
| **JWT Bearer** | API’ye gelen isteklerde erişim belirtecinin doğrulanması |
| **Swagger / OpenAPI** | Geliştirme ortamında API uç noktalarının incelenmesi ve denenmesi |

## 🚀 Yerelde Çalıştırma

1. Repoyu klonlayın.

   ```bash
   git clone https://github.com/ynclksami/CarBook.git
   ```

2. `.NET 8 SDK` ve SQL Server’ın kurulu olduğu ortamda `CarBook.sln` dosyasını Visual Studio ile açın. NuGet paketlerini geri yükleyin.
3. Web API yapılandırmasındaki SQL Server bağlantısını kendi ortamınıza göre düzenleyin. Veritabanı şemasını oluşturmak için Persistence projesindeki EF Core migration’larını uygulayın.
4. `CarBook.WebApi` projesini geliştirme profiliyle başlatın. Swagger üzerinden API’nin çalıştığını kontrol edin.
5. `CarBook.WebUI` projesini başlatın. Arayüzün istek gönderdiği API adresinin, Web API’nin çalıştığı adresle eşleştiğini kontrol edin.

## 🔍 API’de İncelenebilecek Modüller

- **Cars, Brands, CarFeatures ve CarPricings** ile araç kataloğu
- **Locations ve RentACars** ile konum ve kiralanabilir araç işlemleri
- **Reservations ve ReservationStatus** ile rezervasyon takibi
- **Blogs, Comments ve Reviews** ile içerik ve değerlendirme işlemleri
- **Registers ve Logins** ile hesap işlemleri
- **Statistics** ile yönetim ekranlarında kullanılan özet veriler
