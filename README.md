# 💄 YorumumVar - Kozmetik Ürün Değerlendirme Platformu

---

**Not:** Projeyi geliştirmeye devam etmek istediğim ve temiz bir yapı kurmak için controller, model, view, migration vb yapıları Türkçe yerine İngilizce olarak isimlendirdim. Ödev dökümanında Türkçe veya İngilizce belirtilmediği için sorun olmadığını düşündüm. Bilgilerinize sunarım hocam.

---

## 📌 Proje Adı

**YorumumVar** - Kozmetik Ürün Değerlendirme ve İnceleme Platformu

---

## 🎯 Proje Amacı

Kozmetik sektöründe tüketiciler, ürün satın almadan önce güvenilir bilgiye ulaşmakta zorlanmaktadır. Reklamlar ve marka vaatleri her zaman gerçeği yansıtmayabilir. **YorumumVar**, bu sorunu çözmek için geliştirilmiş bir web uygulamasıdır.

### Çözülen Problemler

| Problem                                          | Çözüm                                                |
| ------------------------------------------------ | ---------------------------------------------------- |
| Kozmetik ürünlerinde yanıltıcı reklam içerikleri | Gerçek kullanıcı deneyimlerine dayalı yorumlar       |
| Ürün fiyatlarının şeffaf olmaması                | Kullanıcıların ödediği gerçek fiyatların paylaşımı   |
| Ürün hakkında objektif bilgi eksikliği           | 5 yıldızlı puanlama ve detaylı yorum sistemi         |
| Hangi ürünün işe yaradığını bilememek            | Yüzlerce kullanıcının deneyiminden faydalanma imkanı |

---

## 👥 Hedef Kullanıcı Kitlesi

### Birincil Hedef Kitle

- **Kozmetik Tüketicileri**: Cilt bakım, makyaj, saç bakım ve parfüm ürünleri satın almak isteyen kişiler
- **Yaş Aralığı**: 16-55 yaş arası, ağırlıklı olarak kadın kullanıcılar
- **Davranış**: İnternetten alışveriş öncesi araştırma yapan bilinçli tüketiciler

### İkincil Hedef Kitle

- **Güzellik Bloggerları**: İçerik üretmek için referans arayan kişiler
- **Kozmetik Satış Danışmanları**: Müşterilerine ürün önerisi sunmak isteyenler

### Bu Uygulama Kime Hitap Ediyor?

✅ Yeni bir fondöten almadan önce cilt tipine uygun olup olmadığını merak edenler  
✅ Pahalı bir parfüm almadan kalıcılığını öğrenmek isteyenler  
✅ Hassas cilde uygun ürün arayanlar  
✅ Deneyimlerini paylaşarak başkalarına yardımcı olmak isteyenler  
✅ Trend kozmetik ürünlerini takip edenler

---

## 📖 Senaryo / Kullanım Amacı

### Senaryo 1: Ürün Araştırması

> **Ayşe**, yeni bir nemlendirici krem almak istiyor. Marketten rastgele bir ürün almak yerine YorumumVar'a giriyor, "Cilt Bakım" kategorisinden nemlendiricilere bakıyor. Diğer kullanıcıların yorumlarını, verdikleri puanları ve ödedikleri fiyatları inceliyor. En çok beğenilen ürünü belirleyip güvenle satın alıyor.

### Senaryo 2: Deneyim Paylaşımı

> **Merve**, uzun süredir kullandığı bir rujdan çok memnun. YorumumVar'a giriş yapıp bu ürüne 5 yıldız veriyor ve detaylı bir yorum yazıyor: "Tam 8 saat kalıcı, dudakları kurutmuyor. 89 TL ödedim, her kuruşuna değer!" Bu sayede diğer kullanıcılara yardımcı oluyor.

### Senaryo 3: Ürün Önerisi

> **Zeynep**, YorumumVar'da aradığı bir ürünü bulamıyor. "Ürün Öner" özelliğini kullanarak bu ürünün eklenmesini talep ediyor. Yönetici onayından sonra ürün platforma ekleniyor ve Zeynep ilk yorumu yazıyor.

### Nasıl Kullanılıyor?

1. **Kayıt / Giriş**: Kullanıcı hesap oluşturur veya mevcut hesabıyla giriş yapar
2. **Ürün Keşfi**: Kategorilere göz atar veya arama yapar
3. **İnceleme**: Ürün detay sayfasında yorumları ve puanları inceler
4. **Değerlendirme**: Denediği ürünler için puan ve yorum bırakır
5. **Topluluk Katkısı**: Olmayan ürünleri önerir, diğer kullanıcılara yardımcı olur

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji                 | Versiyon | Kullanım Alanı                             |
| ------------------------- | -------- | ------------------------------------------ |
| **C#**                    | 12.0     | Backend programlama dili                   |
| **ASP.NET Core MVC**      | 8.0      | Web uygulama framework'ü                   |
| **Entity Framework Core** | 8.0      | Veritabanı ORM (Object-Relational Mapping) |
| **SQL Server Express**    | 2022     | İlişkisel veritabanı yönetim sistemi       |
| **Tailwind CSS**          | 3.x      | Responsive UI tasarımı                     |
| **HTML5 / CSS3**          | -        | Sayfa yapısı ve stillendirme               |
| **JavaScript**            | ES6+     | Dinamik kullanıcı arayüzü                  |

### MVC Mimarisi

