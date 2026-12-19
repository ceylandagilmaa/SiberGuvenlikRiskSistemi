using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.Core.Services;

/// <summary>
/// Parolaların karakter çeşitliliği, Shannon/havuz entropisi, zayıf kalıp ve tahmini kırılma süresini hesaplar.
/// </summary>
public class ParolaGuvenlikAnalizcisi : GuvenlikAnalizcisi
{
    private static readonly HashSet<string> YayginParolalar = new(StringComparer.OrdinalIgnoreCase)
    {
        "123456", "12345678", "123456789", "password", "parola", "sifre", "qwerty",
        "admin", "admin123", "111111", "abc123", "letmein", "welcome", "123123", "000000"
    };

    private static readonly string[] KlavyeDizileri =
    {
        "qwerty", "asdf", "zxcv", "12345", "54321", "abcd", "98765"
    };

    public override AnalizTuru Tur => AnalizTuru.ParolaGuvenlik;
    public override string MotorAdi => "Parola Entropi ve Güç Analizcisi";

    public override AnalizSonucu AnalizEt(string girdi)
    {
        GirdiyiDogrula(girdi, "Parola");

        var bulgular = new List<string>();
        var oneriler = new List<string>();
        int puan = 0;

        bool kucukHarf = girdi.Any(char.IsLower);
        bool buyukHarf = girdi.Any(char.IsUpper);
        bool rakam = girdi.Any(char.IsDigit);
        bool sembol = girdi.Any(c => !char.IsLetterOrDigit(c));

        int havuzBoyutu = 0;
        if (kucukHarf) { havuzBoyutu += 26; puan += 12; }
        else { bulgular.Add("Küçük harf içermiyor."); oneriler.Add("En az bir küçük harf ekleyin."); }

        if (buyukHarf) { havuzBoyutu += 26; puan += 14; }
        else { bulgular.Add("Büyük harf içermiyor."); oneriler.Add("En az bir büyük harf ekleyin."); }

        if (rakam) { havuzBoyutu += 10; puan += 14; }
        else { bulgular.Add("Rakam içermiyor."); oneriler.Add("Tahmin edilebilirliği düşürmek için rakam ekleyin."); }

        if (sembol) { havuzBoyutu += 32; puan += 18; }
        else { bulgular.Add("Özel sembol (!@#$ vb.) içermiyor."); oneriler.Add("En az bir özel karakter ekleyin."); }

        // Uzunluk puanlaması
        if (girdi.Length >= 16) puan += 30;
        else if (girdi.Length >= 12) puan += 24;
        else if (girdi.Length >= 8) puan += 14;
        else
        {
            puan += 4;
            bulgular.Add($"Parola çok kısa ({girdi.Length} karakter).");
            oneriler.Add("Parolayı en az 12 karakter uzunluğunda seçin.");
        }

        // Benzersiz karakter oranı bonusu
        double benzersizOran = (double)girdi.Distinct().Count() / girdi.Length;
        if (benzersizOran >= 0.75) puan += 12;
        else
        {
            bulgular.Add("Tekrar eden karakter oranı yüksek.");
            oneriler.Add("Aynı karakteri art arda veya sık tekrarlamayın.");
        }

        // Zayıf kalıp cezaları
        if (YayginParolalar.Contains(girdi.Trim()))
        {
            puan = Math.Min(puan, 10);
            bulgular.Add("Çok yaygın bilinen zayıf parola listesinde yer alıyor!");
            oneriler.Add("Sözlük saldırılarına karşı benzersiz bir parola cümlesi kullanın.");
        }

        string kucukMetin = girdi.ToLowerInvariant();
        if (KlavyeDizileri.Any(k => kucukMetin.Contains(k, StringComparison.Ordinal)))
        {
            puan -= 20;
            bulgular.Add("Tahmin edilebilir klavye/sayı dizisi (örn. qwerty, 12345) tespit edildi.");
            oneriler.Add("Ardışık harf veya sayı dizilerinden kaçının.");
        }

        if (ArdisikTekrarVarMi(girdi))
        {
            puan -= 12;
            bulgular.Add("Üç veya daha fazla aynı karakter yan yana kullanılmış.");
        }

        puan = Math.Clamp(puan, 0, 100);

        // Havuz entropisi: L * log2(N)
        double entropiBit = havuzBoyutu > 0 ? girdi.Length * Math.Log2(havuzBoyutu) : 0;
        string kirilmaSuresi = TahminiKirilmaSuresi(entropiBit);

        if (bulgular.Count == 0)
            bulgular.Add("Belirgin bir yapısal zafiyet tespit edilmedi.");

        if (oneriler.Count == 0)
            oneriler.Add("Parolanız güçlü; farklı hesaplarda tekrar kullanmadığınızdan emin olun.");

        return new AnalizSonucu
        {
            AnalizTuru = Tur,
            OzetGirdi = MetniMaskele(girdi),
            GuvenlikPuani = puan,
            RiskSeviyesi = PuandanRiskSeviyesiBelirle(puan),
            EkBilgi = $"Entropi: {entropiBit:F1} bit | Tahmini kaba kuvvet kırılma süresi: {kirilmaSuresi}",
            Bulgular = bulgular,
            Oneriler = oneriler
        };
    }

    private static bool ArdisikTekrarVarMi(string metin)
    {
        for (int i = 0; i <= metin.Length - 3; i++)
        {
            if (metin[i] == metin[i + 1] && metin[i + 1] == metin[i + 2])
                return true;
        }
        return false;
    }

    private static string TahminiKirilmaSuresi(double entropiBit)
    {
        if (entropiBit < 28) return "Saniyeler içinde";
        if (entropiBit < 36) return "Birkaç dakika - saat";
        if (entropiBit < 50) return "Birkaç gün - ay";
        if (entropiBit < 65) return "Yıllar";
        if (entropiBit < 80) return "Yüzyıllar";
        return "Milyonlarca yıl (Çok güçlü)";
    }
}
