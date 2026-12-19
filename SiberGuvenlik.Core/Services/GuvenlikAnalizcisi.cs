using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Exceptions;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.Core.Services;

/// <summary>
/// Tüm siber güvenlik analiz motorlarının kalıtım aldığı soyut temel sınıf (OOP Kalıtım & Çok Biçimlilik).
/// </summary>
public abstract class GuvenlikAnalizcisi
{
    public abstract AnalizTuru Tur { get; }
    public abstract string MotorAdi { get; }

    /// <summary>
    /// Verilen girdiyi analiz ederek puan, risk seviyesi, bulgu ve önerileri döndürür.
    /// </summary>
    public abstract AnalizSonucu AnalizEt(string girdi);

    protected static void GirdiyiDogrula(string girdi, string alanAdi)
    {
        if (string.IsNullOrWhiteSpace(girdi))
            throw new GuvenlikDogrulamaException($"{alanAdi} analiz için boş bırakılamaz.");
    }

    protected static RiskSeviyesi PuandanRiskSeviyesiBelirle(int guvenlikPuani)
    {
        return guvenlikPuani switch
        {
            >= 80 => RiskSeviyesi.Dusuk,
            >= 55 => RiskSeviyesi.Orta,
            >= 30 => RiskSeviyesi.Yuksek,
            _ => RiskSeviyesi.Kritik
        };
    }

    protected static string MetniMaskele(string metin, int gorunenKarakter = 2)
    {
        if (string.IsNullOrEmpty(metin))
            return string.Empty;

        if (metin.Length <= gorunenKarakter * 2)
            return new string('*', metin.Length) + $" ({metin.Length} karakter)";

        return $"{metin[..gorunenKarakter]}{new string('*', Math.Min(8, metin.Length - gorunenKarakter * 2))}{metin[^gorunenKarakter..]} ({metin.Length} karakter)";
    }
}
