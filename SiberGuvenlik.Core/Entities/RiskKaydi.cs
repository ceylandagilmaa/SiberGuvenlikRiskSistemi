using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Exceptions;

namespace SiberGuvenlik.Core.Entities;

/// <summary>
/// Bir varlık üzerinde tespit edilen güvenlik riskini ve matris skorlamasını temsil eder.
/// </summary>
public class RiskKaydi : BaseEntity
{
    private string _baslik = string.Empty;
    private int _olasilik = 3;
    private int _etki = 3;

    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GuvenlikDogrulamaException("Risk başlığı boş bırakılamaz.");
            _baslik = value.Trim();
        }
    }

    public string Aciklama { get; set; } = string.Empty;

    /// <summary>
    /// 1-5 arası gerçekleşme olasılığı.
    /// </summary>
    public int Olasilik
    {
        get => _olasilik;
        set
        {
            if (value < 1 || value > 5)
                throw new GuvenlikDogrulamaException("Olasılık değeri 1 ile 5 arasında olmalıdır.");
            _olasilik = value;
            RiskMatrisiniGuncelle();
        }
    }

    /// <summary>
    /// 1-5 arası etki şiddeti.
    /// </summary>
    public int Etki
    {
        get => _etki;
        set
        {
            if (value < 1 || value > 5)
                throw new GuvenlikDogrulamaException("Etki değeri 1 ile 5 arasında olmalıdır.");
            _etki = value;
            RiskMatrisiniGuncelle();
        }
    }

    /// <summary>
    /// Olasılık x Etki çarpımı (1-25).
    /// </summary>
    public int RiskSkoru { get; private set; } = 9;

    public RiskSeviyesi Seviye { get; private set; } = RiskSeviyesi.Orta;

    public RiskDurumu Durum { get; set; } = RiskDurumu.Acik;

    public string CozumOnerisi { get; set; } = string.Empty;

    public int VarlikId { get; set; }
    public Varlik? Varlik { get; set; }

    public int RiskKategorisiId { get; set; }
    public RiskKategorisi? RiskKategorisi { get; set; }

    public RiskKaydi()
    {
        RiskMatrisiniGuncelle();
    }

    /// <summary>
    /// Olasılık ve etki değerlerine göre risk skorunu ve seviyesini yeniden hesaplar.
    /// </summary>
    public void RiskMatrisiniGuncelle()
    {
        RiskSkoru = _olasilik * _etki;
        Seviye = RiskSkoru switch
        {
            >= 16 => RiskSeviyesi.Kritik,
            >= 10 => RiskSeviyesi.Yuksek,
            >= 5 => RiskSeviyesi.Orta,
            _ => RiskSeviyesi.Dusuk
        };
    }
}
