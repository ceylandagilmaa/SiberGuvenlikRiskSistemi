using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Interfaces;

namespace SiberGuvenlik.UI.Controls;

/// <summary>
/// Genel güvenlik skoru, risk dağılım grafikleri ve öncelikli risk tablosunu gösteren ana pano.
/// </summary>
public class DashboardKontrol : XtraUserControl
{
    private readonly IRiskYonetimServisi _riskServisi;

    private LabelControl _lblSkor = null!;
    private LabelControl _lblVarlik = null!;
    private LabelControl _lblKritik = null!;
    private LabelControl _lblFarkindalik = null!;

    private readonly ChartControl _pastaGrafik = new();
    private readonly ChartControl _cubukGrafik = new();
    private readonly GridControl _gridOncelikli = new();
    private readonly GridView _viewOncelikli = new();
    private readonly SimpleButton _btnYenile = new();

    private static readonly Color RenkKritik = Color.FromArgb(197, 15, 31);
    private static readonly Color RenkYuksek = Color.FromArgb(232, 118, 0);
    private static readonly Color RenkOrta = Color.FromArgb(240, 180, 0);
    private static readonly Color RenkDusuk = Color.FromArgb(16, 124, 16);

    public DashboardKontrol(IRiskYonetimServisi riskServisi)
    {
        _riskServisi = riskServisi;
        BilesenleriHazirla();
    }

