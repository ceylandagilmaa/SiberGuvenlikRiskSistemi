using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.Core.Interfaces;

public interface IRiskYonetimServisi
{
    Task<List<Varlik>> VarliklariGetirAsync();
    Task<Varlik> VarlikEkleAsync(Varlik varlik);
    Task VarlikSilAsync(int id);

    Task<List<RiskKategorisi>> KategorileriGetirAsync();
    Task<List<RiskKaydi>> RiskleriGetirAsync();
    Task<RiskKaydi> RiskEkleAsync(RiskKaydi risk);
    Task RiskGuncelleAsync(RiskKaydi risk);
    Task RiskSilAsync(int id);

    Task<List<AnalizGecmisi>> AnalizGecmisiniGetirAsync();
    Task<AnalizGecmisi> AnalizKaydetAsync(AnalizSonucu sonuc, int? varlikId = null);

    Task<DashboardOzeti> DashboardOzetiGetirAsync();
}

public interface IFarkindalikTestServisi
{
    IReadOnlyList<FarkindalikSorusu> SorulariGetir();
    string RozetHesapla(int puan);
    Task<FarkindalikTestSonucu> SonucKaydetAsync(string katilimciAdi, int dogruSayisi, int toplamSoru);
    Task<List<FarkindalikTestSonucu>> GecmisSonuclariGetirAsync();
}

public interface IYZGuvenlikDanismani
{
    Task<(bool Basarili, string Mesaj)> BaglantiTestEtAsync(string? apiAnahtari = null);
    Task<string> RiskTavsiyesiUretAsync(string baslik, string baglamMetni, string? apiAnahtari = null);
    Task<string> SerbestSoruYanitlaAsync(string soru, string? apiAnahtari = null);
}
