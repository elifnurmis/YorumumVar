using CosmeticReviewApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CosmeticReviewApp.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // Seed verilerinin zaten eklenip eklenmediğini kontrol et (seed kullanıcılarına bakarak)
            var seedUserExists = await context.Users.AnyAsync(u => u.Username == "elif_guzellik");
            if (seedUserExists)
            {
                Console.WriteLine("Seed verileri zaten mevcut. Atlanıyor...");
                return;
            }

            Console.WriteLine("Seed verileri ekleniyor...");

            // 1. Örnek Kullanıcılar Oluştur
            var users = await SeedUsersAsync(context);

            // 2. Kategoriler ve Alt Kategoriler Oluştur
            var categories = await SeedCategoriesAsync(context);

            // 3. Ürünler Oluştur (Gratis.com'dan gerçek veriler)
            var products = await SeedProductsAsync(context, categories);

            // 4. Yorumlar Oluştur
            await SeedReviewsAsync(context, users, products);

            Console.WriteLine("Seed verileri başarıyla eklendi!");
        }

        private static async Task<List<User>> SeedUsersAsync(ApplicationDbContext context)
        {
            var users = new List<User>
            {
                new User { Username = "elif_guzellik", FullName = "Elif Yılmaz", Email = "elif@example.com", Password = Helpers.SecurityHelper.HashPassword("demo123"), Role = UserRole.User },
                new User { Username = "merve_kozmetik", FullName = "Merve Demir", Email = "merve@example.com", Password = Helpers.SecurityHelper.HashPassword("demo123"), Role = UserRole.User },
                new User { Username = "ayse_makyaj", FullName = "Ayşe Kaya", Email = "ayse@example.com", Password = Helpers.SecurityHelper.HashPassword("demo123"), Role = UserRole.User },
                new User { Username = "zeynep_cilt", FullName = "Zeynep Acar", Email = "zeynep@example.com", Password = Helpers.SecurityHelper.HashPassword("demo123"), Role = UserRole.User },
                new User { Username = "selin_parfum", FullName = "Selin Öztürk", Email = "selin@example.com", Password = Helpers.SecurityHelper.HashPassword("demo123"), Role = UserRole.User },
                new User { Username = "admin", FullName = "Admin Kullanıcı", Email = "admin@example.com", Password = Helpers.SecurityHelper.HashPassword("admin123"), Role = UserRole.Admin }
            };

            context.Users.AddRange(users);
            await context.SaveChangesAsync();
            return users;
        }

        private static async Task<Dictionary<string, Category>> SeedCategoriesAsync(ApplicationDbContext context)
        {
            var categories = new Dictionary<string, Category>();

            // Ana Kategoriler
            var makyaj = new Category { Name = "Makyaj", ShowInMenu = true };
            var ciltBakim = new Category { Name = "Cilt Bakım", ShowInMenu = true };
            var sacBakim = new Category { Name = "Saç Bakım", ShowInMenu = true };
            var parfum = new Category { Name = "Parfüm & Deodorant", ShowInMenu = true };
            var kisiselBakim = new Category { Name = "Kişisel Bakım", ShowInMenu = true };

            context.Categories.AddRange(makyaj, ciltBakim, sacBakim, parfum, kisiselBakim);
            await context.SaveChangesAsync();

            // Alt Kategoriler - Makyaj
            var dudakMakyaji = new Category { Name = "Dudak Makyajı", ShowInMenu = true, ParentId = makyaj.Id };
            var gozMakyaji = new Category { Name = "Göz Makyajı", ShowInMenu = true, ParentId = makyaj.Id };
            var yuzMakyaji = new Category { Name = "Yüz Makyajı", ShowInMenu = true, ParentId = makyaj.Id };
            var tirnakBakim = new Category { Name = "Tırnak Bakım", ShowInMenu = true, ParentId = makyaj.Id };

            // Alt Kategoriler - Cilt Bakım
            var ciltNemlendirici = new Category { Name = "Cilt Nemlendirici Ürünler", ShowInMenu = true, ParentId = ciltBakim.Id };
            var ciltTemizleme = new Category { Name = "Cilt Temizleme Ürünleri", ShowInMenu = true, ParentId = ciltBakim.Id };
            var gozBakimi = new Category { Name = "Göz Bakımı", ShowInMenu = true, ParentId = ciltBakim.Id };

            // Alt Kategoriler - Saç Bakım
            var sampuanlar = new Category { Name = "Şampuanlar", ShowInMenu = true, ParentId = sacBakim.Id };
            var sacBakimUrunleri = new Category { Name = "Saç Bakım Ürünleri", ShowInMenu = true, ParentId = sacBakim.Id };
            var sacSekillendiriciler = new Category { Name = "Saç Şekillendiriciler", ShowInMenu = true, ParentId = sacBakim.Id };

            // Alt Kategoriler - Parfüm
            var kadinParfum = new Category { Name = "Kadın Parfüm", ShowInMenu = true, ParentId = parfum.Id };
            var erkekParfum = new Category { Name = "Erkek Parfüm", ShowInMenu = true, ParentId = parfum.Id };

            context.Categories.AddRange(
                dudakMakyaji, gozMakyaji, yuzMakyaji, tirnakBakim,
                ciltNemlendirici, ciltTemizleme, gozBakimi,
                sampuanlar, sacBakimUrunleri, sacSekillendiriciler,
                kadinParfum, erkekParfum
            );
            await context.SaveChangesAsync();

            // Dictionary'ye ekle (kolay erişim için)
            categories["makyaj"] = makyaj;
            categories["ciltBakim"] = ciltBakim;
            categories["sacBakim"] = sacBakim;
            categories["parfum"] = parfum;
            categories["kisiselBakim"] = kisiselBakim;
            categories["dudakMakyaji"] = dudakMakyaji;
            categories["gozMakyaji"] = gozMakyaji;
            categories["yuzMakyaji"] = yuzMakyaji;
            categories["tirnakBakim"] = tirnakBakim;
            categories["ciltNemlendirici"] = ciltNemlendirici;
            categories["ciltTemizleme"] = ciltTemizleme;
            categories["gozBakimi"] = gozBakimi;
            categories["sampuanlar"] = sampuanlar;
            categories["sacBakimUrunleri"] = sacBakimUrunleri;
            categories["sacSekillendiriciler"] = sacSekillendiriciler;
            categories["kadinParfum"] = kadinParfum;
            categories["erkekParfum"] = erkekParfum;

            return categories;
        }

        private static async Task<List<Product>> SeedProductsAsync(ApplicationDbContext context, Dictionary<string, Category> categories)
        {
            var products = new List<Product>();

            // ===== DUDAK MAKYAJI ÜRÜNLERİ =====
            products.AddRange(new[]
            {
                new Product
                {
                    Name = "theBalm Purseworthy Dudak Parlatıcısı Satchel",
                    Brand = "theBalm",
                    Description = "Yoğun parlaklık ve uzun süre kalıcılık sağlayan dudak parlatıcısı. Kremsi formülü ile dudaklarınızı beslerken mükemmel renk verir.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10446008-HOs285sGr0-01_1024x1024.jpg",
                    CategoryId = categories["dudakMakyaji"].Id
                },
                new Product
                {
                    Name = "theBalm Purseworthy Dudak Parlatıcısı Wristlet",
                    Brand = "theBalm",
                    Description = "Hafif formülü ile dudakları nemlendiren, parlak ve dolgun görünüm sağlayan gloss.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10445992-bLhbsB6YpA-01_1024x1024.jpg",
                    CategoryId = categories["dudakMakyaji"].Id
                },
                new Product
                {
                    Name = "theBalm Lip Oil Dudak Yağı Berry Fast",
                    Brand = "theBalm",
                    Description = "Besleyici dudak yağı, doğal parlaklık ve yoğun nemlendirme sağlar. Berry aroması ile ferahlatıcı.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10206204-JaiAX5Hk1Q-01_1024x1024.jpg",
                    CategoryId = categories["dudakMakyaji"].Id
                },
                new Product
                {
                    Name = "theBalm Lip Oil Dudak Yağı Little Red Corvette",
                    Brand = "theBalm",
                    Description = "Kırmızı tonlarında dudak yağı. Doğal ve parlak görünüm sağlar.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10206205-GBM66bQIAq-01_1024x1024.jpg",
                    CategoryId = categories["dudakMakyaji"].Id
                },
                new Product
                {
                    Name = "theBalm Lip Oil Dudak Yağı Take The High Rose",
                    Brand = "theBalm",
                    Description = "Gül aromalı dudak yağı. Dudakları besler ve doğal bir parlaklık kazandırır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10206208-kLFzkstp7e-01_1024x1024.jpg",
                    CategoryId = categories["dudakMakyaji"].Id
                },
                new Product
                {
                    Name = "LYKD Dudak Parlatıcısı 902 Coconut",
                    Brand = "LYKD",
                    Description = "Hindistan cevizi özlü dudak parlatıcısı. Hafif formülü ile gün boyu nem sağlar.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10938119-uszRp85pgY-01_1024x1024.jpg",
                    CategoryId = categories["dudakMakyaji"].Id
                }
            });

            // ===== GÖZ MAKYAJI ÜRÜNLERİ =====
            products.AddRange(new[]
            {
                new Product
                {
                    Name = "theBalm Big Fan Maskara Defining",
                    Brand = "theBalm",
                    Description = "Kirpikleri belirginleştiren ve uzatan maskara. Topaklansız uygulama sağlar.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10206227-NyZe1uzCQb-01_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                },
                new Product
                {
                    Name = "theBalm Big Fan Maskara Maximizing",
                    Brand = "theBalm",
                    Description = "Hacim veren ve kirpikleri kaldıran yoğun maskara. Dramatik bakışlar için ideal.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10206226-wK4SbpBs7n-01_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                },
                new Product
                {
                    Name = "LYKD Asansörlü Göz Kalemi 180 Umber",
                    Brand = "LYKD",
                    Description = "Kolay uygulanır asansörlü göz kalemi. Yoğun pigmentli, uzun süre kalıcı.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10973059-ZlwlgoLg7E-05_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                },
                new Product
                {
                    Name = "LYKD Göz Kalemi 705 Forest Green",
                    Brand = "LYKD",
                    Description = "Orman yeşili tonunda göz kalemi. Yoğun renk ve uzun süre kalıcılık.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10973055-NRj76ZKqUW-05_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                },
                new Product
                {
                    Name = "LYKD Kaş Kalemi 186 Medium Brown",
                    Brand = "LYKD",
                    Description = "Doğal görünümlü kaşlar için orta kahve tonunda kaş kalemi.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10938309-1tFuhxV6MS-01_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                },
                new Product
                {
                    Name = "Flormar Brow Up Kaş Altı Aydınlatma Kalemi 000 Champagne",
                    Brand = "Flormar",
                    Description = "Yumuşak dokulu ve yoğun ışıltılı kaş altı aydınlatma kalemi. Kaşlarınızı öne çıkarır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10882291-QiWdlCeoGJ-01_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                },
                new Product
                {
                    Name = "wet n wild Color Icon 10'lu Far Paleti Heart & Sol",
                    Brand = "wet n wild",
                    Description = "10 farklı göz farı tonu içeren palet. Mat ve ışıltılı seçeneklerle çok yönlü kullanım.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10462184-M4HzumK8tZ-01_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                },
                new Product
                {
                    Name = "Emily Waterproof Eye Pencil Göz Kalemi 109",
                    Brand = "Emily",
                    Description = "Suya dayanıklı göz kalemi. Gün boyu kalıcı, yoğun renk.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/11001064-5D5dQE70ZE-01_1024x1024.jpg",
                    CategoryId = categories["gozMakyaji"].Id
                }
            });

            // ===== CİLT NEMLENDİRİCİ ÜRÜNLERİ =====
            products.AddRange(new[]
            {
                new Product
                {
                    Name = "Planet Essence Fenomen C 40+ Gündüz ve Gece Kremi 50 ml",
                    Brand = "Planet Essence",
                    Description = "40 yaş üzeri ciltler için formüle edilmiş C vitamini içeren gündüz ve gece kremi.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10438667-zUBWnfQ4Mz-01_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                },
                new Product
                {
                    Name = "Claderm Nar Killi Yüz Maskesi 50 ml",
                    Brand = "Claderm",
                    Description = "Nar özlü kil maskesi. Gözenekleri sıkılaştırır ve cildi arındırır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10213804-u8YBWJjCdA-03_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                },
                new Product
                {
                    Name = "The Purest Solutions Matlaştırıcı BB Krem 50+SPF 40 ml",
                    Brand = "The Purest Solutions",
                    Description = "Yağlı ve karma ciltler için matlaştırıcı BB krem. SPF 50+ koruma sağlar.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10213128-7kfN6Fy9Sa-01_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                },
                new Product
                {
                    Name = "Maruderm Leke Karşıtı ve Beyazlatıcı Cilt Bakım Serumu 30 ml",
                    Brand = "Maruderm",
                    Description = "Leke karşıtı serum. Cilt tonunu eşitler ve aydınlatır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10407252-1l6xnnTlkl-01_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                },
                new Product
                {
                    Name = "L'Oreal Paris Yaş Uzmanı 40+ Kırışıklık Karşıtı Krem 50 ml",
                    Brand = "L'Oreal Paris",
                    Description = "40 yaş üzeri ciltler için kırışıklık karşıtı ve sıkılaştırıcı krem.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10169034-3kW7Ld9A2a-01_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                },
                new Product
                {
                    Name = "Bee Beauty Vitamin C Gündüz Kremi 50 ml",
                    Brand = "Bee Beauty",
                    Description = "C vitamini içeren aydınlatıcı gündüz kremi. Cildi canlandırır ve parlatır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10730497-pTq7S9M2qS-01_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                },
                new Product
                {
                    Name = "Skin1004 Madagascar Centella Ton Eşitleyici Kapsül Serum 30 ml",
                    Brand = "Skin1004",
                    Description = "Centella Asiatica özlü Kore serumu. Cilt tonunu eşitler ve yatıştırır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10839812-4Q9f8WJk2M-01_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                },
                new Product
                {
                    Name = "Ziaja Multivitamin Nemlendirici Yüz Kremi 50 ml",
                    Brand = "Ziaja",
                    Description = "Multivitamin formüllü nemlendirici krem. Cildi besler ve korur.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10468397-y3se7PqRJf-03_1024x1024.jpg",
                    CategoryId = categories["ciltNemlendirici"].Id
                }
            });

            // ===== SAÇ BAKIM ÜRÜNLERİ =====
            products.AddRange(new[]
            {
                new Product
                {
                    Name = "Morfose Milk Therapy Saç Köpüğü 200 ml",
                    Brand = "Morfose",
                    Description = "Süt proteinli saç köpüğü. Saçları besler ve şekillendirmeyi kolaylaştırır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10153610-W9KSE59wTM-01_1024x1024.jpg",
                    CategoryId = categories["sacBakimUrunleri"].Id
                },
                new Product
                {
                    Name = "Pantene Pro-V Hindistan Cevizi Özlü Saç Bakım Yağı 100 ml",
                    Brand = "Pantene",
                    Description = "Derinlemesine nemlendiren hindistan cevizi özlü saç yağı.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10457187-16fDWLodSQ-01_1024x1024.jpg",
                    CategoryId = categories["sacBakimUrunleri"].Id
                },
                new Product
                {
                    Name = "Bee Beauty Keratin Saç Bakım Yağı 75 ml",
                    Brand = "Bee Beauty",
                    Description = "Keratin içeren saç bakım yağı. Saçları onarır ve parlatır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10817400-Oe3hf2mFYH-04_1024x1024.jpg",
                    CategoryId = categories["sacBakimUrunleri"].Id
                },
                new Product
                {
                    Name = "Bee Beauty Saç Maskesi Renk Koruyucu 25 ml",
                    Brand = "Bee Beauty",
                    Description = "Boyalı saçlar için renk koruyucu maske. Renk canlılığını uzun süre korur.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10542787-nHyz2wALF6-01_1024x1024.jpg",
                    CategoryId = categories["sacBakimUrunleri"].Id
                },
                new Product
                {
                    Name = "Urban Care Argan Oil & Keratin Saç Bakım Maskesi 230 ml",
                    Brand = "Urban Care",
                    Description = "Argan yağı ve keratin içeren yoğun bakım maskesi. Kuru ve yıpranmış saçlar için.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10717045-xE9kSrSsD4-01_1024x1024.jpg",
                    CategoryId = categories["sacBakimUrunleri"].Id
                },
                new Product
                {
                    Name = "John Frieda Frizz Ease Miraculous Recovery Saç Maskesi 250 ml",
                    Brand = "John Frieda",
                    Description = "Elektriklenmeyi önleyen mucizevi onarım maskesi. Saçları yumuşatır ve parlatır.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/12001017-pEEau73M0K-03_1024x1024.jpg",
                    CategoryId = categories["sacBakimUrunleri"].Id
                },
                new Product
                {
                    Name = "Hoito Superfood Leave-in Besleyici Saç Bakım Maskesi 100 ml",
                    Brand = "Hoito Superfood",
                    Description = "Durulanmayan besleyici saç maskesi. Superfood içerikli formül.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10203293-46iIZIUK2Y-01_1024x1024.jpg",
                    CategoryId = categories["sacBakimUrunleri"].Id
                }
            });

            // ===== TIRNAK BAKIM ÜRÜNLERİ =====
            products.AddRange(new[]
            {
                new Product
                {
                    Name = "Pastel Oje 312",
                    Brand = "Pastel",
                    Description = "Yoğun pigmentli, uzun süre kalıcı oje. Canlı ve parlak renk.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10288276-sSg9pOMUes-01_1024x1024.jpg",
                    CategoryId = categories["tirnakBakim"].Id
                },
                new Product
                {
                    Name = "Flormar Nail Enamel Oje 128 Bordeaux Scream",
                    Brand = "Flormar",
                    Description = "Bordo tonunda yoğun pigmentli oje. Tek sürüşte tam kaplama.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/11000915-zYON12bxmA-01_1024x1024.jpg",
                    CategoryId = categories["tirnakBakim"].Id
                },
                new Product
                {
                    Name = "Flormar Nail Enamel Oje 227 Milk Foam",
                    Brand = "Flormar",
                    Description = "Süt köpüğü tonunda nötr oje. Ofis ve günlük kullanım için ideal.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/11000873-0pgYSshftX-01_1024x1024.jpg",
                    CategoryId = categories["tirnakBakim"].Id
                },
                new Product
                {
                    Name = "Flormar Nail Enamel Oje 323 Cherry Dessert",
                    Brand = "Flormar",
                    Description = "Kiraz tatlısı tonunda kırmızı oje. Yoğun pigment, uzun kalıcılık.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/11000880-NmG0ore3G7-01_1024x1024.jpg",
                    CategoryId = categories["tirnakBakim"].Id
                },
                new Product
                {
                    Name = "Flormar Nail Enamel Oje 319 White Dance",
                    Brand = "Flormar",
                    Description = "Saf beyaz tonunda oje. French manikür ve nail art için mükemmel.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/11000866-StMGTcKILe-01_1024x1024.jpg",
                    CategoryId = categories["tirnakBakim"].Id
                },
                new Product
                {
                    Name = "Pastel Nude Oje 769 Dreamer",
                    Brand = "Pastel",
                    Description = "Nude tonlarında zarif oje. Doğal ve sofistike görünüm.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10288282-gzHkqdq2ba-01_1024x1024.jpg",
                    CategoryId = categories["tirnakBakim"].Id
                },
                new Product
                {
                    Name = "Flormar Nail Enamel Oje 011 Tender Salmon",
                    Brand = "Flormar",
                    Description = "Yumuşak somon tonunda oje. Bahar ve yaz ayları için ideal.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/11001217-RWbeOUCUjJ-01_1024x1024.jpg",
                    CategoryId = categories["tirnakBakim"].Id
                }
            });

            // ===== PARFÜM ÜRÜNLERİ =====
            products.AddRange(new[]
            {
                new Product
                {
                    Name = "Slazenger ActiveSport Gold EDT Erkek Parfüm 125 ml",
                    Brand = "Slazenger",
                    Description = "Sportif ve enerjik erkek parfümü. Gold edisyon, uzun süre kalıcı.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10394239-cGb1BPNfrW-03_1024x1024.jpg",
                    CategoryId = categories["erkekParfum"].Id
                },
                new Product
                {
                    Name = "Versace Dylan Blue EDT Erkek Parfüm 50 ml",
                    Brand = "Versace",
                    Description = "Akdeniz esintili lüks erkek parfümü. Taze ve maskülen notalar.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10365249-zTrC27mg0u-01_1024x1024.jpg",
                    CategoryId = categories["erkekParfum"].Id
                },
                new Product
                {
                    Name = "Hugo Boss Hugo EDT Erkek Parfüm 75 ml",
                    Brand = "Hugo Boss",
                    Description = "Klasik ve zamansız erkek parfümü. Elma ve çam notaları.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10555231-5lzuTtzqxV-01_1024x1024.jpg",
                    CategoryId = categories["erkekParfum"].Id
                },
                new Product
                {
                    Name = "Versace Dylan Blue EDT Erkek Parfüm 200 ml",
                    Brand = "Versace",
                    Description = "Büyük boy Versace Dylan Blue. Ekonomik ve uzun ömürlü.",
                    ImageUrl = "https://cdn.gratis.com/1oakekr4e/CALL/Image/getImage/10365250-ZJzDi8KRnt-01_1024x1024.jpg",
                    CategoryId = categories["erkekParfum"].Id
                }
            });

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
            return products;
        }

        private static async Task SeedReviewsAsync(ApplicationDbContext context, List<User> users, List<Product> products)
        {
            var random = new Random(42); // Tutarlı sonuçlar için sabit seed
            var reviews = new List<Review>();

            // Pozitif yorumlar
            var positiveComments = new[]
            {
                "Harika bir ürün! Kesinlikle tavsiye ederim. 👍",
                "Çok memnun kaldım, beklentilerimi karşıladı.",
                "Fiyat/performans açısından mükemmel.",
                "Bu ürünü daha önce kullanmıştım, tekrar aldım. Vazgeçilmezim oldu.",
                "Hızlı kargo ve kaliteli ürün. Teşekkürler!",
                "Kokusu ve dokusu çok güzel, cildime çok iyi geldi.",
                "Kalıcılığı harika, gün boyu duruyor.",
                "Rengi fotoğraftaki gibi, çok beğendim.",
                "Bu fiyata bu kalite inanılmaz!",
                "Arkadaşlarıma da tavsiye ettim, hepsi memnun."
            };

            // Orta seviye yorumlar
            var averageComments = new[]
            {
                "İdare eder, fena değil ama muhteşem de değil.",
                "Fiyatına göre iyi ama daha iyisi bulunabilir.",
                "Beklediğim gibi değildi ama kötü de değil.",
                "Ortalama bir ürün, tekrar alır mıyım bilmiyorum.",
                "Kullanılabilir ama favorim olmadı.",
                "İlk başta beğendim ama zamanla etkisi azaldı.",
                "Ambalajı çok güzel ama ürün ortalama."
            };

            // SADECE Normal kullanıcılar yorum yapabilir (Admin hariç)
            var normalUsers = users.Where(u => u.Role == UserRole.User).ToList();

            foreach (var product in products)
            {
                // Her ürün için 2-5 arası yorum oluştur
                var reviewCount = random.Next(2, 6);
                var usedUserIds = new HashSet<int>();

                for (int i = 0; i < reviewCount && usedUserIds.Count < normalUsers.Count; i++)
                {
                    // Her kullanıcı bir ürüne sadece bir yorum yapabilir
                    User randomUser;
                    do
                    {
                        randomUser = normalUsers[random.Next(normalUsers.Count)];
                    } while (usedUserIds.Contains(randomUser.Id));

                    usedUserIds.Add(randomUser.Id);

                    // %70 olasılıkla pozitif, %30 olasılıkla orta seviye yorum
                    var isPositive = random.NextDouble() < 0.7;
                    var comments = isPositive ? positiveComments : averageComments;
                    var rating = isPositive ? random.Next(4, 6) : random.Next(2, 4); // 4-5 veya 2-3

                    // Rastgele fiyat (ürün fiyatı yerine makul bir aralık)
                    var pricePaid = Math.Round((decimal)(random.NextDouble() * 200 + 50), 2); // 50-250 TL arası

                    reviews.Add(new Review
                    {
                        ProductId = product.Id,
                        UserId = randomUser.Id,
                        Rating = rating,
                        Comment = comments[random.Next(comments.Length)],
                        PricePaid = pricePaid,
                        Status = ApprovalStatus.Approved, // Çoğu yorum onaylı olsun
                        CreatedAt = DateTime.Now.AddDays(-random.Next(1, 90)) // Son 90 gün içinde
                    });
                }
            }

            context.Reviews.AddRange(reviews);
            await context.SaveChangesAsync();
        }
    }
}
