using System.Diagnostics;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Interfaces;
using SiberGuvenlik.UI.Forms;

namespace SiberGuvenlik.UI.Controls;

/// <summary>
/// Varlık ve risk kayıtları üzerinde tam CRUD, koşullu renklendirme ve PDF/Excel dışa aktarma ekranı.
/// </summary>
public class RiskYonetimKontrol : XtraUserControl
{
    private readonly IRiskYonetimServisi _servisi;

    private readonly GridControl _gridRiskler = new();
    private readonly GridView _viewRiskler = new();

    private readonly LookUpEdit _lkpVarlik = new();
    private readonly LookUpEdit _lkpKategori = new();
    private readonly TextEdit _txtBaslik = new();
    private readonly MemoEdit _txtAciklama = new();
    private readonly SpinEdit _spnOlasilik = new();
    private readonly SpinEdit _spnEtki = new();
    private readonly LabelControl _lblCanliSkor = new();
    private readonly ComboBoxEdit _cmbDurum = new();
    private readonly MemoEdit _txtCozum = new();

    private readonly SimpleButton _btnEkle = new();
    private readonly SimpleButton _btnGuncelle = new();
    private readonly SimpleButton _btnSil = new();
    private readonly SimpleButton _btnTemizle = new();
    private readonly SimpleButton _btnVarlikEkle = new();
    private readonly SimpleButton _btnPdf = new();
    private readonly SimpleButton _btnExcel = new();

    private List<RiskKaydi> _mevcutRiskler = new();
    private int? _seciliRiskId;
    private readonly RiskMatrisiKontrol _matris = new();
    private readonly DXValidationProvider _dogrulama = new();

    private sealed class RiskSatirModel
    {
        public int Id { get; init; }
        public string Baslik { get; init; } = string.Empty;
        public string Varlik { get; init; } = string.Empty;
        public string Kategori { get; init; } = string.Empty;
        public int Olasilik { get; init; }
        public int Etki { get; init; }
        public int RiskSkoru { get; init; }
        public string Seviye { get; init; } = string.Empty;
        public string Durum { get; init; } = string.Empty;
        public DateTime Tarih { get; init; }
    }

    public RiskYonetimKontrol(IRiskYonetimServisi servisi)
    {
        _servisi = servisi;
        BilesenleriHazirla();
    }

    private void BilesenleriHazirla()
    {
        Padding = new Padding(12);

        var anaLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Üst araç çubuğu
        var aracCubugu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight
        };
        _btnVarlikEkle.Text = "+ Yeni Varlık";
        _btnVarlikEkle.Width = 115;
        _btnVarlikEkle.Click += async (_, _) => await YeniVarlikAcAsync();

        _btnPdf.Text = "PDF'e Aktar";
        _btnPdf.Width = 110;
        _btnPdf.Click += (_, _) => DisaAktarPdf();

        _btnExcel.Text = "Excel'e Aktar";
        _btnExcel.Width = 115;
        _btnExcel.Click += (_, _) => DisaAktarExcel();

        aracCubugu.Controls.AddRange([_btnVarlikEkle, _btnPdf, _btnExcel]);
        anaLayout.Controls.Add(aracCubugu, 0, 0);
        anaLayout.SetColumnSpan(aracCubugu, 2);

        // Sol: GridControl
        var solGrup = new GroupControl { Text = "Kayıtlı Güvenlik Riskleri", Dock = DockStyle.Fill };
        _gridRiskler.Dock = DockStyle.Fill;
        _gridRiskler.MainView = _viewRiskler;
        _gridRiskler.ViewCollection.Add(_viewRiskler);
        ThemeHelper.GridGorunumuStandartlastir(_viewRiskler);
        _viewRiskler.OptionsFind.AlwaysVisible = true;
        _viewRiskler.FocusedRowChanged += (_, _) => SeciliSatiriFormaYukle();
        solGrup.Controls.Add(_gridRiskler);
        var solPanel = new Panel { Dock = DockStyle.Fill };
        solPanel.Controls.Add(solGrup);
        var matrisGrup = new GroupControl
        {
            Text = "Risk Matrisi (Olasılık x Etki) - hücreye tıklayarak filtreleyin",
            Dock = DockStyle.Top,
            Height = 270
        };
        _matris.Dock = DockStyle.Fill;
        matrisGrup.Controls.Add(_matris);
        solPanel.Controls.Add(matrisGrup);
        _matris.HucreSecildi += (o, e) =>
        {
            _viewRiskler.ActiveFilterString = o == 0 ? string.Empty : $"[Olasilik] = {o} AND [Etki] = {e}";
        };
        anaLayout.Controls.Add(solPanel, 0, 1);

