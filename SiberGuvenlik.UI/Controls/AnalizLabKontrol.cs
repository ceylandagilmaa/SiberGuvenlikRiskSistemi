using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using SiberGuvenlik.Core.Interfaces;
using SiberGuvenlik.Core.Services;

namespace SiberGuvenlik.UI.Controls;

/// <summary>
/// Parola Entropi, Oltalama (Phishing) ve Sistem Öz-Değerlendirme C# motorlarını çalıştıran laboratuvar ekranı.
/// </summary>
public class AnalizLabKontrol : XtraUserControl
{
    private readonly IRiskYonetimServisi _riskServisi;

    // OOP Çok Biçimlilik: Her üç analizci aynı soyut temel sınıftan (GuvenlikAnalizcisi) türer
    private readonly GuvenlikAnalizcisi _parolaAnalizcisi = new ParolaGuvenlikAnalizcisi();
    private readonly GuvenlikAnalizcisi _oltalamaAnalizcisi = new OltalamaAnalizcisi();
    private readonly GuvenlikAnalizcisi _sistemAnalizcisi = new SistemDurumAnalizcisi();

    private readonly XtraTabControl _tabKontrol = new();
    private readonly TextEdit _txtParola = new();
    private readonly CheckEdit _chkParolaGoster = new();
    private readonly MemoEdit _txtOltalama = new();
    private readonly CheckedListBoxControl _chkSistemKontrolleri = new();

    private readonly ProgressBarControl _prgSkor = new();
    private readonly LabelControl _lblSonucBaslik = new();
    private readonly MemoEdit _txtSonucDetay = new();
    private readonly GridControl _gridGecmis = new();
    private readonly GridView _viewGecmis = new();

