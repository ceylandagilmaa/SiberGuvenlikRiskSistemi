using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Exceptions;

namespace SiberGuvenlik.Core.Entities;

/// <summary>
/// Siber güvenlik risk analizine tabi tutulan bilgi varlığını (PC, sunucu, hesap vb.) temsil eder.
/// </summary>
public class Varlik : BaseEntity
{
    private string _ad = string.Empty;
    private int _kritiklikDerecesi = 3;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GuvenlikDogrulamaException("Varlık adı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    public VarlikTuru Tur { get; set; } = VarlikTuru.KisiselBilgisayar;

    /// <summary>
    /// 1 (Çok Düşük) ile 5 (Çok Kritik) arasında varlık önem derecesi.
    /// </summary>
    public int KritiklikDerecesi
    {
        get => _kritiklikDerecesi;
        set
        {
            if (value < 1 || value > 5)
                throw new GuvenlikDogrulamaException("Kritiklik derecesi 1 ile 5 arasında olmalıdır.");
            _kritiklikDerecesi = value;
        }
    }

    public string Sahip { get; set; } = "Varsayılan Kullanıcı";
    public string Aciklama { get; set; } = string.Empty;

    public ICollection<RiskKaydi> RiskKayitlari { get; set; } = new List<RiskKaydi>();
    public ICollection<AnalizGecmisi> AnalizGecmisleri { get; set; } = new List<AnalizGecmisi>();

    public override string ToString() => $"{Ad} ({Tur})";
}
