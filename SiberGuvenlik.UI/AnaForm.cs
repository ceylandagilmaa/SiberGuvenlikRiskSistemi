using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using SiberGuvenlik.Core.Interfaces;
using SiberGuvenlik.UI.Controls;

namespace SiberGuvenlik.UI;

/// <summary>
/// Uygulamanın DevExpress AccordionControl tabanlı ana gezinme penceresi.
/// </summary>
public class AnaForm : XtraForm
{
    private readonly AccordionControl _menu = new();
    private readonly PanelControl _icerikPanel = new();
    private readonly LabelControl _lblAktifSayfa = new();
    private readonly SimpleButton _btnTema = new();

    private readonly DashboardKontrol _dashboardKontrol;
    private readonly RiskYonetimKontrol _riskKontrol;
    private readonly AnalizLabKontrol _analizKontrol;
    private readonly FarkindalikTestKontrol _testKontrol;
    private readonly YapayZekaDanismanKontrol _yzKontrol;

    public AnaForm(
        IRiskYonetimServisi riskServisi,
        IFarkindalikTestServisi testServisi,
        IYZGuvenlikDanismani yzDanismani)
    {
        _dashboardKontrol = new DashboardKontrol(riskServisi) { Dock = DockStyle.Fill };
        _riskKontrol = new RiskYonetimKontrol(riskServisi) { Dock = DockStyle.Fill };
        _analizKontrol = new AnalizLabKontrol(riskServisi) { Dock = DockStyle.Fill };
        _testKontrol = new FarkindalikTestKontrol(testServisi) { Dock = DockStyle.Fill };
        _yzKontrol = new YapayZekaDanismanKontrol(riskServisi, yzDanismani) { Dock = DockStyle.Fill };

        BilesenleriHazirla();
        Load += async (_, _) => await SayfaAcAsync("dashboard", "Genel Bakış (Dashboard)");
    }

    private void BilesenleriHazirla()
    {
        Text = "Siber Güvenlik Analizi ve Risk Farkındalığı Sistemi";
        Size = new Size(1280, 780);
        MinimumSize = new Size(1024, 650);
        StartPosition = FormStartPosition.CenterScreen;

        // Sol Accordion Menü
        _menu.Dock = DockStyle.Left;
        _menu.Width = 245;
        _menu.AllowItemSelection = true;
        _menu.ExpandElementMode = ExpandElementMode.Multiple;
        _menu.ElementClick += async (_, e) =>
        {
            if (e.Element?.Style == ElementStyle.Item && e.Element.Tag is string key)
                await SayfaAcAsync(key, e.Element.Text);
        };

        _menu.BeginUpdate();
        try
        {
            var grupIzleme = new AccordionControlElement { Text = "İzleme ve Risk", Style = ElementStyle.Group, Expanded = true };
            var itemDashboard = new AccordionControlElement { Text = "Genel Bakış (Dashboard)", Style = ElementStyle.Item, Tag = "dashboard" };
            var itemRiskler = new AccordionControlElement { Text = "Varlık & Risk Yönetimi", Style = ElementStyle.Item, Tag = "riskler" };
            grupIzleme.Elements.AddRange([itemDashboard, itemRiskler]);

            var grupAnaliz = new AccordionControlElement { Text = "Analiz ve Farkındalık", Style = ElementStyle.Group, Expanded = true };
            var itemLab = new AccordionControlElement { Text = "Güvenlik Analiz Laboratuvarı", Style = ElementStyle.Item, Tag = "analiz" };
            var itemTest = new AccordionControlElement { Text = "Farkındalık Testi (Quiz)", Style = ElementStyle.Item, Tag = "test" };
            var itemYz = new AccordionControlElement { Text = "Yapay Zeka Danışmanı", Style = ElementStyle.Item, Tag = "yz" };
            grupAnaliz.Elements.AddRange([itemLab, itemTest, itemYz]);

            _menu.Elements.AddRange([grupIzleme, grupAnaliz]);
            _menu.SelectedElement = itemDashboard;
        }
        finally
        {
            _menu.EndUpdate();
        }

        // Üst Başlık Şeridi
        var ustPanel = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(14, 8, 14, 8)
        };

        _lblAktifSayfa.Text = "Genel Bakış (Dashboard)";
        _lblAktifSayfa.Dock = DockStyle.Left;
        _lblAktifSayfa.Appearance.Font = new Font("Segoe UI", 14f, FontStyle.Bold);

        _btnTema.Text = "Koyu Tema";
        _btnTema.Dock = DockStyle.Right;
        _btnTema.Width = 110;
        _btnTema.Click += (_, _) =>
        {
            bool yeniKoyu = !ThemeHelper.KoyuTemaAktif;
            ThemeHelper.TemayiUygula(yeniKoyu);
            _btnTema.Text = yeniKoyu ? "Açık Tema" : "Koyu Tema";
        };

        ustPanel.Controls.Add(_lblAktifSayfa);
        ustPanel.Controls.Add(_btnTema);

        // Sağ Ana İçerik Paneli
        _icerikPanel.Dock = DockStyle.Fill;
        _icerikPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        var sagContainer = new Panel { Dock = DockStyle.Fill };
        sagContainer.Controls.Add(_icerikPanel);
        sagContainer.Controls.Add(ustPanel);

        Controls.Add(sagContainer);
        Controls.Add(_menu);
    }

    private async Task SayfaAcAsync(string anahtar, string baslik)
    {
        _lblAktifSayfa.Text = baslik;
        _icerikPanel.Controls.Clear();

        switch (anahtar)
        {
            case "dashboard":
                _icerikPanel.Controls.Add(_dashboardKontrol);
                await _dashboardKontrol.VerileriYukleAsync();
                break;

            case "riskler":
                _icerikPanel.Controls.Add(_riskKontrol);
                await _riskKontrol.VerileriYukleAsync();
                break;

            case "analiz":
                _icerikPanel.Controls.Add(_analizKontrol);
                await _analizKontrol.GecmisiYukleAsync();
                break;

            case "test":
                _icerikPanel.Controls.Add(_testKontrol);
                await _testKontrol.SonuclariYukleAsync();
                break;

            case "yz":
                _icerikPanel.Controls.Add(_yzKontrol);
                await _yzKontrol.RiskListesiniYukleAsync();
                break;
        }
    }
}
