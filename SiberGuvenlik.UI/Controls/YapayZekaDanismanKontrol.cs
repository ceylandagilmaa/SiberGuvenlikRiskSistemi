using System.IO;
using System.Text.Json;
using DevExpress.XtraEditors;
using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Interfaces;

namespace SiberGuvenlik.UI.Controls;

/// <summary>
/// Kayıtlı riskler veya serbest güvenlik soruları için Google Gemini yapay zeka danışmanı ekranı.
/// </summary>
public class YapayZekaDanismanKontrol : XtraUserControl
{
    private readonly IRiskYonetimServisi _riskServisi;
    private readonly IYZGuvenlikDanismani _yzDanismani;

    private readonly TextEdit _txtApiAnahtari = new();
    private readonly SimpleButton _btnAnahtarKaydet = new();
    private readonly SimpleButton _btnBaglantiTest = new();
    private readonly LabelControl _lblDurum = new();

    private readonly LookUpEdit _lkpRiskSec = new();
    private readonly SimpleButton _btnRiskAnalizEt = new();
    private readonly SimpleButton _btnTumRiskleriOzetle = new();
    private readonly MemoEdit _txtSoru = new();
    private readonly SimpleButton _btnSoruSor = new();
    private readonly MemoEdit _txtYanit = new();

    private List<RiskKaydi> _riskler = new();

    public YapayZekaDanismanKontrol(IRiskYonetimServisi riskServisi, IYZGuvenlikDanismani yzDanismani)
    {
        _riskServisi = riskServisi;
        _yzDanismani = yzDanismani;
        BilesenleriHazirla();
        YerelAnahtariYukle();
        DurumEtiketiniGuncelle();
    }

