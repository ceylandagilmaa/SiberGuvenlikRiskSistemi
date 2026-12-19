using SiberGuvenlik.Core.Enums;

namespace SiberGuvenlik.Core.Entities;

/// <summary>
/// C# analiz motorları tarafından yapılan parola, oltalama ve sistem taramalarının kayıt özeti.
/// </summary>
public class AnalizGecmisi : BaseEntity
{
    public AnalizTuru AnalizTuru { get; set; }

    /// <summary>
    /// Gizlilik gereği ham parola değil maskelenmiş/kısaltılmış girdi özeti tutulur.
    /// </summary>
    public string OzetGirdi { get; set; } = string.Empty;

    /// <summary>
    /// 0-100 arası güvenlik veya risk skoru.
    /// </summary>
    public int Skor { get; set; }

    public RiskSeviyesi RiskSeviyesi { get; set; }

    public string Bulgular { get; set; } = string.Empty;

    public int? VarlikId { get; set; }
    public Varlik? Varlik { get; set; }
}
