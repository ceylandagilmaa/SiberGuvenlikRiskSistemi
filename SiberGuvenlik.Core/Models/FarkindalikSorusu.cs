namespace SiberGuvenlik.Core.Models;

/// <summary>
/// Siber güvenlik farkındalık testindeki bir senaryo sorusunu temsil eder.
/// </summary>
public class FarkindalikSorusu
{
    public int Id { get; set; }
    public string Kategori { get; set; } = string.Empty;
    public string Senaryo { get; set; } = string.Empty;
    public List<string> Secenekler { get; set; } = new();
    public int DogruSecenekIndeksi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}