```
┌─────────────────────────────────────────────────────────────┐
│                        KULLANICI                            │
└─────────────────────────┬───────────────────────────────────┘
                          │ HTTP Request
                          ▼
┌─────────────────────────────────────────────────────────────┐
│                      CONTROLLER                             │
│  HomeController, AccountController, UserController,         │
│  AdminController                                            │
│  - İstekleri karşılar                                       │
│  - İş mantığını yönetir                                     │
│  - Model ve View arasında köprü görevi görür                │
└──────────────┬──────────────────────────┬───────────────────┘
               │                          │
               ▼                          ▼
┌──────────────────────────┐  ┌───────────────────────────────┐
│         MODEL            │  │            VIEW               │
│  Product, Review, User,  │  │  Index.cshtml, Details.cshtml │
│  Category, etc.          │  │  Login.cshtml, etc.           │
│  - Veri yapıları         │  │  - Kullanıcı arayüzü          │
│  - Veritabanı işlemleri  │  │  - HTML/Razor şablonları      │
└──────────────────────────┘  └───────────────────────────────┘
```

---

## 🎬 Tanıtım Videosu

[![YorumumVar Tanıtım Videosu](https://img.shields.io/badge/YouTube-Tanıtım%20Videosu-red?style=for-the-badge&logo=youtube)](https://youtu.be/auYEkO9egWA)

🔗 **Video Linki:** `https://youtu.be/auYEkO9egWA`

---

## 📋 Kurulum

### Gereksinimler

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) veya [VS Code](https://code.visualstudio.com/)

### Adım Adım Kurulum

**1. Projeyi Klonlayın**

```bash
git clone https://github.com/elifnurmis/YorumumVar.git
cd YorumumVar
```

**2. Veritabanı Bağlantısını Ayarlayın**

`appsettings.json` dosyasındaki bağlantı kısmını kendi SQL Server ayarlarınıza göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=YorumumVarDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**3. Veritabanı Migration'larını Uygulayın**

```bash
dotnet ef database update
```

**4. Projeyi Çalıştırın**

```bash
dotnet run
```

Uygulama varsayılan olarak `http://localhost:5284` adresinde çalışacaktır.

### Örnek Veriler

Uygulama ilk çalıştırıldığında otomatik olarak örnek veriler yüklenir:

- 5 Ana kategori ve 12 alt kategori
- 32 örnek ürün (gerçek ürün görselleriyle)
- 6 test kullanıcısı
- 100+ örnek değerlendirme

**Test Hesapları:**

| Kullanıcı Adı  | Şifre    | Rol       |
| -------------- | -------- | --------- |
| admin          | admin123 | Yönetici  |
| elif_guzellik  | demo123  | Kullanıcı |
| merve_kozmetik | demo123  | Kullanıcı |

---

## 📖 Kullanım Kılavuzu

### Kullanıcı İşlemleri

1. **Kayıt Ol**: Ana sayfadan "Kayıt Ol" butonuna tıklayarak hesap oluşturun veya bu aşamayı atlayın
2. **Giriş Yap**: Oluşturduğunuz hesabınızla giriş yapın veya test hesaplarını kullanın
3. **Ürünleri İncele**: Kategorilere göre veya arama yaparak ürünleri bulun
4. **Değerlendirme Yaz**: Denediğiniz ürünler için puan ve yorum bırakın
5. **Ürün Öner**: Platformda olmayan ürünleri önerin

### Yönetici İşlemleri

1. **Dashboard**: Genel istatistikleri görüntüleyin
2. **Ürün Yönetimi**: Yeni ürün ekleyin, mevcut ürünleri düzenleyin
3. **Kategori Yönetimi**: Kategori hiyerarşisini yönetin
4. **Değerlendirme Moderasyonu**: Bekleyen yorumları onaylayın veya reddedin
5. **Kullanıcı Yönetimi**: Kullanıcı hesaplarını yönetin

---

## 📸 Ekran Görüntüleri

### Ana Sayfa

![Ana Sayfa](screenshots/home.png)
_Kullanıcıları karşılayan modern ve şık ana sayfa tasarımı_

### Ürün Listesi

![Ürün Listesi](screenshots/products.png)
_Tüm ürünleri listeleme sayfası, aynı zamanda kategori bazlı ürün listeleme sayfası_

### Ürün Detay Sayfası

![Ürün Detay](screenshots/product-details.png)
_Ürün bilgileri, ortalama puan ve kullanıcı yorumları_

### Değerlendirme Yazma

![Değerlendirme](screenshots/addreview.png)
_Kullanıcı dostu değerlendirme formu_

### Yönetici Paneli

![Admin Dashboard](screenshots/admindashboard.png)
_Yönetici işlemleri için hızlı erişim bağlantıları_

### Giriş Sayfası

![Giriş](screenshots/login.png)
_Kullanıcı Giriş ekranı_

### Kayıt Sayfası

![Kayıt](screenshots/register.png)
_Kullanıcı Kayıt ekranı_

---

## 📁 Proje Yapısı

```
YorumumVar/
├── Controllers/          # MVC Controller'lar
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── UserController.cs
│   └── AdminController.cs
├── Models/               # Veri modelleri
│   ├── Product.cs
│   ├── Review.cs
│   ├── User.cs
│   └── Category.cs
├── Views/                # Razor view dosyaları
│   ├── Home/
│   ├── Account/
│   ├── User/
│   ├── Admin/
│   └── Shared/
├── Data/                 # Veritabanı context ve seed data
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── wwwroot/              # Statik dosyalar
└── Program.cs            # Uygulama başlangıç noktası
```

---

## 🔐 Güvenlik Özellikleri

- Şifre hashleme (SHA256)
- Cookie tabanlı kimlik doğrulama
- Rol bazlı yetkilendirme (User/Admin)
- Input validation

---

## 🚀 İleride Eklemek İstediklerim

- [ ] Sosyal medya ile giriş (Google, Facebook)
- [ ] Ürün karşılaştırma özelliği
- [ ] Kullanıcı profil sayfası
- [ ] Favori ürünler listesi
