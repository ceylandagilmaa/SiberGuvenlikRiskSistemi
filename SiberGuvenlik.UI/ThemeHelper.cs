using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using SiberGuvenlik.Core.Exceptions;

namespace SiberGuvenlik.UI;

/// <summary>
/// DevExpress arayüz tutarlılığı, tema değişimi ve hata/uyarı bildirimleri için yardımcı sınıf.
/// </summary>
internal static class ThemeHelper
{
    public static bool KoyuTemaAktif { get; private set; }

    public static void TemayiUygula(bool koyuTema)
    {
        KoyuTemaAktif = koyuTema;
        if (koyuTema)
            UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Darkness);
        else
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
    }

    public static PanelControl KpiKartiOlustur(string baslik, out LabelControl degerLabel, Color vurguRengi)
    {
        var kart = new PanelControl
        {
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple,
            Padding = new Padding(12),
            Margin = new Padding(6),
            Dock = DockStyle.Fill
        };

        var serit = new Panel
        {
            BackColor = vurguRengi,
            Dock = DockStyle.Top,
            Height = 4
        };

        var lblBaslik = new LabelControl
        {
            Text = baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.None,
            Height = 24
        };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        lblBaslik.Appearance.ForeColor = Color.Gray;
        lblBaslik.Appearance.TextOptions.VAlignment = VertAlignment.Bottom;

        degerLabel = new LabelControl
        {
            Text = "0",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        degerLabel.Appearance.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
        degerLabel.Appearance.ForeColor = vurguRengi;
        degerLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        kart.Controls.Add(degerLabel);
        kart.Controls.Add(lblBaslik);
        kart.Controls.Add(serit);
        return kart;
    }

    public static void GridGorunumuStandartlastir(GridView view)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsFind.AlwaysVisible = true;
        view.OptionsFind.FindNullPrompt = "Tabloda ara...";
    }

    public static void HataGoster(Exception ex, string baslik = "İşlem Hatası")
    {
        if (ex is GuvenlikDogrulamaException)
        {
            XtraMessageBox.Show(ex.Message, "Doğrulama Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        XtraMessageBox.Show(
            $"Beklenmeyen bir hata oluştu:\n{ex.Message}",
            baslik,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    public static void BilgiGoster(string mesaj, string baslik = "Bilgi")
    {
        XtraMessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
