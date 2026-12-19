using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SiberGuvenlik.Core.Interfaces;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.UI.Controls;

/// <summary>
/// İnteraktif siber güvenlik farkındalığı senaryo testi ve geçmiş sonuç takip ekranı.
/// </summary>
public class FarkindalikTestKontrol : XtraUserControl
{
    private readonly IFarkindalikTestServisi _testServisi;
    private IReadOnlyList<FarkindalikSorusu> _sorular = Array.Empty<FarkindalikSorusu>();

    private int _aktifIndeks;
    private int _dogruSayisi;
    private bool _cevapOnaylandi;

    private readonly TextEdit _txtKatilimci = new();
    private readonly ProgressBarControl _prgIlerleme = new();
    private readonly LabelControl _lblSoruBaslik = new();
    private readonly LabelControl _lblSenaryo = new();
    private readonly RadioGroup _rgSecenekler = new();
    private readonly MemoEdit _txtAciklama = new();
    private readonly SimpleButton _btnCevapla = new();
    private readonly SimpleButton _btnSonraki = new();
    private readonly SimpleButton _btnYeniden = new();

    private readonly GridControl _gridSonuclar = new();
    private readonly GridView _viewSonuclar = new();

    public FarkindalikTestKontrol(IFarkindalikTestServisi testServisi)
    {
        _testServisi = testServisi;
        BilesenleriHazirla();
        TestiBaslat();
    }

