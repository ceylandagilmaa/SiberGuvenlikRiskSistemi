using SiberGuvenlik.Core.Enums;

namespace SiberGuvenlik.Core.Models;

/// <summary>
/// C# analiz motorlarının ürettiği ayrıntılı analiz çıktısını taşır.
/// </summary>
public class AnalizSonucu
{
    public AnalizTuru AnalizTuru { get; set; }
    public string OzetGirdi { get; set; } = string.Empty;

    /// <summary>
    /// 0 (Çok zayıf / yüksek risk) ile 100 (Güvenli) arası güvenlik puanı.
    /// </summary>
    public int GuvenlikPuani { get; set; }

    public RiskSeviyesi RiskSeviyesi { get; set; }
    public string EkBilgi { get; set; } = string.Empty;
    public List<string> Bulgular { get; set; } = new();
    public List<string> Oneriler { get; set; } = new();
}
