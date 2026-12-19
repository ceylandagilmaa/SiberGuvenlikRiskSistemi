using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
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

        // Global hata yakalama: arayüz, arka plan görevleri ve diğer iş parçacıkları
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ThemeHelper.HataGoster(e.Exception, "Uygulama Hatası");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                ThemeHelper.HataGoster(ex, "Beklenmeyen Hata");
        };
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            ThemeHelper.HataGoster(e.Exception, "Arka Plan Hatası");
            e.SetObserved();
        };

        try
        {
            // Açılış ekranı: veritabanı hazırlanırken gösterilir
            SplashScreenManager.ShowDefaultWaitForm("Siber Güvenlik Analiz Sistemi", "Veritabanı hazırlanıyor...");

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

            var anaForm = new AnaForm(riskServisi, testServisi, yzDanismani);

            SplashScreenManager.CloseDefaultWaitForm();
            Application.Run(anaForm);
        }
        catch (Exception ex)
        {
            try { SplashScreenManager.CloseDefaultWaitForm(); } catch { }
            ThemeHelper.HataGoster(ex, "Başlatma Hatası");
        }
    }
}
