using System.Text.RegularExpressions;
using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.Core.Services;

/// <summary>
/// Şüpheli e-posta, SMS veya URL metinlerinde oltalama (phishing) göstergelerini kural tabanlı olarak analiz eder.
/// </summary>
public partial class OltalamaAnalizcisi : GuvenlikAnalizcisi
{
    private static readonly string[] AciliyetIfadeleri =
    {
        "hesabınız askıya alındı", "hemen doğrulayın", "son 24 saat", "acil",
        "şifrenizi güncelleyin", "kapatılacaktır", "ödül kazandınız", "ücretsiz",
        "faturanız ödenmedi", "verify your account", "suspended", "urgent action",
        "click here immediately", "kimlik doğrulama"
    };

    private static readonly string[] KisaltmaServisleri =
    {
        "bit.ly", "tinyurl.com", "t.co", "goo.gl", "cutt.ly", "rb.gy", "is.gd"
    };

    public override AnalizTuru Tur => AnalizTuru.OltalamaMetni;
    public override string MotorAdi => "Oltalama (Phishing) Ön Analiz Motoru";

    public override AnalizSonucu AnalizEt(string girdi)
    {
        GirdiyiDogrula(girdi, "İncelenecek metin veya URL");

        var bulgular = new List<string>();
        var oneriler = new List<string>();
        int riskPuani = 0; // 0 = güvenli, 100 = çok tehlikeli -> güvenlik puanına çevrilecek
        string kucuk = girdi.ToLowerInvariant();

        // 1. Sosyal mühendislik & aciliyet kelimeleri
        var yakalananIfadeler = AciliyetIfadeleri
            .Where(ifade => kucuk.Contains(ifade, StringComparison.Ordinal))
            .ToList();

        if (yakalananIfadeler.Count > 0)
        {
            riskPuani += Math.Min(45, yakalananIfadeler.Count * 15);
            bulgular.Add($"Aciliyet/korku tetikleyen ifadeler bulundu: {string.Join(", ", yakalananIfadeler)}");
            oneriler.Add("Acil işlem isteyen iletilere link üzerinden tıklamayın; resmi siteyi tarayıcıdan kendiniz açın.");
        }

        // 2. IP adresi içeren bağlantılar
        if (IpUrlRegex().IsMatch(kucuk))
        {
            riskPuani += 30;
            bulgular.Add("Alan adı yerine doğrudan IP adresi içeren bağlantı tespit edildi.");
            oneriler.Add("Kurumsal servisler giriş bağlantılarında ham IP adresi kullanmaz; bağlantıyı açmayın.");
        }

        // 3. Şifresiz HTTP bağlantıları
        if (kucuk.Contains("http://", StringComparison.Ordinal))
        {
            riskPuani += 15;
            bulgular.Add("Şifrelenmemiş (HTTP) bağlantı tespit edildi.");
            oneriler.Add("HTTPS olmayan sayfalarda kesinlikle parola veya kart bilgisi girmeyin.");
        }

        // 4. Kısaltılmış link kontrolü
        var kisaltma = KisaltmaServisleri.FirstOrDefault(s => kucuk.Contains(s, StringComparison.Ordinal));
        if (kisaltma is not null)
        {
            riskPuani += 20;
            bulgular.Add($"Hedef adresi gizleyen link kısaltma servisi tespit edildi ({kisaltma}).");
            oneriler.Add("Kısaltılmış linklerin gerçek hedefini görmeden tıklamayın.");
        }

        // 5. Punycode / Homograf alan adı kontrolü
        if (kucuk.Contains("xn--", StringComparison.Ordinal))
        {
            riskPuani += 25;
            bulgular.Add("Benzer görünümlü sahte alan adı (Punycode 'xn--') şüphesi var.");
            oneriler.Add("Alan adını harf harf doğrulayın.");
        }

        // 6. Hassas bilgi talebi
        if (kucuk.Contains("iban", StringComparison.Ordinal) ||
            kucuk.Contains("kart numara", StringComparison.Ordinal) ||
            kucuk.Contains("cvv", StringComparison.Ordinal) ||
            kucuk.Contains("tek kullanımlık kod", StringComparison.Ordinal) ||
            kucuk.Contains("otp", StringComparison.Ordinal))
        {
            riskPuani += 25;
            bulgular.Add("Kart bilgisi veya tek kullanımlık doğrulama kodu talebi içeriyor.");
            oneriler.Add("Hiçbir kurum SMS/e-posta ile CVV veya tek kullanımlık onay kodu istemez.");
        }

        riskPuani = Math.Clamp(riskPuani, 0, 100);
        int guvenlikPuani = 100 - riskPuani;

        if (bulgular.Count == 0)
        {
            bulgular.Add("Bilinen belirgin oltalama kalıbı tespit edilmedi.");
            oneriler.Add("Yine de gönderici e-posta adresinin alan adını her zaman kontrol edin.");
        }

        string ozet = girdi.Trim().ReplaceLineEndings(" ");
        if (ozet.Length > 60) ozet = ozet[..60] + "...";

        return new AnalizSonucu
        {
            AnalizTuru = Tur,
            OzetGirdi = ozet,
            GuvenlikPuani = guvenlikPuani,
            RiskSeviyesi = PuandanRiskSeviyesiBelirle(guvenlikPuani),
            EkBilgi = $"Oltalama Risk Oranı: %{riskPuani} ({bulgular.Count} bulgu)",
            Bulgular = bulgular,
            Oneriler = oneriler
        };
    }

    [GeneratedRegex(@"https?://\d{1,3}(\.\d{1,3}){3}")]
    private static partial Regex IpUrlRegex();
}
