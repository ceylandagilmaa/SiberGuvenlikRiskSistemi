using System.IO;
using System.IO;
using System.Text.Json;
using DevExpress.XtraEditors;
using SiberGuvenlik.Core.Entities;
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
    private readonly LookUpEdit _lkpRiskSec = new();
    private readonly SimpleButton _btnRiskAnalizEt = new();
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
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); // API anahtarı
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); // Risk seçimi
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110)); // Serbest soru
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); // Soru butonu
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Yanıt

        // 1. API Key Satırı (GitHub'a yüklenmeyen appsettings.local.json'a kaydedilir)
        var apiGrup = new GroupControl { Text = "Google Gemini API Anahtarı (İsteğe Bağlı — Yerel Saklanır, Repoya Yüklenmez)", Dock = DockStyle.Fill };
        var apiPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(4) };
        apiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        apiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

        _txtApiAnahtari.Dock = DockStyle.Fill;
        _txtApiAnahtari.Properties.UseSystemPasswordChar = true;
        _txtApiAnahtari.Properties.NullValuePrompt = "AIza... (Boş bırakılırsa yerel C# öneri motoru çalışır)";

        _btnAnahtarKaydet.Text = "Yerel Kaydet";
        _btnAnahtarKaydet.Dock = DockStyle.Fill;
        _btnAnahtarKaydet.Click += (_, _) => YerelAnahtariKaydet();

        apiPanel.Controls.Add(_txtApiAnahtari, 0, 0);
        apiPanel.Controls.Add(_btnAnahtarKaydet, 1, 0);
        apiGrup.Controls.Add(apiPanel);
        layout.Controls.Add(apiGrup, 0, 0);

        // 2. Kayıtlı Riskten Analiz
        var riskGrup = new GroupControl { Text = "Kayıtlı Bir Risk İçin Yapay Zeka Çözüm Planı Üret", Dock = DockStyle.Fill };
        var riskPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(4) };
        riskPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        riskPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));

        _lkpRiskSec.Dock = DockStyle.Fill;
        _lkpRiskSec.Properties.DisplayMember = "Baslik";
        _lkpRiskSec.Properties.ValueMember = "Id";
        _lkpRiskSec.Properties.NullText = "Veritabanından bir risk seçin...";

        _btnRiskAnalizEt.Text = "Seçili Riski YZ ile Yorumla";
        _btnRiskAnalizEt.Dock = DockStyle.Fill;
        _btnRiskAnalizEt.Click += async (_, _) => await SeciliRiskiAnalizEtAsync();

        riskPanel.Controls.Add(_lkpRiskSec, 0, 0);
        riskPanel.Controls.Add(_btnRiskAnalizEt, 1, 0);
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

    private async Task SerbestSoruSorAsync()
    {
        await IslemCalistirAsync(async () =>
            await _yzDanismani.SerbestSoruYanitlaAsync(_txtSoru.Text, _txtApiAnahtari.Text));
    }

    private async Task IslemCalistirAsync(Func<Task<string>> islem)
    {
        try
        {
            _btnRiskAnalizEt.Enabled = false;
            _btnSoruSor.Enabled = false;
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
            _btnRiskAnalizEt.Enabled = true;
            _btnSoruSor.Enabled = true;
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
            ThemeHelper.BilgiGoster("API anahtarı yalnızca yerel çıktı klasörüne (appsettings.local.json) kaydedildi.");
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Anahtar Kaydetme Hatası");
        }
    }
}

