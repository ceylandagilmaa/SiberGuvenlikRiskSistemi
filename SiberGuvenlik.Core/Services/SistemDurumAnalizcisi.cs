using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.Core.Services;

/// <summary>
/// Kullanıcının sistem ve hesap güvenlik önlemlerini kontrol listesi üzerinden puanlayan analiz motoru.
/// </summary>
public class SistemDurumAnalizcisi : GuvenlikAnalizcisi
{
    public static readonly IReadOnlyList<(string Anahtar, string Baslik, int Agirlik, string Oneri)> StandartKontroller =
    [
        ("2FA", "Kritik hesaplarda İki Aşamalı Doğrulama (2FA) aktif", 18, "E-posta, banka ve GitHub hesaplarınızda 2FA (Authenticator uygulaması) etkinleştirin."),
        ("GUNCELLEME", "İşletim sistemi ve tarayıcı güncellemeleri otomatik", 15, "Bilinen zafiyetlerin kapanması için otomatik güncellemeleri açın."),
        ("FIREWALL", "Windows Güvenlik Duvarı (Firewall) aktif", 12, "Gelen/giden ağ trafiğini denetlemek için güvenlik duvarını aktif tutun."),
        ("ANTIVIRUS", "Güncel antivirüs / Windows Defender koruması açık", 12, "Gerçek zamanlı zararlı yazılım korumasını etkin tutun."),
        ("YEDEKLEME", "Önemli dosyalar düzenli olarak çevrimdışı/buluta yedekleniyor", 15, "Fidye yazılımlarına karşı 3-2-1 kuralıyla düzenli yedek alın."),
        ("PAROLAYONETICI", "Her hesap için benzersiz parola kullanılıyor (Parola yöneticisi)", 12, "Aynı parolayı birden fazla sitede kullanmayın; parola yöneticisi tercih edin."),
        ("WIFI", "Ev/ofis Wi-Fi ağı WPA2 veya WPA3 ile korunuyor", 8, "Modem yönetici şifresini değiştirip WPA2/WPA3 şifreleme kullanın."),
        ("YETKI", "Günlük kullanımda sınırlı (standart) kullanıcı veya UAC açık", 8, "Kullanıcı Hesabı Denetimi'ni (UAC) kapatmayın.")
    ];

    public override AnalizTuru Tur => AnalizTuru.SistemDurumKontrolu;
    public override string MotorAdi => "Sistem Güvenlik Öz-Değerlendirme Motoru";

    /// <summary>
    /// Virgülle ayrılmış seçili kontrol anahtarlarını analiz eder (ör. "2FA,FIREWALL,WIFI").
    /// </summary>
    public override AnalizSonucu AnalizEt(string girdi)
    {
        var seciliAnahtarlar = string.IsNullOrWhiteSpace(girdi)
            ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            : girdi.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                   .ToHashSet(StringComparer.OrdinalIgnoreCase);

        int puan = 0;
        var bulgular = new List<string>();
        var oneriler = new List<string>();

        foreach (var kontrol in StandartKontroller)
        {
            if (seciliAnahtarlar.Contains(kontrol.Anahtar))
            {
                puan += kontrol.Agirlik;
                bulgular.Add($"[SAĞLANDI] {kontrol.Baslik}");
            }
            else
            {
                bulgular.Add($"[EKSİK] {kontrol.Baslik}");
                oneriler.Add(kontrol.Oneri);
            }
        }

        puan = Math.Clamp(puan, 0, 100);
        if (oneriler.Count == 0)
            oneriler.Add("Temel sistem güvenlik kontrollerinin tamamı sağlanmış görünüyor.");

        return new AnalizSonucu
        {
            AnalizTuru = Tur,
            OzetGirdi = $"{seciliAnahtarlar.Count}/{StandartKontroller.Count} güvenlik kontrolü aktif",
            GuvenlikPuani = puan,
            RiskSeviyesi = PuandanRiskSeviyesiBelirle(puan),
            EkBilgi = $"Uyumluluk Skoru: %{puan}",
            Bulgular = bulgular,
            Oneriler = oneriler
        };
    }
}
