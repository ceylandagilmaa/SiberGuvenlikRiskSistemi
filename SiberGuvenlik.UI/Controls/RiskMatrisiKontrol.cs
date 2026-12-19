using DevExpress.XtraEditors;

namespace SiberGuvenlik.UI.Controls;

/// <summary>
/// 5x5 olasılık-etki risk matrisi (ısı haritası). Hücreye tıklayınca o hücredeki riskler filtrelenir.
/// </summary>
public class RiskMatrisiKontrol : XtraUserControl
{
    private readonly Label[,] _hucreler = new Label[5, 5]; // [olasilik-1, etki-1]
    private readonly int[,] _sayilar = new int[5, 5];
    private int _seciliOlasilik;
    private int _seciliEtki;

    /// <summary>Seçilen hücre (olasılık, etki). Seçim kaldırılırsa (0, 0) gelir.</summary>
    public event Action<int, int>? HucreSecildi;

    public RiskMatrisiKontrol()
    {
        var tablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 6,
            Padding = new Padding(4)
        };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        for (int i = 0; i < 5; i++)
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        for (int i = 0; i < 5; i++)
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));

        // Satırlar yukarıdan aşağı: olasılık 5 -> 1
        for (int satir = 0; satir < 5; satir++)
        {
            int olasilik = 5 - satir;
            tablo.Controls.Add(BaslikEtiketi($"Olasılık {olasilik}"), 0, satir);

            for (int sutun = 0; sutun < 5; sutun++)
            {
                int etki = sutun + 1;
                var hucre = new Label
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(1),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                int o = olasilik, e = etki;
                hucre.Click += (_, _) => HucreyeTiklandi(o, e);
                _hucreler[olasilik - 1, etki - 1] = hucre;
                tablo.Controls.Add(hucre, sutun + 1, satir);
            }
        }

        tablo.Controls.Add(BaslikEtiketi(""), 0, 5);
        for (int etki = 1; etki <= 5; etki++)
            tablo.Controls.Add(BaslikEtiketi($"Etki {etki}"), etki, 5);

        Controls.Add(tablo);
        Boya();
    }

    /// <summary>Risk listesine göre hücrelerdeki sayıları günceller.</summary>
    public void Guncelle(IEnumerable<(int Olasilik, int Etki)> riskler)
    {
        Array.Clear(_sayilar);
        foreach (var (olasilik, etki) in riskler)
        {
            if (olasilik is >= 1 and <= 5 && etki is >= 1 and <= 5)
                _sayilar[olasilik - 1, etki - 1]++;
        }
        Boya();
    }

    private void HucreyeTiklandi(int olasilik, int etki)
    {
        if (_seciliOlasilik == olasilik && _seciliEtki == etki)
        {
            _seciliOlasilik = 0;
            _seciliEtki = 0;
        }
        else
        {
            _seciliOlasilik = olasilik;
            _seciliEtki = etki;
        }
        Boya();
        HucreSecildi?.Invoke(_seciliOlasilik, _seciliEtki);
    }

    private void Boya()
    {
        for (int o = 1; o <= 5; o++)
        {
            for (int e = 1; e <= 5; e++)
            {
                var hucre = _hucreler[o - 1, e - 1];
                int sayi = _sayilar[o - 1, e - 1];
                int skor = o * e;

                var temel = skor switch
                {
                    >= 16 => Color.FromArgb(197, 15, 31),
                    >= 10 => Color.FromArgb(232, 118, 0),
                    >= 5 => Color.FromArgb(240, 180, 0),
                    _ => Color.FromArgb(16, 124, 16)
                };

                bool secili = o == _seciliOlasilik && e == _seciliEtki;
                // Boş hücreler soluk, dolu hücreler canlı renkte
                hucre.BackColor = sayi > 0 || secili ? temel : Karistir(temel, Color.White, 0.72);
                hucre.ForeColor = skor is >= 5 and < 10 ? Color.Black : Color.White;
                hucre.Text = sayi > 0 ? sayi.ToString() : string.Empty;
                hucre.BorderStyle = secili ? BorderStyle.Fixed3D : BorderStyle.None;
            }
        }
    }

    private static Label BaslikEtiketi(string metin) => new()
    {
        Text = metin,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
    };

    private static Color Karistir(Color a, Color b, double oran) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * oran),
        (int)(a.G + (b.G - a.G) * oran),
        (int)(a.B + (b.B - a.B) * oran));
}
