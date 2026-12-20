# Siber Güvenlik Analizi ve Risk Farkındalığı Sistemi

Nesne Tabanlı Programlama (2. Sınıf) dönem projesi kapsamında **C# (.NET 10 Windows Forms)**, **DevExpress WinForms (`26.1.5`)**, **Entity Framework Core (SQLite)** ve **Google Gemini API** kullanılarak geliştirilmiş katmanlı masaüstü uygulamasıdır.

- **GitHub Deposu:** [ceylandagilmaa/SiberGuvenlikRiskSistemi](https://github.com/ceylandagilmaa/SiberGuvenlikRiskSistemi)
- **Geliştirici:** *(Ad Soyad / Öğrenci Numarası buraya eklenecek)*

---

## Özellikler

1. **Genel Bakış (Dashboard)**
   - Canlı KPI kartları: Genel Güvenlik Skoru (`/100`), İzlenen Varlık Sayısı, Açık Yüksek/Kritik Riskler ve Ortalama Farkındalık Puanı.
   - **DevExpress `ChartControl`:** Halka (`Doughnut`) risk seviyesi dağılım grafiği ve tam sayılı kategori sütun (`Bar`) grafiği.
   - Renk kodlu **Öncelikli Açık Riskler** tablosu (`GridControl`).

2. **Varlık ve Risk Yönetimi (CRUD + 5×5 Risk Matrisi)**
   - İlişkili SQLite tabloları (`Varliklar`, `RiskKategorileri`, `RiskKayitlari`) üzerinde ekleme, güncelleme ve silme işlemleri.
   - Etkileşimli **5×5 Olasılık × Etki Risk Matrisi (`RiskMatrisiKontrol`)**: Matris hücrelerine tıklayarak tablodaki riskleri anlık filtreleme.
   - **DevExpress `DXValidationProvider`** ile zorunlu alan doğrulaması, `GridFormatRule` ile seviye renklendirmesi, **PDF** ve **Excel (`.xlsx`)** dışa aktarma.

3. **C# Güvenlik Analiz Laboratuvarı**
   - **Parola Entropi Analizi (`ParolaGuvenlikAnalizcisi`):** Karakter çeşitliliği, `L × log2(N)` entropi bit hesabı, klavye/yaygın parola kontrolü ve tahmini kırılma süresi. *(Veritabanına asla ham parola değil, yalnızca maskelenmiş özet kaydedilir.)*
   - **Oltalama / Phishing Ön Analizi (`OltalamaAnalizcisi`):** Şüpheli URL, ham IP bağlantısı, link kısaltma servisi, Punycode (`xn--`) ve aciliyet kalıplarını Regex/kural motoruyla tespit eder.
   - **Sistem Öz-Değerlendirme (`SistemDurumAnalizcisi`):** 8 temel güvenlik kontrolüne göre uyumluluk puanı ve öneri listesi üretir.

4. **Farkındalık Testi (Quiz)**
   - 8 gerçekçi siber güvenlik senaryosu (`FarkindalikTestServisi`), anlık açıklama geri bildirimi, puanlama ve rozet (*Siber Kalkan Uzmanı*, *Bilinçli Kullanıcı* vb.) kaydı.

5. **Yapay Zeka Güvenlik Danışmanı (`GeminiGuvenlikDanismani`)**
   - `HttpClient` ile **Google Gemini API (`gemini-2.5-flash`)** üzerinden kayıtlı riskler için çözüm planı üretme, açık risk envanterini önceliklendirme ve serbest güvenlik sorularını yanıtlama.
   - **Bağlantıyı Test Et** butonu ve API anahtarı olmadan çalışan yerel C# kural tabanlı yedek öneri motoru.

---

## Katmanlı Mimari ve OOP Kavramları

| Katman / Proje | Sorumluluk | Kullanılan OOP Kavramları |
| :--- | :--- | :--- |
| **`SiberGuvenlik.Core`** | Varlıklar, enum'lar, arayüzler, özel istisna ve analiz motorları | Soyut sınıflar (`BaseEntity`, `GuvenlikAnalizcisi`), kalıtım ve çok biçimlilik (`override AnalizEt`), kapsülleme (`RiskKaydi` 1–5 doğrulaması), arayüzler (`IRepository<T>`, `IRiskYonetimServisi`, `IFarkindalikTestServisi`, `IYZGuvenlikDanismani`), koleksiyonlar (`List`, `Dictionary`, `HashSet`), özel istisna (`GuvenlikDogrulamaException`) |
| **`SiberGuvenlik.Data`** | EF Core SQLite veri erişimi ve başlangıç verileri | Generic Repository (`EfRepository<T>`), `AppDbContext` ilişkileri ve `DatabaseInitializer` |
| **`SiberGuvenlik.UI`** | DevExpress WinForms arayüzü | `XtraForm`, `AccordionControl`, `ChartControl`, `GridControl`, `XtraTabControl`, `LookUpEdit`, `SpinEdit`, `DXValidationProvider`, `SplashScreenManager`, global `try/catch` hata yakalama |

---

## Veritabanı Tasarımı (SQLite + EF Core)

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

---

## Kurulum ve Çalıştırma

### Gereksinimler
- **Visual Studio 2026** (`.NET Masaüstü Geliştirme` iş yükü ile)
- **.NET 10 SDK** (Windows Forms desteği)
- **DevExpress `26.1.5`** (`DevExpress.Win.Design` NuGet paketi)

### Terminalden Çalıştırma
```powershell
git clone https://github.com/ceylandagilmaa/SiberGuvenlikRiskSistemi.git
cd SiberGuvenlikRiskSistemi
dotnet restore SiberGuvenlikRiskSistemi.sln
dotnet build SiberGuvenlikRiskSistemi.sln
dotnet run --project SiberGuvenlik.UI\SiberGuvenlik.UI.csproj
```

> **Güvenlik Notu:** Uygulama ilk çalıştırmada `siber_guvenlik.db` dosyasını otomatik oluşturur ve örnek varlık/risk verilerini ekler. Canlı yapay zeka için **Yapay Zeka Danışmanı** sekmesinden girdiğiniz Gemini API anahtarı `appsettings.local.json` içinde yalnızca yerelde saklanır (`.gitignore` ile korunur, GitHub'a yüklenmez).

---

## Ekran Görüntüleri

*(Teslim öncesinde `docs/screenshots/` klasörüne ekleyeceğiniz ekran görüntülerini buraya bağlayabilirsiniz.)*
- Genel Bakış (Dashboard)
- Varlık & Risk Yönetimi (5×5 Risk Matrisi)
- C# Güvenlik Analiz Laboratuvarı
- Farkındalık Testi & Yapay Zeka Danışmanı
## Proje yapısı

Uygulama üç katmandan oluşur.

| Proje | Ne var | Kullanılan OOP kavramları |
|---|---|---|
| SiberGuvenlik.Core | Varlıklar, enum'lar, arayüzler, servisler, analiz sınıfları, özel istisna | Soyut sınıflar (BaseEntity, GuvenlikAnalizcisi), kalıtım ve çok biçimlilik, kapsülleme (1-5 doğrulaması), arayüzler (IRepository, IRiskYonetimServisi, IYZGuvenlikDanismani), koleksiyonlar, özel istisna (GuvenlikDogrulamaException) |
| SiberGuvenlik.Data | EF Core bağlamı, veri başlatma, repository | Generic repository (EfRepository<T>), AppDbContext ilişkileri |
| SiberGuvenlik.UI | DevExpress arayüzü | Kullanıcı kontrolleri, olay yönetimi, global hata yakalama |

Arayüz veritabanına doğrudan değil, servis arayüzleri üzerinden ulaşır.

## Veritabanı

SQLite kullanılır. Dosya (siber_guvenlik.db) ilk çalıştırmada kendiliğinden oluşur ve örnek veriler eklenir, ayrıca bir kurulum gerekmez.

Tablolar: Varlik, RiskKategorisi, RiskKaydi, AnalizGecmisi, FarkindalikTestSonucu.
Bir varlığın birden çok risk kaydı olabilir (Varlik 1-N RiskKaydi). Bir kategoriye birden çok risk bağlanabilir (RiskKategorisi 1-N RiskKaydi).

## Çalıştırma

Gereksinimler: Visual Studio 2026 (.NET masaüstü geliştirme iş yükü), .NET 10 SDK, DevExpress WinForms (deneme sürümü yeterli).

    git clone https://github.com/ceylandagilmaa/SiberGuvenlikRiskSistemi.git
    cd SiberGuvenlikRiskSistemi
    dotnet restore SiberGuvenlikRiskSistemi.sln
    dotnet build SiberGuvenlikRiskSistemi.sln
    dotnet run --project SiberGuvenlik.UI\SiberGuvenlik.UI.csproj

Ya da SiberGuvenlikRiskSistemi.sln dosyasını Visual Studio'da açıp F5 ile çalıştırabilirsiniz.

## API anahtarı

Yapay zeka özelliği için Google AI Studio'dan bir Gemini API anahtarı gerekir. Anahtarı Yapay Zeka Danışmanı sayfasındaki kutuya yapıştırıp "Yerel Kaydet"e basın. Alternatif olarak GEMINI_API_KEY ortam değişkeni tanımlanabilir. Anahtar yalnızca bilgisayarınızdaki appsettings.local.json dosyasında tutulur, depoya yüklenmez. Anahtar girilmezse uygulama yerel öneri motoruyla çalışmaya devam eder.

## Ekran görüntüleri

![Dashboard](docs/ekran/dashboard.png)
![Risk Yönetimi](docs/ekran/risk-yonetimi.png)
![Analiz Laboratuvarı](docs/ekran/analiz-lab.png)
![Farkındalık Testi](docs/ekran/farkindalik-testi.png)
![Yapay Zeka Danışmanı](docs/ekran/yapay-zeka.png)

