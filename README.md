# Siber Güvenlik Analizi ve Risk Farkındalığı Sistemi

Nesne Tabanlı Programlama (2. Sınıf) dönem projesi kapsamında **C# (.NET 10 Windows Forms)**, **DevExpress WinForms (v26.1)**, **Entity Framework Core (SQLite)** ve **Google Gemini API** kullanılarak geliştirilmiş katmanlı masaüstü uygulamasıdır.

## Özellikler

- **Genel Bakış (Dashboard):** Genel güvenlik skoru, açık kritik/yüksek risk sayısı, farkındalık puanı ortalaması, pasta/sütun grafikleri (`ChartControl`) ve öncelikli açık riskler listesi.
- **Varlık ve Risk Yönetimi (CRUD):** İlişkili veritabanı tabloları (`Varliklar`, `RiskKategorileri`, `RiskKayitlari`) üzerinde ekleme, güncelleme, silme, `Olasılık × Etki` matris hesaplaması, koşullu renklendirme (`GridControl`) ve **PDF / Excel** dışa aktarma.
- **C# Güvenlik Analiz Laboratuvarı:**
  - *Parola Entropi Analizcisi:* Karakter çeşitliliği, `L * log2(N)` entropi bit hesabı, yaygın kalıp kontrolü ve maskeli özet kaydı (ham parola asla saklanmaz).
  - *Oltalama (Phishing) Ön Analiz Motoru:* Şüpheli URL, IP bağlantısı, kısaltılmış link, punycode (`xn--`) ve sosyal mühendislik ifadelerini C# ile tespit eder.
  - *Sistem Öz-Değerlendirme:* 8 temel güvenlik kontrolüne göre uyumluluk puanı hesaplar.
- **Farkındalık Testi (Quiz):** 8 senaryo sorusuyla kullanıcı farkındalık puanı ve seviye rozeti hesaplayıp veritabanına kaydeder.
- **Yapay Zeka Güvenlik Danışmanı:** Seçili riskler veya serbest sorular için `HttpClient` üzerinden Google Gemini API kullanarak aksiyon planı üretir; API anahtarı girilmediğinde yerel C# kural tabanlı danışman desteği sağlar.

## Katmanlı Mimari ve OOP Tasarımı

- **`SiberGuvenlik.Core`**: İş mantığı, entity modelleri (`BaseEntity`, `Varlik`, `RiskKategorisi`, `RiskKaydi`, `AnalizGecmisi`, `FarkindalikTestSonucu`), özel istisna (`GuvenlikDogrulamaException`), arayüzler (`IRepository<T>`, `IRiskYonetimServisi`, `IFarkindalikTestServisi`, `IYZGuvenlikDanismani`), soyut analiz sınıfı (`GuvenlikAnalizcisi`) ve kalıtım alan motorlar (`ParolaGuvenlikAnalizcisi`, `OltalamaAnalizcisi`, `SistemDurumAnalizcisi`).
- **`SiberGuvenlik.Data`**: EF Core `AppDbContext`, generic `EfRepository<T>` ve örnek veri başlatıcısı (`DatabaseInitializer`).
- **`SiberGuvenlik.UI`**: DevExpress `XtraForm`, `AccordionControl`, `GridControl`, `ChartControl`, `XtraTabControl`, `ProgressBarControl`, `RadioGroup` tabanlı arayüz.

## Kurulum ve Çalıştırma

1. **Gereksinimler:** Visual Studio 2026, `.NET 10 SDK` ve `DevExpress 26.1` (`DevExpress.Win.Design` paketi).
2. Bağımlılıkları yükleyip derleyin:
   ```powershell
   dotnet restore SiberGuvenlikRiskSistemi.sln
   dotnet build SiberGuvenlikRiskSistemi.sln
   dotnet run --project SiberGuvenlik.UI\SiberGuvenlik.UI.csproj
   ```
3. *(İsteğe bağlı)* Canlı Gemini yapay zeka yanıtları için uygulama içindeki **Yapay Zeka Danışmanı** sekmesinden API anahtarınızı yerel olarak kaydedebilir veya `GEMINI_API_KEY` ortam değişkenini tanımlayabilirsiniz. API anahtarları `.gitignore` ile korunur ve repoya eklenmez.
