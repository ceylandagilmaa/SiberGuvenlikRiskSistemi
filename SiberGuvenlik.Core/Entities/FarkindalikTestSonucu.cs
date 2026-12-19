using SiberGuvenlik.Core.Exceptions;

namespace SiberGuvenlik.Core.Entities;

/// <summary>
/// Siber güvenlik farkındalık testinin kullanıcı bazlı sonuç kaydını temsil eder.
/// </summary>
public class FarkindalikTestSonucu : BaseEntity
{
    private string _katilimciAdi = "Kullanıcı";

    public string KatilimciAdi
    {
        get => _katilimciAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GuvenlikDogrulamaException("Katılımcı adı boş bırakılamaz.");
            _katilimciAdi = value.Trim();
        }
    }

    public int DogruSayisi { get; set; }
    public int ToplamSoru { get; set; }
    public int Puan { get; set; }
    public string SeviyeRozeti { get; set; } = string.Empty;
}
