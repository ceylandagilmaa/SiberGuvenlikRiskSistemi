# Siber Güvenlik Analizi ve Risk Farkındalığı Sistemi

Nesne Tabanlı Programlama (2. Sınıf) dersi dönem projesi. Varlıkları ve güvenlik risklerini kaydeden, risk skorunu hesaplayan, farkındalık testi sunan ve Google Gemini ile öneri üreten bir Windows Forms masaüstü uygulamasıdır.

- Geliştirici: Ceylan Dağılma - 250541108
- Depo: https://github.com/ceylandagilmaa/SiberGuvenlikRiskSistemi

## Neler yapıyor

### Genel Bakış (Dashboard)
Genel güvenlik skoru (/100), izlenen varlık sayısı, açık yüksek ve kritik risk sayısı ile ortalama farkındalık puanı kartlarla gösterilir. Risk seviyeleri halka grafikte, kategorilere göre risk sayısı sütun grafiğinde, öncelikli açık riskler renk kodlu bir tabloda listelenir.

### Varlık ve Risk Yönetimi
- Varlık ve risk kayıtlarında ekleme, listeleme, güncelleme ve silme.
- Risk skoru olasılık x etki (1-5) olarak hesaplanır.
- 5x5 risk matrisinde bir hücreye tıklayınca tablo o olasılık ve etkiye göre süzülür.
- Zorunlu alanlar için doğrulama uyarısı, seviyeye göre renklendirme, arama paneli.
- Liste PDF ve Excel (.xlsx) olarak dışa aktarılabilir.

### Güvenlik Analiz Laboratuvarı
- Parola analizi: karakter çeşitliliğinden entropi (L x log2(N)) hesaplar, yaygın ve klavye dizisi parolaları kontrol eder, tahmini kırılma süresini gösterir. Veritabanına ham parola yazılmaz, yalnızca maskelenmiş özet kaydedilir.
- Oltalama ön analizi: şüpheli adres, IP ile verilen bağlantı, kısaltılmış bağlantı, Punycode (xn--) ve aciliyet kalıplarını Regex ve kurallarla tespit eder.
- Sistem öz-değerlendirme: 8 temel güvenlik kontrolüne göre uyumluluk puanı ve öneri listesi üretir.

### Farkındalık Testi
8 senaryolu test. Her cevaptan sonra açıklama gösterilir, sonuç puan ve rozet olarak kaydedilir.

### Yapay Zeka Danışmanı
Kayıtlı riskler için çözüm planı üretir, açık riskleri önceliklendirir ve serbest güvenlik sorularını yanıtlar. Google Gemini API'si (gemini-2.5-flash) HttpClient ile çağrılır. API anahtarı yoksa ya da bağlantı kurulamazsa uygulama çökmez, yerel kural tabanlı öneri motoru devreye girer. "Bağlantıyı Test Et" düğmesiyle anahtar denenebilir.

## Teknolojiler

- C# ve .NET 10 (Windows Forms)
- DevExpress WinForms 26.1
- Entity Framework Core ve SQLite
- Google Gemini API
- Visual Studio 2026, GitHub

## Mimari ve OOP kavramları

Uygulama üç katmandan oluşur. Arayüz veritabanına doğrudan değil, servis arayüzleri üzerinden ulaşır.

| Proje | Sorumluluk | Kullanılan OOP kavramları |
|---|---|---|
| SiberGuvenlik.Core | Varlıklar, enum'lar, arayüzler, servisler, analiz sınıfları, özel istisna | Soyut sınıflar (BaseEntity, GuvenlikAnalizcisi), kalıtım ve çok biçimlilik (AnalizEt metodunun override edilmesi), kapsülleme (RiskKaydi içinde 1-5 doğrulaması), arayüzler (IRepository<T>, IRiskYonetimServisi, IFarkindalikTestServisi, IYZGuvenlikDanismani), koleksiyonlar (List, Dictionary, HashSet), özel istisna (GuvenlikDogrulamaException) |
| SiberGuvenlik.Data | EF Core veri erişimi, başlangıç verileri | Generic repository (EfRepository<T>), AppDbContext ilişkileri, DatabaseInitializer |
| SiberGuvenlik.UI | DevExpress arayüzü | Kullanıcı kontrolleri, olay yönetimi, DXValidationProvider, SplashScreenManager, global try/catch hata yakalama |

## Veritabanı

SQLite kullanılır. Dosya (siber_guvenlik.db) ilk çalıştırmada kendiliğinden oluşur ve örnek veriler eklenir, ayrıca bir kurulum gerekmez.

```mermaid
erDiagram
    Varliklar ||--o{ RiskKayitlari : "sahiptir"
    RiskKategorileri ||--o{ RiskKayitlari : "gruplar"
    Varliklar ||--o{ AnalizGecmisleri : "iliskili"

    Varliklar {
        int Id PK
        string Ad
        int Tur
        int KritiklikDerecesi
        string Sahip
    }
    RiskKategorileri {
        int Id PK
        string Ad
        string Aciklama
    }
    RiskKayitlari {
        int Id PK
        string Baslik
        int Olasilik
        int Etki
        int RiskSkoru
        int Seviye
        int Durum
        int VarlikId FK
        int RiskKategorisiId FK
    }
    AnalizGecmisleri {
        int Id PK
        int AnalizTuru
        string OzetGirdi
        int Skor
        int RiskSeviyesi
        string Bulgular
        int VarlikId FK
    }
    FarkindalikTestSonuclari {
        int Id PK
        string KatilimciAdi
        int DogruSayisi
        int ToplamSoru
        int Puan
        string SeviyeRozeti
    }
```

## Kurulum ve çalıştırma

Gereksinimler: Visual Studio 2026 (.NET masaüstü geliştirme iş yükü), .NET 10 SDK, DevExpress WinForms 26.1 (deneme sürümü yeterli).

```powershell
git clone https://github.com/ceylandagilmaa/SiberGuvenlikRiskSistemi.git
cd SiberGuvenlikRiskSistemi
dotnet restore SiberGuvenlikRiskSistemi.sln
dotnet build SiberGuvenlikRiskSistemi.sln
dotnet run --project SiberGuvenlik.UI\SiberGuvenlik.UI.csproj
```

Ya da SiberGuvenlikRiskSistemi.sln dosyasını Visual Studio'da açıp F5 ile çalıştırabilirsiniz.

## API anahtarı

Yapay zeka özelliği için Google AI Studio'dan bir Gemini API anahtarı gerekir. Anahtarı Yapay Zeka Danışmanı sayfasındaki kutuya yapıştırıp "Yerel Kaydet"e basın. Alternatif olarak GEMINI_API_KEY ortam değişkeni tanımlanabilir. Anahtar yalnızca bilgisayarda appsettings.local.json dosyasında tutulur, depoya yüklenmez (.gitignore ile dışarıda bırakılır). Anahtar girilmezse uygulama yerel öneri motoruyla çalışmaya devam eder.


