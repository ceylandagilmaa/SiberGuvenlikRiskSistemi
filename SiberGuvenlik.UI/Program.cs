using DevExpress.XtraEditors;
using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Services;
using SiberGuvenlik.Data;

namespace SiberGuvenlik.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.SetDPIAware();
        ThemeHelper.TemayiUygula(koyuTema: false);

        Application.ThreadException += (_, e) => ThemeHelper.HataGoster(e.Exception, "Uygulama Hatası");

        try
        {
            Func<AppDbContext> contextFactory = () => new AppDbContext();
            DatabaseInitializer.BaslatVeOrnekVeriEkleAsync(contextFactory).GetAwaiter().GetResult();

            var varlikRepo = new EfRepository<Varlik>(contextFactory);
            var kategoriRepo = new EfRepository<RiskKategorisi>(contextFactory);
            var riskRepo = new EfRepository<RiskKaydi>(contextFactory);
            var analizRepo = new EfRepository<AnalizGecmisi>(contextFactory);
            var testRepo = new EfRepository<FarkindalikTestSonucu>(contextFactory);

            var riskServisi = new RiskYonetimServisi(varlikRepo, kategoriRepo, riskRepo, analizRepo, testRepo);
            var testServisi = new FarkindalikTestServisi(testRepo);
            var yzDanismani = new GeminiGuvenlikDanismani();

            Application.Run(new AnaForm(riskServisi, testServisi, yzDanismani));
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Başlatma Hatası");
        }
    }
}
