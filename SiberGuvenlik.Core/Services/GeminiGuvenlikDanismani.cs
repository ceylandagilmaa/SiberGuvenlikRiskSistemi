using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using SiberGuvenlik.Core.Interfaces;

namespace SiberGuvenlik.Core.Services;

/// <summary>
/// Google Gemini API üzerinden siber güvenlik riskleri için Türkçe aksiyon önerileri üretir.
/// API anahtarı yoksa veya erişim başarısızsa yerel kural tabanlı güvenli yanıt döndürür.
/// </summary>
public class GeminiGuvenlikDanismani : IYZGuvenlikDanismani
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromSeconds(25)
    };

    private const string VarsayilanModel = "gemini-2.5-flash";

    public async Task<(bool Basarili, string Mesaj)> BaglantiTestEtAsync(string? apiAnahtari = null)
    {
        string? apiKey = CozumleApiAnahtari(apiAnahtari);
        if (string.IsNullOrWhiteSpace(apiKey))
            return (false, "API anahtarı bulunamadı. Anahtar girmeden yerel C# öneri motoru çalışır.");

        try
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{VarsayilanModel}:generateContent?key={Uri.EscapeDataString(apiKey)}";
            var payload = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = "Sadece 'Bağlantı başarılı' yaz." } } }
                }
            };

            using var response = await Http.PostAsJsonAsync(url, payload);
            string body = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return (true, $"Canlı Gemini API ({VarsayilanModel}) bağlantısı başarılı!");

            return (false, $"Gemini API HTTP {(int)response.StatusCode} hatası döndürdü: {body}");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı testi başarısız: {ex.Message}");
        }
    }

    public async Task<string> RiskTavsiyesiUretAsync(string baslik, string baglamMetni, string? apiAnahtari = null)
    {
        string prompt = $"""
            Sen bir kurumsal ve kişisel siber güvenlik savunma danışmanısın.
            Aşağıdaki güvenlik riski veya şüpheli bulgu için Türkçe, kısa ve uygulanabilir bir yanıt ver:
            1) Neden Riskli? (2-3 cümle)
            2) Hemen Atılacak İlk 3 Adım (madde madde)
            3) Uzun Vadeli Önlem (1-2 cümle)

            Risk Başlığı: {baslik}
            Detay / Bağlam: {baglamMetni}
            """;

        return await GeminiCagirVeyaYerelUretAsync(prompt, baslik, baglamMetni, apiAnahtari);
    }

    public async Task<string> SerbestSoruYanitlaAsync(string soru, string? apiAnahtari = null)
    {
        if (string.IsNullOrWhiteSpace(soru))
            return "Lütfen danışmana sormak istediğiniz bir siber güvenlik sorusu veya şüpheli senaryo yazın.";

        string prompt = $"""
            Sen bir Siber Güvenlik Analizi ve Risk Farkındalığı asistanısın.
            Sadece savunma, farkındalık ve güvenli yapılandırma odaklı, net ve Türkçe yanıt ver:

            Kullanıcı Sorusu: {soru}
            """;

        return await GeminiCagirVeyaYerelUretAsync(prompt, "Genel Güvenlik Sorusu", soru, apiAnahtari);
    }

    private static async Task<string> GeminiCagirVeyaYerelUretAsync(
        string prompt,
        string baslik,
        string baglam,
        string? verilenAnahtar)
    {
        string? apiKey = CozumleApiAnahtari(verilenAnahtar);
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return YerelYedekOneriUret(baslik, baglam,
                "Not: Canlı Gemini yapay zeka yanıtı için yukarıdaki alana API anahtarı girebilirsiniz (veya GEMINI_API_KEY ortam değişkeni tanımlayabilirsiniz). Şu an yerel C# kural tabanlı danışman özeti gösteriliyor:");
        }

        try
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{VarsayilanModel}:generateContent?key={Uri.EscapeDataString(apiKey)}";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            using var response = await Http.PostAsJsonAsync(url, payload);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return YerelYedekOneriUret(baslik, baglam,
                    $"Not: Gemini API HTTP {(int)response.StatusCode} yanıtı döndürdü. Yerel C# kural tabanlı öneri gösteriliyor:");
            }

            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("candidates", out var candidates) &&
                candidates.GetArrayLength() > 0 &&
                candidates[0].TryGetProperty("content", out var content) &&
                content.TryGetProperty("parts", out var parts) &&
                parts.GetArrayLength() > 0 &&
                parts[0].TryGetProperty("text", out var textElem))
            {
                string? yanit = textElem.GetString();
                if (!string.IsNullOrWhiteSpace(yanit))
                    return yanit.Trim();
            }

            return YerelYedekOneriUret(baslik, baglam,
                "Not: API yanıtı boş döndüğü için yerel C# kural tabanlı öneri gösteriliyor:");
        }
        catch (Exception ex)
        {
            return YerelYedekOneriUret(baslik, baglam,
                $"Not: Bulut yapay zeka servisine bağlanılamadı ({ex.Message}). Yerel C# kural tabanlı öneri gösteriliyor:");
        }
    }

    private static string? CozumleApiAnahtari(string? verilenAnahtar)
    {
        if (!string.IsNullOrWhiteSpace(verilenAnahtar))
            return verilenAnahtar.Trim();

        string? envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (!string.IsNullOrWhiteSpace(envKey))
            return envKey.Trim();

        string yerelAyarYolu = Path.Combine(AppContext.BaseDirectory, "appsettings.local.json");
        if (File.Exists(yerelAyarYolu))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(yerelAyarYolu));
                if (doc.RootElement.TryGetProperty("GeminiApiKey", out var prop))
                    return prop.GetString()?.Trim();
            }
            catch
            {
                // Bozuk yerel yapılandırma dosyası uygulamayı durdurmamalı.
            }
        }

        return null;
    }

    private static string YerelYedekOneriUret(string baslik, string baglam, string ustNot)
    {
        string birlesik = $"{baslik} {baglam}".ToLowerInvariant();
        var sb = new StringBuilder();
        sb.AppendLine(ustNot);
        sb.AppendLine();
        sb.AppendLine($"### Konu: {baslik}");

        if (birlesik.Contains("parola") || birlesik.Contains("şifre") || birlesik.Contains("sifre"))
        {
            sb.AppendLine("1. **Neden Riskli?** Zayıf veya tekrar kullanılan parolalar sözlük ve credential stuffing saldırılarıyla dakikalar içinde ele geçirilebilir.");
            sb.AppendLine("2. **İlk 3 Adım:**\n   - En az 12–16 karakterli, benzersiz bir parola cümlesi belirleyin.\n   - İki Aşamalı Doğrulama (2FA) açın.\n   - Parolalarınızı güvenilir bir parola yöneticisinde saklayın.");
        }
        else if (birlesik.Contains("oltalama") || birlesik.Contains("phishing") || birlesik.Contains("link") || birlesik.Contains("e-posta"))
        {
            sb.AppendLine("1. **Neden Riskli?** Oltalama iletileri sahte giriş sayfaları üzerinden oturum bilgilerinizi ve onay kodlarınızı çalmayı hedefler.");
            sb.AppendLine("2. **İlk 3 Adım:**\n   - İletideki bağlantıya tıklamadan gönderici alan adını doğrulayın.\n   - Şüpheli siteye bilgi girdiyseniz ilgili hesabın parolasını hemen değiştirip tüm oturumları kapatın.\n   - İletiyi spam/oltalama olarak bildirin.");
        }
        else
        {
            sb.AppendLine("1. **Neden Riskli?** Açık bırakılan yapılandırma ve farkındalık zafiyetleri sistemin yetkisiz erişime maruz kalma olasılığını yükseltir.");
            sb.AppendLine("2. **İlk 3 Adım:**\n   - Etkilenen varlıkta işletim sistemi ve yazılım güncellemelerini tamamlayın.\n   - Gereksiz servis/portları kapatın ve güvenlik duvarını doğrulayın.\n   - Kritik verilerin güncel çevrimdışı yedeğini alın.");
        }

        sb.AppendLine("3. **Uzun Vadeli Önlem:** Bu kontrolü düzenli aralıklarla Risk Yönetimi ekranından takip ederek durumunu 'Çözüldü' olarak güncelleyin.");
        return sb.ToString();
    }
}


