# 💼 Dinamik Kişisel Portfolyo ve Yönetim Paneli (MVC Case 01)

**Dinamik Kişisel Portfolyo ve Yönetim Paneli**, **ASP.NET Core MVC** ve **Entity Framework Core** kullanılarak geliştirilmiş, veritabanı destekli kişisel portfolyo ve içerik yönetim uygulamasıdır. Ziyaretçilerin projeleri inceleyebileceği, yetenek ve deneyim geçmişine ulaşabileceği, CV indirebileceği ve iletişim formu üzerinden mesaj gönderebileceği vitrin arayüzü ile tüm içeriklerin yönetildiği kapsamlı bir **Admin Paneli**ni tek yapıda birleştirir.

Bu proje, **M&Y Yazılım Eğitim Akademi Danışmanlık** eğitim sürecinde ASP.NET Core MVC mimarisi, ilişkisel veritabanı tasarımı, `ViewComponent` kullanımı ve kurumsal panel CRUD akışlarını uygulamalı olarak öğrenmek ve pekiştirmek amacıyla geliştirilmiştir.

---

## 📸 Proje Görselleri

### 🌐 Portfolyo Vitrini
| Ana Sayfa ve Hakkımda | Eğitim ve İş Deneyimi |
| :---: | :---: |
| ![Ana Sayfa ve Hakkımda](Portfolio/docs/images/home-hero.jpg) | ![Eğitim ve İş Deneyimi](Portfolio/docs/images/experience-education.jpg) |

| Yetenekler | Projeler |
| :---: | :---: |
| ![Yetenekler](Portfolio/docs/images/skills.jpg) | ![Projeler](Portfolio/docs/images/projects.jpg) |

| İletişim Bölümü | |
| :---: | :---: |
| ![İletişim Bölümü](Portfolio/docs/images/contact.jpg) | |

### ⚙️ Yönetim Paneli (Admin)
| Admin Dashboard | Proje ve Kategori Yönetimi |
| :---: | :---: |
| ![Admin Dashboard](Portfolio/docs/images/admin-dashboard.jpg) | ![Proje ve Kategori Yönetimi](Portfolio/docs/images/admin-projects.jpg) |

| Gelen Mesajlar | |
| :---: | :---: |
| ![Gelen Mesajlar](Portfolio/docs/images/admin-messages.jpg) | |

---

## ✨ Proje Özellikleri

### 🌐 1. Portfolyo Vitrini
- Razor `ViewComponent` mimarisiyle dinamik giriş (Hero), hakkımda, eğitim, iş deneyimi, yetenekler, projeler ve iletişim bölümleri
- Kategori bazlı proje filtreleme ve yalnızca aktif durumdaki projelerin vitrinde gösterilmesi
- Eğitim ve deneyim geçmişi için düzenli zaman çizelgesi görünümü
- Ziyaretçilerin güncel özgeçmiş dosyasını doğrudan indirebilmesi (CV indirme)
- Doğrulama kontrollerine sahip iletişim formu ve gönderilen mesajların veritabanına kaydedilmesi
- Masaüstü, tablet ve mobil cihazlarla tam uyumlu (responsive) arayüz

### 🛠️ 2. Yönetim Paneli (Admin)
- **Gösterge Paneli (Dashboard):** Toplam/aktif proje, yetenek, eğitim, deneyim ve mesaj istatistikleri ile son projeler ve son mesajların özeti
- **Proje Yönetimi (`Project`):** Proje ekleme, düzenleme, silme, kategori atama, kapak görseli yükleme/güncelleme ve aktif/pasif yayın durumu kontrolü
- **Kategori Yönetimi:** Proje ve yetenek kategorilerinin eklenmesi, düzenlenmesi ve silinmesi
- **Yetenek, Eğitim ve Deneyim Yönetimi:** Vitrin bölümlerindeki kayıtların tam kapsamlı CRUD işlemleri
- **Gelen Mesajlar:** İletişim formundan gelen mesajların listelenmesi, detaylarının görüntülenmesi ve okundu / okunmadı takibi
- **CV Yönetimi:** Özgeçmiş dosyasının panel üzerinden yüklenmesi ve güncellenmesi

### 🎨 3. Kullanıcı ve Yönetim Arayüzü
- Vitrin ve yönetim paneli için ayrıştırılmış modern layout yapısı
- SweetAlert bildirimleri ile işlem sonucu ve doğrulama geri bildirimleri
- Temiz ve düzenli tablo, form ve kart görünümleri

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
| :--- | :--- |
| **C#** | Ana programlama dili |
| **.NET / ASP.NET Core MVC** | Web uygulaması ve MVC mimarisi |
| **Entity Framework Core & LINQ** | Veritabanı işlemleri, sorgulama ve ORM (Code First + Migrations) |
| **Microsoft SQL Server** | İlişkisel veritabanı |
| **Razor & ViewComponents** | Dinamik sunucu taraflı görünümler ve modüler bileşen yapısı |
| **Bootstrap 5 & Bootstrap Icons** | Responsive arayüz tasarımı ve ikon bileşenleri |
| **HTML5 / CSS3 / JavaScript** | Sayfa yapısı, animasyonlar ve istemci tarafı etkileşimler |

---

## 🏗️ Proje Mimarisi

Proje, **Model-View-Controller (MVC)** ve **Area (`Admin`)** mimari yapısı kullanılarak geliştirilmiştir.

### Temel Bileşenler
- **Areas/Admin & Controllers:** Yönetim paneli (`ProjectController` vb.) ve vitrin HTTP isteklerini yönetir.
- **Entities:** Veritabanında kullanılan varlıkları temsil eder (`Project`, `Category` vb.).
- **Models (ViewModels):** Controller ve View arasındaki veri aktarımını sağlar.
- **Context:** Entity Framework Core aracılığıyla veritabanı işlemlerini yönetir (`PortfolioContext`).
- **ViewComponents:** Vitrin ve paneldeki bağımsız bölümleri modüler şekilde sunar.
- **Helpers:** Dosya ve görsel yükleme doğrulama/kayıt işlemlerini yönetir (`FileUploadHelper`).
- **Views:** Razor görünümleri ile kullanıcı ve yönetim arayüzlerini oluşturur.
- **Migrations, Portfolio/docs/images & wwwroot:** Veritabanı şema geçmişi, dokümantasyon ekran görüntüleri ve yüklenen proje/CV dosyalarını barındırır.

---

## 🔒 Güvenlik

Projede kullanılan temel güvenlik ve doğrulama mekanizmaları:
- POST işlemlerinde CSRF koruması (`[ValidateAntiForgeryToken]`)
- Sunucu taraflı model ve giriş doğrulamaları (zorunlu alan, karakter sınırı ve URL format kontrolleri)
- Yüklenen dosyalar için uzantı ve geçerlilik doğrulaması (`FileUploadHelper`)
- Güncelleme ve silme işlemlerinde sunucu üzerindeki eski dosyaların güvenli biçimde temizlenmesi

> **Güvenlik notu:** Veritabanı bağlantı bilgileri ve hassas yapılandırmalar herkese açık GitHub depolarında paylaşılmamalıdır; gerekli ayarlar ortam değişkenleri veya `User Secrets` ile yönetilmelidir.

---

## 👨‍💻 Geliştirici

Bu proje, C#, ASP.NET Core MVC, .NET ve backend web geliştirme alanlarında kendimi geliştirmek amacıyla **Abdulsamet Kır** tarafından hazırlanmıştır.

- **GitHub:** [@AbdulsametKR54](https://github.com/AbdulsametKR54)
