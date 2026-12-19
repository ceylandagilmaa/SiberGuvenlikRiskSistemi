using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Enums;

namespace SiberGuvenlik.Core.Models;

/// <summary>
/// Dashboard ekranı için hesaplanan özet KPI ve grafik verilerini taşır.
/// </summary>
public class DashboardOzeti
{
    public int ToplamVarlik { get; set; }
    public int ToplamRisk { get; set; }
    public int AcikYuksekVeKritikRisk { get; set; }
    public int CozulenRisk { get; set; }
    public int GenelGuvenlikSkoru { get; set; }
    public double OrtalamaFarkindalikPuani { get; set; }

    public Dictionary<RiskSeviyesi, int> RiskSeviyeDagilimi { get; set; } = new();
    public Dictionary<string, int> KategoriRiskDagilimi { get; set; } = new();
    public List<RiskKaydi> OncelikliRiskler { get; set; } = new();
}