        // Sağ: Detay & CRUD formu
        var sagGrup = new GroupControl { Text = "Risk Ekle / Güncelle", Dock = DockStyle.Fill };
        var formLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 10,
            Padding = new Padding(8)
        };
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Varlık
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Kategori
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Başlık
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); // Açıklama
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Olasılık
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Etki
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); // Canlı skor
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Durum
        formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Çözüm
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); // Butonlar

        _lkpVarlik.Dock = DockStyle.Fill;
        _lkpVarlik.Properties.DisplayMember = "Ad";
        _lkpVarlik.Properties.ValueMember = "Id";
        _lkpVarlik.Properties.NullText = "Varlık seçin...";

        _lkpKategori.Dock = DockStyle.Fill;
        _lkpKategori.Properties.DisplayMember = "Ad";
        _lkpKategori.Properties.ValueMember = "Id";
        _lkpKategori.Properties.NullText = "Kategori seçin...";

        _txtBaslik.Dock = DockStyle.Fill;
        _txtAciklama.Dock = DockStyle.Fill;

        _spnOlasilik.Dock = DockStyle.Fill;
        _spnOlasilik.Properties.MinValue = 1;
        _spnOlasilik.Properties.MaxValue = 5;
        _spnOlasilik.Properties.IsFloatValue = false;
        _spnOlasilik.Value = 3;
        _spnOlasilik.EditValueChanged += (_, _) => CanliSkoruGuncelle();

        _spnEtki.Dock = DockStyle.Fill;
        _spnEtki.Properties.MinValue = 1;
        _spnEtki.Properties.MaxValue = 5;
        _spnEtki.Properties.IsFloatValue = false;
        _spnEtki.Value = 3;
        _spnEtki.EditValueChanged += (_, _) => CanliSkoruGuncelle();

        _lblCanliSkor.Dock = DockStyle.Fill;
        _lblCanliSkor.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        _cmbDurum.Dock = DockStyle.Fill;
        _cmbDurum.Properties.Items.AddRange(Enum.GetValues<RiskDurumu>().Cast<object>().ToArray());
        _cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbDurum.SelectedIndex = 0;

        _txtCozum.Dock = DockStyle.Fill;

        formLayout.Controls.Add(new LabelControl { Text = "Varlık:", Dock = DockStyle.Fill }, 0, 0);
        formLayout.Controls.Add(_lkpVarlik, 1, 0);

        formLayout.Controls.Add(new LabelControl { Text = "Kategori:", Dock = DockStyle.Fill }, 0, 1);
        formLayout.Controls.Add(_lkpKategori, 1, 1);

        formLayout.Controls.Add(new LabelControl { Text = "Risk Başlığı:", Dock = DockStyle.Fill }, 0, 2);
        formLayout.Controls.Add(_txtBaslik, 1, 2);

        formLayout.Controls.Add(new LabelControl { Text = "Açıklama:", Dock = DockStyle.Fill }, 0, 3);
        formLayout.Controls.Add(_txtAciklama, 1, 3);

        formLayout.Controls.Add(new LabelControl { Text = "Olasılık (1-5):", Dock = DockStyle.Fill }, 0, 4);
        formLayout.Controls.Add(_spnOlasilik, 1, 4);

        formLayout.Controls.Add(new LabelControl { Text = "Etki (1-5):", Dock = DockStyle.Fill }, 0, 5);
        formLayout.Controls.Add(_spnEtki, 1, 5);

        formLayout.Controls.Add(new LabelControl { Text = "Matris Skoru:", Dock = DockStyle.Fill }, 0, 6);
        formLayout.Controls.Add(_lblCanliSkor, 1, 6);

        formLayout.Controls.Add(new LabelControl { Text = "Durum:", Dock = DockStyle.Fill }, 0, 7);
        formLayout.Controls.Add(_cmbDurum, 1, 7);

        formLayout.Controls.Add(new LabelControl { Text = "Çözüm Önerisi:", Dock = DockStyle.Fill }, 0, 8);
        formLayout.Controls.Add(_txtCozum, 1, 8);

        var butonSatir = new FlowLayoutPanel { Dock = DockStyle.Fill };
        _btnEkle.Text = "Ekle";
        _btnEkle.Width = 72;
        _btnEkle.Click += async (_, _) => await RiskEkleAsync();

        _btnGuncelle.Text = "Güncelle";
        _btnGuncelle.Width = 82;
        _btnGuncelle.Click += async (_, _) => await RiskGuncelleAsync();

        _btnSil.Text = "Sil";
        _btnSil.Width = 65;
        _btnSil.Click += async (_, _) => await RiskSilAsync();

        _btnTemizle.Text = "Temizle";
        _btnTemizle.Width = 75;
        _btnTemizle.Click += (_, _) => FormuTemizle();

        butonSatir.Controls.AddRange([_btnEkle, _btnGuncelle, _btnSil, _btnTemizle]);
        formLayout.Controls.Add(butonSatir, 0, 9);
        formLayout.SetColumnSpan(butonSatir, 2);

        sagGrup.Controls.Add(formLayout);
        anaLayout.Controls.Add(sagGrup, 1, 1);

        Controls.Add(anaLayout);

        _dogrulama.SetValidationRule(_lkpVarlik,
            new ConditionValidationRule("Lütfen bir varlık seçin.", ConditionOperator.IsNotBlank) { ErrorType = ErrorType.Critical });
        _dogrulama.SetValidationRule(_lkpKategori,
            new ConditionValidationRule("Lütfen bir kategori seçin.", ConditionOperator.IsNotBlank) { ErrorType = ErrorType.Critical });
        _dogrulama.SetValidationRule(_txtBaslik,
            new ConditionValidationRule("Risk başlığı boş bırakılamaz.", ConditionOperator.IsNotBlank) { ErrorType = ErrorType.Critical });
        CanliSkoruGuncelle();
    }

    public async Task VerileriYukleAsync()
    {
        try
        {
            var varliklar = await _servisi.VarliklariGetirAsync();
            var kategoriler = await _servisi.KategorileriGetirAsync();
            _mevcutRiskler = await _servisi.RiskleriGetirAsync();

            _lkpVarlik.Properties.DataSource = varliklar;
            _lkpKategori.Properties.DataSource = kategoriler;

            _gridRiskler.DataSource = _mevcutRiskler.Select(r => new RiskSatirModel
            {
                Id = r.Id,
                Baslik = r.Baslik,
                Varlik = r.Varlik?.Ad ?? "-",
                Kategori = r.RiskKategorisi?.Ad ?? "-",
                Olasilik = r.Olasilik,
                Etki = r.Etki,
                RiskSkoru = r.RiskSkoru,
                Seviye = r.Seviye.ToString(),
                Durum = r.Durum.ToString(),
                Tarih = r.OlusturmaTarihi
            }).ToList();

            _gridRiskler.ForceInitialize();
            KosulluBicimlendirmeUygula();
            _matris.Guncelle(_mevcutRiskler.Select(r => (r.Olasilik, r.Etki)));
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Risk Listesi Yükleme Hatası");
        }
    }

    private void KosulluBicimlendirmeUygula()
    {
        var seviyeKolonu = _viewRiskler.Columns["Seviye"];
        if (seviyeKolonu is null)
            return;

        _viewRiskler.FormatRules.Clear();
        SeviyeKuraliEkle(seviyeKolonu, "Kritik", Color.FromArgb(255, 224, 224), Color.DarkRed);
        SeviyeKuraliEkle(seviyeKolonu, "Yuksek", Color.FromArgb(255, 239, 213), Color.DarkOrange);
        SeviyeKuraliEkle(seviyeKolonu, "Orta", Color.FromArgb(255, 252, 214), Color.DarkGoldenrod);
        SeviyeKuraliEkle(seviyeKolonu, "Dusuk", Color.FromArgb(223, 246, 221), Color.DarkGreen);
    }

    private void SeviyeKuraliEkle(DevExpress.XtraGrid.Columns.GridColumn kolon, string deger, Color arkaRenk, Color yaziRenk)
    {
        var rule = new FormatConditionRuleValue
        {
            Condition = FormatCondition.Equal,
            Value1 = deger
        };
        rule.Appearance.BackColor = arkaRenk;
        rule.Appearance.ForeColor = yaziRenk;
        rule.Appearance.Options.UseBackColor = true;
        rule.Appearance.Options.UseForeColor = true;

        _viewRiskler.FormatRules.Add(new GridFormatRule
        {
            Column = kolon,
            Rule = rule
        });
    }

    private void SeciliSatiriFormaYukle()
    {
        if (_viewRiskler.GetFocusedRow() is not RiskSatirModel satir)
            return;

        var risk = _mevcutRiskler.FirstOrDefault(r => r.Id == satir.Id);
        if (risk is null)
            return;

        _seciliRiskId = risk.Id;
        _lkpVarlik.EditValue = risk.VarlikId;
        _lkpKategori.EditValue = risk.RiskKategorisiId;
        _txtBaslik.Text = risk.Baslik;
        _txtAciklama.Text = risk.Aciklama;
        _spnOlasilik.Value = risk.Olasilik;
        _spnEtki.Value = risk.Etki;
        _cmbDurum.SelectedItem = risk.Durum;
        _txtCozum.Text = risk.CozumOnerisi;
    }

    private void CanliSkoruGuncelle()
    {
        int olasilik = Convert.ToInt32(_spnOlasilik.Value);
        int etki = Convert.ToInt32(_spnEtki.Value);
        int skor = olasilik * etki;
        string seviye = skor switch
        {
            >= 16 => "Kritik",
            >= 10 => "Yüksek",
            >= 5 => "Orta",
            _ => "Düşük"
        };
        _lblCanliSkor.Text = $"{skor} / 25 ({seviye})";
    }

    private RiskKaydi FormdanModelOlustur(RiskKaydi? mevcut = null)
    {
        var kayit = mevcut ?? new RiskKaydi();
        kayit.VarlikId = _lkpVarlik.EditValue is int vId ? vId : 0;
        kayit.RiskKategorisiId = _lkpKategori.EditValue is int kId ? kId : 0;
        kayit.Baslik = _txtBaslik.Text;
        kayit.Aciklama = _txtAciklama.Text;
        kayit.Olasilik = Convert.ToInt32(_spnOlasilik.Value);
        kayit.Etki = Convert.ToInt32(_spnEtki.Value);
        kayit.Durum = _cmbDurum.SelectedItem is RiskDurumu durum ? durum : RiskDurumu.Acik;
        kayit.CozumOnerisi = _txtCozum.Text;
        return kayit;
    }

    private async Task RiskEkleAsync()
    {
        try
        {
            if (!_dogrulama.Validate()) return;
            var yeni = FormdanModelOlustur();
            await _servisi.RiskEkleAsync(yeni);
            await VerileriYukleAsync();
            FormuTemizle();
            ThemeHelper.BilgiGoster("Risk kaydı başarıyla eklendi.");
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Risk Ekleme Hatası");
        }
    }

    private async Task RiskGuncelleAsync()
    {
        try
        {
            if (_seciliRiskId is null)
            {
                ThemeHelper.BilgiGoster("Lütfen tablodan güncellenecek bir risk seçin.");
                return;
            }

            var mevcut = _mevcutRiskler.FirstOrDefault(r => r.Id == _seciliRiskId.Value);
            if (mevcut is null)
                return;

            if (!_dogrulama.Validate()) return;
            var guncel = FormdanModelOlustur(new RiskKaydi { Id = mevcut.Id, OlusturmaTarihi = mevcut.OlusturmaTarihi });
            await _servisi.RiskGuncelleAsync(guncel);
            await VerileriYukleAsync();
            ThemeHelper.BilgiGoster("Risk kaydı güncellendi.");
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Risk Güncelleme Hatası");
        }
    }

    private async Task RiskSilAsync()
    {
        try
        {
            if (_seciliRiskId is null)
            {
                ThemeHelper.BilgiGoster("Lütfen silinecek bir risk seçin.");
                return;
            }

            var onay = XtraMessageBox.Show("Seçili risk kaydını silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            await _servisi.RiskSilAsync(_seciliRiskId.Value);
            await VerileriYukleAsync();
            FormuTemizle();
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Risk Silme Hatası");
        }
    }

    private async Task YeniVarlikAcAsync()
    {
        using var form = new VarlikEkleForm(_servisi);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            await VerileriYukleAsync();
            if (form.EklenenVarlik is not null)
                _lkpVarlik.EditValue = form.EklenenVarlik.Id;
        }
    }

    private void FormuTemizle()
    {
        _seciliRiskId = null;
        _txtBaslik.Text = string.Empty;
        _txtAciklama.Text = string.Empty;
        _txtCozum.Text = string.Empty;
        _spnOlasilik.Value = 3;
        _spnEtki.Value = 3;
        _cmbDurum.SelectedIndex = 0;
    }

    private void DisaAktarPdf()
    {
        try
        {
            using var sfd = new SaveFileDialog { Filter = "PDF Dosyası (*.pdf)|*.pdf", FileName = "SiberRiskRaporu.pdf" };
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            _viewRiskler.OptionsPrint.AutoWidth = true;
            _viewRiskler.ExportToPdf(sfd.FileName);
            Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "PDF Aktarma Hatası");
        }
    }

    private void DisaAktarExcel()
    {
        try
        {
            using var sfd = new SaveFileDialog { Filter = "Excel Dosyası (*.xlsx)|*.xlsx", FileName = "SiberRiskRaporu.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            var secenek = new XlsxExportOptionsEx { ExportType = DevExpress.Export.ExportType.WYSIWYG };
            _viewRiskler.ExportToXlsx(sfd.FileName, secenek);
            Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Excel Aktarma Hatası");
        }
    }
}

