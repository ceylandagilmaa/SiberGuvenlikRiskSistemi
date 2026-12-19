using SiberGuvenlik.Core.Exceptions;

namespace SiberGuvenlik.Core.Entities;

/// <summary>
/// Risk kayıtlarının gruplandığı güvenlik kategorisini temsil eder.
/// </summary>
public class RiskKategorisi : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GuvenlikDogrulamaException("Kategori adı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    public string Aciklama { get; set; } = string.Empty;

    public ICollection<RiskKaydi> RiskKayitlari { get; set; } = new List<RiskKaydi>();

    public override string ToString() => Ad;
}