    private void BilesenleriHazirla()
    {
        Padding = new Padding(12);

        var anaLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 64));
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 36));

        var testGrup = new GroupControl { Text = "Siber Güvenlik Farkındalık Senaryo Testi", Dock = DockStyle.Fill };
        var testLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 6,
            ColumnCount = 2,
            Padding = new Padding(10)
        };
        testLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        testLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        testLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Katılımcı
        testLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); // İlerleme
        testLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); // Senaryo
        testLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Şıklar
        testLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62)); // Açıklama
        testLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); // Butonlar

        _txtKatilimci.Text = "Öğrenci";
        _txtKatilimci.Dock = DockStyle.Fill;

        _prgIlerleme.Dock = DockStyle.Fill;
        _prgIlerleme.Properties.Minimum = 0;
        _prgIlerleme.Properties.Maximum = 100;
        _prgIlerleme.Properties.ShowTitle = true;

        _lblSoruBaslik.Dock = DockStyle.Fill;
        _lblSoruBaslik.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        _lblSenaryo.Dock = DockStyle.Fill;
        _lblSenaryo.AutoSizeMode = LabelAutoSizeMode.None;
        _lblSenaryo.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        _lblSenaryo.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _lblSenaryo.Appearance.TextOptions.VAlignment = VertAlignment.Top;

        _rgSecenekler.Dock = DockStyle.Fill;
        _rgSecenekler.Properties.ItemsLayout = RadioGroupItemsLayout.Column;

        _txtAciklama.Dock = DockStyle.Fill;
        _txtAciklama.Properties.ReadOnly = true;

        testLayout.Controls.Add(new LabelControl { Text = "Katılımcı Adı:", Dock = DockStyle.Fill }, 0, 0);
        testLayout.Controls.Add(_txtKatilimci, 1, 0);

        testLayout.Controls.Add(_lblSoruBaslik, 0, 1);
        testLayout.Controls.Add(_prgIlerleme, 1, 1);

        testLayout.Controls.Add(_lblSenaryo, 0, 2);
        testLayout.SetColumnSpan(_lblSenaryo, 2);

        testLayout.Controls.Add(_rgSecenekler, 0, 3);
        testLayout.SetColumnSpan(_rgSecenekler, 2);

        testLayout.Controls.Add(_txtAciklama, 0, 4);
        testLayout.SetColumnSpan(_txtAciklama, 2);

        var butonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
        _btnCevapla.Text = "Cevabı Kontrol Et";
        _btnCevapla.Width = 140;
        _btnCevapla.Click += (_, _) => CevabiKontrolEt();

        _btnSonraki.Text = "Sonraki Soru →";
        _btnSonraki.Width = 130;
        _btnSonraki.Enabled = false;
        _btnSonraki.Click += async (_, _) => await SonrakiSoruyaGecAsync();

        _btnYeniden.Text = "Testi Sıfırla";
        _btnYeniden.Width = 110;
        _btnYeniden.Click += (_, _) => TestiBaslat();

        butonPanel.Controls.AddRange([_btnCevapla, _btnSonraki, _btnYeniden]);
        testLayout.Controls.Add(butonPanel, 0, 5);
        testLayout.SetColumnSpan(butonPanel, 2);

        testGrup.Controls.Add(testLayout);
        anaLayout.Controls.Add(testGrup, 0, 0);

        // Geçmiş sonuçlar
        var altGrup = new GroupControl { Text = "Farkındalık Test Geçmişi", Dock = DockStyle.Fill };
        _gridSonuclar.Dock = DockStyle.Fill;
        _gridSonuclar.MainView = _viewSonuclar;
        _gridSonuclar.ViewCollection.Add(_viewSonuclar);
        ThemeHelper.GridGorunumuStandartlastir(_viewSonuclar);
        _viewSonuclar.OptionsFind.AlwaysVisible = false;
        altGrup.Controls.Add(_gridSonuclar);
        anaLayout.Controls.Add(altGrup, 0, 1);

        Controls.Add(anaLayout);
    }

    private void TestiBaslat()
    {
        _sorular = _testServisi.SorulariGetir();
        _aktifIndeks = 0;
        _dogruSayisi = 0;
        SoruyuGoster();
    }

    private void SoruyuGoster()
    {
        if (_sorular.Count == 0)
            return;

        _cevapOnaylandi = false;
        _btnCevapla.Enabled = true;
        _btnSonraki.Enabled = false;
        _txtAciklama.Text = string.Empty;

        var soru = _sorular[_aktifIndeks];
        _lblSoruBaslik.Text = $"Soru {_aktifIndeks + 1} / {_sorular.Count}";
        _prgIlerleme.EditValue = (int)((_aktifIndeks + 1) * 100.0 / _sorular.Count);
        _lblSenaryo.Text = $"[{soru.Kategori}] {soru.Senaryo}";

        _rgSecenekler.Properties.Items.Clear();
        for (int i = 0; i < soru.Secenekler.Count; i++)
        {
            _rgSecenekler.Properties.Items.Add(new RadioGroupItem(i, soru.Secenekler[i]));
        }
        _rgSecenekler.EditValue = null;

        _btnSonraki.Text = _aktifIndeks == _sorular.Count - 1 ? "Testi Bitir ve Kaydet" : "Sonraki Soru →";
    }

    private void CevabiKontrolEt()
    {
        if (_cevapOnaylandi)
            return;

        if (_rgSecenekler.EditValue is not int secilen)
        {
            ThemeHelper.BilgiGoster("Lütfen bir seçenek işaretleyin.", "Seçim Gerekli");
            return;
        }

        _cevapOnaylandi = true;
        var soru = _sorular[_aktifIndeks];
        bool dogruMu = secilen == soru.DogruSecenekIndeksi;

        if (dogruMu)
            _dogruSayisi++;

        _txtAciklama.Text = dogruMu
            ? $"DOĞRU! {soru.Aciklama}"
            : $"YANLIŞ. Doğru cevap: '{soru.Secenekler[soru.DogruSecenekIndeksi]}'.\r\nAçıklama: {soru.Aciklama}";

        _btnCevapla.Enabled = false;
        _btnSonraki.Enabled = true;
    }

    private async Task SonrakiSoruyaGecAsync()
    {
        if (_aktifIndeks < _sorular.Count - 1)
        {
            _aktifIndeks++;
            SoruyuGoster();
            return;
        }

        try
        {
            var kayit = await _testServisi.SonucKaydetAsync(_txtKatilimci.Text, _dogruSayisi, _sorular.Count);
            await SonuclariYukleAsync();

            ThemeHelper.BilgiGoster(
                $"Test tamamlandı!\n\nDoğru: {kayit.DogruSayisi} / {kayit.ToplamSoru}\nPuan: {kayit.Puan}/100\nRozet: {kayit.SeviyeRozeti}",
                "Farkındalık Test Sonucu");

            TestiBaslat();
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Test Kayıt Hatası");
        }
    }

    public async Task SonuclariYukleAsync()
    {
        try
        {
            var liste = await _testServisi.GecmisSonuclariGetirAsync();
            _gridSonuclar.DataSource = liste.Select(s => new
            {
                Tarih = s.OlusturmaTarihi,
                s.KatilimciAdi,
                s.DogruSayisi,
                s.ToplamSoru,
                s.Puan,
                s.SeviyeRozeti
            }).ToList();
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Test Geçmişi Hatası");
        }
    }
}