    private void BilesenleriHazirla()
    {
        Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 5,
            ColumnCount = 1
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84)); // API anahtarı + durum
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62)); // Risk seçimi
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108)); // Serbest soru
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44)); // Aksiyon butonları
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Yanıt

        // 1. API Key Satırı (GitHub'a yüklenmeyen appsettings.local.json'a kaydedilir)
        var apiGrup = new GroupControl
        {
            Text = "Google Gemini API Anahtarı (Yerel Saklanır, Repoya Yüklenmez)",
            Dock = DockStyle.Fill
        };
        var apiPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(4)
        };
        apiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        apiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        apiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135));
        apiPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        apiPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));

        _txtApiAnahtari.Dock = DockStyle.Fill;
        _txtApiAnahtari.Properties.UseSystemPasswordChar = true;
        _txtApiAnahtari.Properties.NullValuePrompt = "AIza... (Boş bırakılırsa yerel C# öneri motoru çalışır)";

        _btnAnahtarKaydet.Text = "Yerel Kaydet";
        _btnAnahtarKaydet.Dock = DockStyle.Fill;
        _btnAnahtarKaydet.Click += (_, _) => YerelAnahtariKaydet();

        _btnBaglantiTest.Text = "Bağlantıyı Test Et";
        _btnBaglantiTest.Dock = DockStyle.Fill;
        _btnBaglantiTest.Click += async (_, _) => await BaglantiyiTestEtAsync();

        _lblDurum.Dock = DockStyle.Fill;
        _lblDurum.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        apiPanel.Controls.Add(_txtApiAnahtari, 0, 0);
        apiPanel.Controls.Add(_btnAnahtarKaydet, 1, 0);
        apiPanel.Controls.Add(_btnBaglantiTest, 2, 0);
        apiPanel.Controls.Add(_lblDurum, 0, 1);
        apiPanel.SetColumnSpan(_lblDurum, 3);
        apiGrup.Controls.Add(apiPanel);
        layout.Controls.Add(apiGrup, 0, 0);

        // 2. Kayıtlı Riskten Analiz
        var riskGrup = new GroupControl { Text = "Kayıtlı Riskler İçin Yapay Zeka Çözüm Planı", Dock = DockStyle.Fill };
        var riskPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(4)
        };
        riskPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        riskPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195));
        riskPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 215));

        _lkpRiskSec.Dock = DockStyle.Fill;
        _lkpRiskSec.Properties.DisplayMember = "Baslik";
        _lkpRiskSec.Properties.ValueMember = "Id";
        _lkpRiskSec.Properties.NullText = "Veritabanından bir risk seçin...";

        _btnRiskAnalizEt.Text = "Seçili Riski Yorumla";
        _btnRiskAnalizEt.Dock = DockStyle.Fill;
        _btnRiskAnalizEt.Click += async (_, _) => await SeciliRiskiAnalizEtAsync();

        _btnTumRiskleriOzetle.Text = "Açık Riskleri Özetle";
        _btnTumRiskleriOzetle.Dock = DockStyle.Fill;
        _btnTumRiskleriOzetle.Click += async (_, _) => await AcikRiskleriOzetleAsync();

        riskPanel.Controls.Add(_lkpRiskSec, 0, 0);
        riskPanel.Controls.Add(_btnRiskAnalizEt, 1, 0);
        riskPanel.Controls.Add(_btnTumRiskleriOzetle, 2, 0);
        riskGrup.Controls.Add(riskPanel);
        layout.Controls.Add(riskGrup, 0, 1);

        // 3. Serbest Soru
        var soruGrup = new GroupControl { Text = "Veya Siber Güvenlik Sorunuzu / Şüpheli Senaryoyu Yazın", Dock = DockStyle.Fill };
        _txtSoru.Dock = DockStyle.Fill;
        _txtSoru.Text = "Öğrenci projelerimde API anahtarlarını ve veritabanı bağlantılarını GitHub'da nasıl güvenle korumalıyım?";
        soruGrup.Controls.Add(_txtSoru);
        layout.Controls.Add(soruGrup, 0, 2);

        // 4. Sor butonu
        _btnSoruSor.Text = "Yapay Zeka Danışmanına Sor";
        _btnSoruSor.Width = 230;
        _btnSoruSor.Height = 34;
        _btnSoruSor.Click += async (_, _) => await SerbestSoruSorAsync();
        layout.Controls.Add(_btnSoruSor, 0, 3);

        // 5. Yanıt alanı
        var yanitGrup = new GroupControl { Text = "Yapay Zeka Güvenlik Danışmanı Yanıtı", Dock = DockStyle.Fill };
        _txtYanit.Dock = DockStyle.Fill;
        _txtYanit.Properties.ReadOnly = true;
        yanitGrup.Controls.Add(_txtYanit);
        layout.Controls.Add(yanitGrup, 0, 4);

        Controls.Add(layout);
    }

    public async Task RiskListesiniYukleAsync()
    {
        try
        {
            _riskler = await _riskServisi.RiskleriGetirAsync();
            _lkpRiskSec.Properties.DataSource = _riskler;
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Risk Listesi Yükleme Hatası");
        }
    }

    private async Task BaglantiyiTestEtAsync()
    {
        ButonDurumuAyarla(false);
        _lblDurum.Text = "Durum: Gemini API bağlantısı test ediliyor...";
        _lblDurum.Appearance.ForeColor = Color.DarkOrange;

        try
        {
            var (basarili, mesaj) = await _yzDanismani.BaglantiTestEtAsync(_txtApiAnahtari.Text);
            _lblDurum.Text = $"Durum: {mesaj}";
            _lblDurum.Appearance.ForeColor = basarili ? Color.FromArgb(16, 124, 16) : Color.FromArgb(197, 15, 31);
            ThemeHelper.BilgiGoster(mesaj, basarili ? "Bağlantı Başarılı" : "Bağlantı Uyarısı");
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Bağlantı Test Hatası");
        }
        finally
        {
            ButonDurumuAyarla(true);
        }
    }

    private async Task SeciliRiskiAnalizEtAsync()
    {
        if (_lkpRiskSec.EditValue is not int riskId)
        {
            ThemeHelper.BilgiGoster("Lütfen listeden bir risk seçin.");
            return;
        }

        var risk = _riskler.FirstOrDefault(r => r.Id == riskId);
        if (risk is null)
            return;

        await IslemCalistirAsync(async () =>
        {
            string baglam = $"Varlık: {risk.Varlik?.Ad}, Kategori: {risk.RiskKategorisi?.Ad}, Olasılık: {risk.Olasilik}/5, Etki: {risk.Etki}/5, Açıklama: {risk.Aciklama}";
            return await _yzDanismani.RiskTavsiyesiUretAsync(risk.Baslik, baglam, _txtApiAnahtari.Text);
        });
    }

    private async Task AcikRiskleriOzetleAsync()
    {
        var aciklar = _riskler
            .Where(r => r.Durum == RiskDurumu.Acik || r.Durum == RiskDurumu.Inceleniyor)
            .OrderByDescending(r => r.RiskSkoru)
            .Take(8)
            .ToList();

        if (aciklar.Count == 0)
        {
            ThemeHelper.BilgiGoster("Şu an açık veya incelenen bir risk kaydı bulunmuyor.");
            return;
        }

        string ozetListe = string.Join("\n", aciklar.Select(r =>
            $"- [{r.Seviye} | Skor: {r.RiskSkoru}] {r.Baslik} (Varlık: {r.Varlik?.Ad ?? "-"})"));

        await IslemCalistirAsync(async () =>
            await _yzDanismani.RiskTavsiyesiUretAsync(
                "Açık Risk Envanteri Önceliklendirme Özeti",
                $"Aşağıdaki açık riskleri öncelik sırasına koy ve ilk yapılacak aksiyonları özetle:\n{ozetListe}",
                _txtApiAnahtari.Text));
    }

    private async Task SerbestSoruSorAsync()
    {
        await IslemCalistirAsync(async () =>
            await _yzDanismani.SerbestSoruYanitlaAsync(_txtSoru.Text, _txtApiAnahtari.Text));
    }

    private async Task IslemCalistirAsync(Func<Task<string>> islem)
    {
        try
        {
            ButonDurumuAyarla(false);
            _txtYanit.Text = "Analiz hazırlanıyor, lütfen bekleyin...";

            string sonuc = await islem();
            _txtYanit.Text = sonuc.Replace("\n", Environment.NewLine);
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Yapay Zeka Servis Hatası");
        }
        finally
        {
            ButonDurumuAyarla(true);
        }
    }

    private void ButonDurumuAyarla(bool aktif)
    {
        _btnBaglantiTest.Enabled = aktif;
        _btnRiskAnalizEt.Enabled = aktif;
        _btnTumRiskleriOzetle.Enabled = aktif;
        _btnSoruSor.Enabled = aktif;
    }

    private void DurumEtiketiniGuncelle()
    {
        bool anahtarVar = !string.IsNullOrWhiteSpace(_txtApiAnahtari.Text) ||
                          !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GEMINI_API_KEY"));

        if (anahtarVar)
        {
            _lblDurum.Text = "Durum: API anahtarı tanımlı — 'Bağlantıyı Test Et' ile doğrulayabilirsiniz.";
            _lblDurum.Appearance.ForeColor = Color.FromArgb(0, 120, 212);
        }
        else
        {
            _lblDurum.Text = "Durum: Anahtar girilmedi (Yerel C# öneri motoru aktif; canlı yanıt için Gemini API anahtarı girin).";
            _lblDurum.Appearance.ForeColor = Color.Gray;
        }
    }

    private void YerelAnahtariYukle()
    {
        string yol = Path.Combine(AppContext.BaseDirectory, "appsettings.local.json");
        if (!File.Exists(yol))
            return;

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(yol));
            if (doc.RootElement.TryGetProperty("GeminiApiKey", out var prop))
                _txtApiAnahtari.Text = prop.GetString() ?? string.Empty;
        }
        catch
        {
            // Geçersiz JSON varsa sessizce yoksay.
        }
    }

    private void YerelAnahtariKaydet()
    {
        try
        {
            string yol = Path.Combine(AppContext.BaseDirectory, "appsettings.local.json");
            var icerik = JsonSerializer.Serialize(new { GeminiApiKey = _txtApiAnahtari.Text.Trim() },
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(yol, icerik);
            DurumEtiketiniGuncelle();
            ThemeHelper.BilgiGoster("API anahtarı yalnızca yerel çıktı klasörüne (appsettings.local.json) kaydedildi.");
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Anahtar Kaydetme Hatası");
        }
    }
}
