using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Exceptions;
using SiberGuvenlik.Core.Interfaces;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.Core.Services;

/// <summary>
/// Varlık, risk kayıtları, analiz geçmişi ve dashboard istatistiklerini yöneten iş mantığı servisi.
/// </summary>
public class RiskYonetimServisi : IRiskYonetimServisi
{
    private readonly IRepository<Varlik> _varlikRepo;
    private readonly IRepository<RiskKategorisi> _kategoriRepo;
    private readonly IRepository<RiskKaydi> _riskRepo;
    private readonly IRepository<AnalizGecmisi> _analizRepo;
    private readonly IRepository<FarkindalikTestSonucu> _testRepo;

    public RiskYonetimServisi(
        IRepository<Varlik> varlikRepo,
        IRepository<RiskKategorisi> kategoriRepo,
        IRepository<RiskKaydi> riskRepo,
        IRepository<AnalizGecmisi> analizRepo,
        IRepository<FarkindalikTestSonucu> testRepo)
    {
        _varlikRepo = varlikRepo;
        _kategoriRepo = kategoriRepo;
        _riskRepo = riskRepo;
        _analizRepo = analizRepo;
        _testRepo = testRepo;
    }

    public async Task<List<Varlik>> VarliklariGetirAsync()
    {
        var liste = await _varlikRepo.TumunuGetirAsync();
        return liste.OrderByDescending(v => v.KritiklikDerecesi).ThenBy(v => v.Ad).ToList();
    }

    public async Task<Varlik> VarlikEkleAsync(Varlik varlik)
    {
        if (varlik is null)
            throw new GuvenlikDogrulamaException("Varlık bilgisi boş olamaz.");

        return await _varlikRepo.EkleAsync(varlik);
    }

    public async Task VarlikSilAsync(int id)
    {
        var mevcutRiskler = (await _riskRepo.TumunuGetirAsync()).Where(r => r.VarlikId == id).ToList();
        if (mevcutRiskler.Count > 0)
            throw new GuvenlikDogrulamaException("Bu varlığa bağlı risk kayıtları var. Önce ilgili riskleri silin.");

        await _varlikRepo.SilAsync(id);
    }

    public async Task<List<RiskKategorisi>> KategorileriGetirAsync()
    {
        var liste = await _kategoriRepo.TumunuGetirAsync();
        return liste.OrderBy(k => k.Ad).ToList();
    }

    public async Task<List<RiskKaydi>> RiskleriGetirAsync()
    {
        var riskler = await _riskRepo.TumunuGetirAsync();
        var varlikSozluk = (await _varlikRepo.TumunuGetirAsync()).ToDictionary(v => v.Id);
        var kategoriSozluk = (await _kategoriRepo.TumunuGetirAsync()).ToDictionary(k => k.Id);

        foreach (var risk in riskler)
        {
            risk.RiskMatrisiniGuncelle();
            if (risk.Varlik is null && varlikSozluk.TryGetValue(risk.VarlikId, out var varlik))
                risk.Varlik = varlik;
            if (risk.RiskKategorisi is null && kategoriSozluk.TryGetValue(risk.RiskKategorisiId, out var kat))
                risk.RiskKategorisi = kat;
        }

        return riskler
            .OrderByDescending(r => r.RiskSkoru)
            .ThenByDescending(r => r.OlusturmaTarihi)
            .ToList();
    }

    public async Task<RiskKaydi> RiskEkleAsync(RiskKaydi risk)
    {
        if (risk is null)
            throw new GuvenlikDogrulamaException("Risk kaydı boş olamaz.");
        if (risk.VarlikId <= 0)
            throw new GuvenlikDogrulamaException("Lütfen bir varlık seçin.");
        if (risk.RiskKategorisiId <= 0)
            throw new GuvenlikDogrulamaException("Lütfen bir risk kategorisi seçin.");

        risk.RiskMatrisiniGuncelle();
        return await _riskRepo.EkleAsync(risk);
    }

    public async Task RiskGuncelleAsync(RiskKaydi risk)
    {
        if (risk is null)
            throw new GuvenlikDogrulamaException("Güncellenecek risk kaydı bulunamadı.");

        risk.RiskMatrisiniGuncelle();
        await _riskRepo.GuncelleAsync(risk);
    }

    public async Task RiskSilAsync(int id) => await _riskRepo.SilAsync(id);

    public async Task<List<AnalizGecmisi>> AnalizGecmisiniGetirAsync()
    {
        var gecmis = await _analizRepo.TumunuGetirAsync();
        return gecmis.OrderByDescending(a => a.OlusturmaTarihi).ToList();
    }

    public async Task<AnalizGecmisi> AnalizKaydetAsync(AnalizSonucu sonuc, int? varlikId = null)
    {
        var kayit = new AnalizGecmisi
        {
            AnalizTuru = sonuc.AnalizTuru,
            OzetGirdi = sonuc.OzetGirdi,
            Skor = sonuc.GuvenlikPuani,
            RiskSeviyesi = sonuc.RiskSeviyesi,
            Bulgular = string.Join(" | ", sonuc.Bulgular),
            VarlikId = varlikId
        };

        return await _analizRepo.EkleAsync(kayit);
    }

    public async Task<DashboardOzeti> DashboardOzetiGetirAsync()
    {
        var varliklar = await VarliklariGetirAsync();
        var riskler = await RiskleriGetirAsync();
        var testler = await _testRepo.TumunuGetirAsync();

        var acikRiskler = riskler
            .Where(r => r.Durum == RiskDurumu.Acik || r.Durum == RiskDurumu.Inceleniyor)
            .ToList();

        var seviyeDagilimi = Enum.GetValues<RiskSeviyesi>()
            .ToDictionary(s => s, s => riskler.Count(r => r.Seviye == s));

        var kategoriDagilimi = riskler
            .GroupBy(r => r.RiskKategorisi?.Ad ?? "Diğer")
            .ToDictionary(g => g.Key, g => g.Count());

        // Genel güvenlik skoru hesabı: 100 üzerinden açık risklerin ağırlıklı cezası düşülür
        int cezaPuani = acikRiskler.Sum(r => r.Seviye switch
        {
            RiskSeviyesi.Kritik => 14,
            RiskSeviyesi.Yuksek => 9,
            RiskSeviyesi.Orta => 4,
            _ => 2
        });

        int genelSkor = riskler.Count == 0 ? 100 : Math.Clamp(100 - cezaPuani, 10, 100);

        return new DashboardOzeti
        {
            ToplamVarlik = varliklar.Count,
            ToplamRisk = riskler.Count,
            AcikYuksekVeKritikRisk = acikRiskler.Count(r => r.Seviye >= RiskSeviyesi.Yuksek),
            CozulenRisk = riskler.Count(r => r.Durum == RiskDurumu.Cozuldu),
            GenelGuvenlikSkoru = genelSkor,
            OrtalamaFarkindalikPuani = testler.Count > 0 ? Math.Round(testler.Average(t => t.Puan), 1) : 0,
            RiskSeviyeDagilimi = seviyeDagilimi,
            KategoriRiskDagilimi = kategoriDagilimi,
            OncelikliRiskler = acikRiskler.Take(6).ToList()
        };
    }
}