    private void BilesenleriHazirla()
    {
        Padding = new Padding(12);

        var anaTablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 4,
            ColumnCount = 1
        };
        anaTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        anaTablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));
        anaTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        anaTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        var ustPanel = new Panel { Dock = DockStyle.Fill };
        var lblBilgi = new LabelControl
        {
            Text = "Sistem genel güvenlik durumu, varlık risk dağılımı ve farkındalık özeti",
            Dock = DockStyle.Left
        };
        lblBilgi.Appearance.Font = new Font("Segoe UI", 10f);

        _btnYenile.Text = "Verileri Yenile";
        _btnYenile.Dock = DockStyle.Right;
        _btnYenile.Width = 130;
        _btnYenile.Click += async (_, _) => await VerileriYukleAsync();

        ustPanel.Controls.Add(lblBilgi);
        ustPanel.Controls.Add(_btnYenile);
        anaTablo.Controls.Add(ustPanel, 0, 0);

        var kpiPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1
        };
        for (int i = 0; i < 4; i++)
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kpiPanel.Controls.Add(ThemeHelper.KpiKartiOlustur("Genel Güvenlik Skoru (/100)", out _lblSkor, Color.FromArgb(16, 124, 16)), 0, 0);
        kpiPanel.Controls.Add(ThemeHelper.KpiKartiOlustur("İzlenen Varlık Sayısı", out _lblVarlik, Color.FromArgb(0, 120, 212)), 1, 0);
        kpiPanel.Controls.Add(ThemeHelper.KpiKartiOlustur("Açık Yüksek / Kritik Risk", out _lblKritik, Color.FromArgb(197, 15, 31)), 2, 0);
        kpiPanel.Controls.Add(ThemeHelper.KpiKartiOlustur("Ortalama Farkındalık Puanı", out _lblFarkindalik, Color.FromArgb(135, 100, 184)), 3, 0);
        anaTablo.Controls.Add(kpiPanel, 0, 1);

        var grafikPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 6, 0, 6)
        };
        grafikPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        grafikPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

        _pastaGrafik.Dock = DockStyle.Fill;
        _pastaGrafik.Titles.Add(new ChartTitle { Text = "Risk Seviyelerine Göre Dağılım" });

        _cubukGrafik.Dock = DockStyle.Fill;
        _cubukGrafik.Titles.Add(new ChartTitle { Text = "Kategorilere Göre Risk Sayısı" });

        grafikPanel.Controls.Add(_pastaGrafik, 0, 0);
        grafikPanel.Controls.Add(_cubukGrafik, 1, 0);
        anaTablo.Controls.Add(grafikPanel, 0, 2);

        var altGrup = new GroupControl
        {
            Text = "Öncelikli Açık Riskler (Skora Göre Sıralı)",
            Dock = DockStyle.Fill
        };

        _gridOncelikli.Dock = DockStyle.Fill;
        _gridOncelikli.MainView = _viewOncelikli;
        _gridOncelikli.ViewCollection.Add(_viewOncelikli);
        ThemeHelper.GridGorunumuStandartlastir(_viewOncelikli);
        _viewOncelikli.OptionsFind.AlwaysVisible = false;
        _viewOncelikli.RowCellStyle += ViewOncelikli_RowCellStyle;

        altGrup.Controls.Add(_gridOncelikli);
        anaTablo.Controls.Add(altGrup, 0, 3);

        Controls.Add(anaTablo);
    }

    private void ViewOncelikli_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != "Seviye") return;

        var seviye = _viewOncelikli.GetRowCellValue(e.RowHandle, "Seviye") as string;
        if (string.IsNullOrEmpty(seviye)) return;

        e.Appearance.BackColor = SeviyeRenk(seviye);
        e.Appearance.ForeColor = seviye == "Orta" ? Color.Black : Color.White;
        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
    }

    public async Task VerileriYukleAsync()
    {
        try
        {
            var ozet = await _riskServisi.DashboardOzetiGetirAsync();

            int skor = Convert.ToInt32(ozet.GenelGuvenlikSkoru);
            _lblSkor.Text = $"{skor}";
            _lblSkor.Appearance.ForeColor = skor >= 70 ? RenkDusuk : skor >= 40 ? RenkYuksek : RenkKritik;

            _lblVarlik.Text = $"{ozet.ToplamVarlik}";
            _lblKritik.Text = $"{ozet.AcikYuksekVeKritikRisk}";

            double farkindalik = Convert.ToDouble(ozet.OrtalamaFarkindalikPuani);
            _lblFarkindalik.Text = farkindalik > 0 ? $"{farkindalik:F0}" : "–";

            PastaGrafigiDoldur(ozet.RiskSeviyeDagilimi);
            CubukGrafigiDoldur(ozet.KategoriRiskDagilimi);

            _gridOncelikli.DataSource = ozet.OncelikliRiskler.Select(r => new
            {
                Baslik = r.Baslik,
                Varlik = r.Varlik?.Ad ?? "-",
                Kategori = r.RiskKategorisi?.Ad ?? "-",
                RiskSkoru = r.RiskSkoru,
                Seviye = SeviyeTurkce(r.Seviye),
                Durum = r.Durum.ToString()
            }).ToList();

            _viewOncelikli.BestFitColumns();
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Dashboard Yükleme Hatası");
        }
    }

    private void PastaGrafigiDoldur(IEnumerable<KeyValuePair<RiskSeviyesi, int>> dagilim)
    {
        _pastaGrafik.Series.Clear();

        var seri = new Series("Risk Seviyeleri", ViewType.Doughnut);

        foreach (var kv in dagilim.Where(x => x.Value > 0).OrderByDescending(x => x.Key))
        {
            var ad = SeviyeTurkce(kv.Key);
            seri.Points.Add(new SeriesPoint(ad, kv.Value) { Color = SeviyeRenk(ad) });
        }

        if (seri.Points.Count == 0)
            seri.Points.Add(new SeriesPoint("Kayıt Yok", 1) { Color = Color.LightGray });

        seri.Label.TextPattern = "{V}";
        seri.LegendTextPattern = "{A}: {V} ({VP:p0})";

        if (seri.View is DoughnutSeriesView donutView)
        {
            donutView.HoleRadiusPercent = 55;
        }

        _pastaGrafik.Series.Add(seri);

        _pastaGrafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
    }

    private void CubukGrafigiDoldur(IEnumerable<KeyValuePair<string, int>> dagilim)
    {
        _cubukGrafik.Series.Clear();

        var seri = new Series("Kategori Riskleri", ViewType.Bar);
        foreach (var kv in dagilim)
        {
            seri.Points.Add(new SeriesPoint(kv.Key, kv.Value));
        }
        seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
        _cubukGrafik.Series.Add(seri);

        _cubukGrafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

        if (seri.View is BarSeriesView barView)
        {
        }

        if (_cubukGrafik.Diagram is XYDiagram diyagram)
        {
            diyagram.AxisY.NumericScaleOptions.GridAlignment = NumericGridAlignment.Custom;
            diyagram.AxisY.NumericScaleOptions.CustomGridAlignment = 1;
            diyagram.AxisY.Label.TextPattern = "{V:0}";
        }
    }

    private static string SeviyeTurkce(RiskSeviyesi seviye) => seviye switch
    {
        RiskSeviyesi.Kritik => "Kritik",
        RiskSeviyesi.Yuksek => "Yüksek",
        RiskSeviyesi.Orta => "Orta",
        _ => "Düşük"
    };

    private static Color SeviyeRenk(string seviye) => seviye switch
    {
        "Kritik" => RenkKritik,
        "Yüksek" => RenkYuksek,
        "Orta" => RenkOrta,
        _ => RenkDusuk
    };
}