    public AnalizLabKontrol(IRiskYonetimServisi riskServisi)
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
            RowCount = 3,
            ColumnCount = 1
        };
        anaTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
        anaTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
        anaTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 28));

        // 1. Üst Sekmeler
        _tabKontrol.Dock = DockStyle.Fill;
        _tabKontrol.TabPages.Add(ParolaSekmesiOlustur());
        _tabKontrol.TabPages.Add(OltalamaSekmesiOlustur());
        _tabKontrol.TabPages.Add(SistemSekmesiOlustur());
        anaTablo.Controls.Add(_tabKontrol, 0, 0);

        // 2. Orta: Analiz Sonucu Özeti
        var sonucGrup = new GroupControl { Text = "C# Analiz Motoru Çıktısı", Dock = DockStyle.Fill };
        var sonucLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 2,
            Padding = new Padding(8)
        };
        sonucLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        sonucLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sonucLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        sonucLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _prgSkor.Dock = DockStyle.Fill;
        _prgSkor.Properties.Minimum = 0;
        _prgSkor.Properties.Maximum = 100;
        _prgSkor.Properties.ShowTitle = true;

        _lblSonucBaslik.Dock = DockStyle.Fill;
        _lblSonucBaslik.Text = "Henüz analiz çalıştırılmadı.";
        _lblSonucBaslik.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        _txtSonucDetay.Dock = DockStyle.Fill;
        _txtSonucDetay.Properties.ReadOnly = true;

        sonucLayout.Controls.Add(_prgSkor, 0, 0);
        sonucLayout.Controls.Add(_lblSonucBaslik, 1, 0);
        sonucLayout.Controls.Add(_txtSonucDetay, 0, 1);
        sonucLayout.SetColumnSpan(_txtSonucDetay, 2);

        sonucGrup.Controls.Add(sonucLayout);
        anaTablo.Controls.Add(sonucGrup, 0, 1);

        // 3. Alt: Analiz Geçmişi Grid
        var gecmisGrup = new GroupControl { Text = "Kaydedilen Analiz Geçmişi (SQLite)", Dock = DockStyle.Fill };
        _gridGecmis.Dock = DockStyle.Fill;
        _gridGecmis.MainView = _viewGecmis;
        _gridGecmis.ViewCollection.Add(_viewGecmis);
        ThemeHelper.GridGorunumuStandartlastir(_viewGecmis);
        _viewGecmis.OptionsFind.AlwaysVisible = false;
        gecmisGrup.Controls.Add(_gridGecmis);
        anaTablo.Controls.Add(gecmisGrup, 0, 2);

        Controls.Add(anaTablo);
    }

    private XtraTabPage ParolaSekmesiOlustur()
    {
        var page = new XtraTabPage { Text = "1. Parola Entropi Analizi" };
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(12) };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var lbl = new LabelControl
        {
            Text = "Test etmek istediğiniz parolayı yazın (Veritabanına asla ham parola değil, yalnızca maskelenmiş özet kaydedilir):"
        };

        _txtParola.Dock = DockStyle.Fill;
        _txtParola.Properties.UseSystemPasswordChar = true;

        _chkParolaGoster.Text = "Parolayı Göster";
        _chkParolaGoster.CheckedChanged += (_, _) =>
        {
            _txtParola.Properties.UseSystemPasswordChar = !_chkParolaGoster.Checked;
        };

        var btnAnaliz = new SimpleButton { Text = "Parola Gücünü Analiz Et ve Kaydet", Width = 250, Height = 34 };
        btnAnaliz.Click += async (_, _) => await AnalizCalistirVeKaydetAsync(_parolaAnalizcisi, _txtParola.Text);

        panel.Controls.Add(lbl, 0, 0);
        panel.Controls.Add(_txtParola, 0, 1);
        panel.Controls.Add(_chkParolaGoster, 0, 2);
        panel.Controls.Add(btnAnaliz, 0, 3);

        page.Controls.Add(panel);
        return page;
    }

    private XtraTabPage OltalamaSekmesiOlustur()
    {
        var page = new XtraTabPage { Text = "2. Oltalama (Phishing) Analizi" };
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(12) };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var lbl = new LabelControl { Text = "Şüpheli e-posta, SMS metni veya URL adresini yapıştırın:" };

        _txtOltalama.Dock = DockStyle.Fill;
        _txtOltalama.Text = "ACİL: Hesabınız askıya alındı! Son 24 saat içinde http://bit.ly/dogrula üzerinden şifrenizi güncelleyin.";

        var btnAnaliz = new SimpleButton { Text = "Oltalama Riskini Analiz Et ve Kaydet", Width = 260, Height = 34 };
        btnAnaliz.Click += async (_, _) => await AnalizCalistirVeKaydetAsync(_oltalamaAnalizcisi, _txtOltalama.Text);

        panel.Controls.Add(lbl, 0, 0);
        panel.Controls.Add(_txtOltalama, 0, 1);
        panel.Controls.Add(btnAnaliz, 0, 2);

        page.Controls.Add(panel);
        return page;
    }

    private XtraTabPage SistemSekmesiOlustur()
    {
        var page = new XtraTabPage { Text = "3. Sistem Güvenlik Öz-Değerlendirme" };
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(12) };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var lbl = new LabelControl { Text = "Sisteminizde aktif olan güvenlik önlemlerini işaretleyin:" };

        _chkSistemKontrolleri.Dock = DockStyle.Fill;
        _chkSistemKontrolleri.CheckOnClick = true;
        foreach (var kontrol in SistemDurumAnalizcisi.StandartKontroller)
        {
            _chkSistemKontrolleri.Items.Add(kontrol.Anahtar, $"{kontrol.Baslik} (+{kontrol.Agirlik} puan)");
        }

        var btnAnaliz = new SimpleButton { Text = "Sistem Güvenlik Skorunu Hesapla ve Kaydet", Width = 290, Height = 34 };
        btnAnaliz.Click += async (_, _) =>
        {
            var secilenler = _chkSistemKontrolleri.CheckedItems
                .Cast<DevExpress.XtraEditors.Controls.CheckedListBoxItem>()
                .Select(i => i.Value?.ToString() ?? string.Empty);

            await AnalizCalistirVeKaydetAsync(_sistemAnalizcisi, string.Join(",", secilenler));
        };

        panel.Controls.Add(lbl, 0, 0);
        panel.Controls.Add(_chkSistemKontrolleri, 0, 1);
        panel.Controls.Add(btnAnaliz, 0, 2);

        page.Controls.Add(panel);
        return page;
    }

    private async Task AnalizCalistirVeKaydetAsync(GuvenlikAnalizcisi analizci, string girdi)
    {
        try
        {
            var sonuc = analizci.AnalizEt(girdi);

            _prgSkor.EditValue = sonuc.GuvenlikPuani;
            _lblSonucBaslik.Text = $"{analizci.MotorAdi} → Puan: {sonuc.GuvenlikPuani}/100 | Risk: {sonuc.RiskSeviyesi} | {sonuc.EkBilgi}";

            _txtSonucDetay.Text =
                "BULGULAR:\r\n- " + string.Join("\r\n- ", sonuc.Bulgular) +
                "\r\n\r\nÖNERİLER:\r\n- " + string.Join("\r\n- ", sonuc.Oneriler);

            await _riskServisi.AnalizKaydetAsync(sonuc);
            await GecmisiYukleAsync();
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Analiz Hatası");
        }
    }

    public async Task GecmisiYukleAsync()
    {
        try
        {
            var gecmis = await _riskServisi.AnalizGecmisiniGetirAsync();
            _gridGecmis.DataSource = gecmis.Select(g => new
            {
                Tarih = g.OlusturmaTarihi,
                Tur = g.AnalizTuru.ToString(),
                Ozet = g.OzetGirdi,
                g.Skor,
                Seviye = g.RiskSeviyesi.ToString(),
                g.Bulgular
            }).ToList();
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Analiz Geçmişi Hatası");
        }
    }
}
