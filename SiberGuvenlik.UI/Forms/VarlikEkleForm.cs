using DevExpress.XtraEditors;
using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Enums;
using SiberGuvenlik.Core.Interfaces;

namespace SiberGuvenlik.UI.Forms;

/// <summary>
/// Yeni bilgi varlığı eklemek için kullanılan DevExpress modal formu.
/// </summary>
public class VarlikEkleForm : XtraForm
{
    private readonly IRiskYonetimServisi _servis;
    private readonly TextEdit _txtAd = new();
    private readonly ComboBoxEdit _cmbTur = new();
    private readonly SpinEdit _spnKritiklik = new();
    private readonly TextEdit _txtSahip = new();
    private readonly MemoEdit _txtAciklama = new();
    private readonly SimpleButton _btnKaydet = new();
    private readonly SimpleButton _btnIptal = new();

    public Varlik? EklenenVarlik { get; private set; }

    public VarlikEkleForm(IRiskYonetimServisi servis)
    {
        _servis = servis;
        BilesenleriHazirla();
    }

    private void BilesenleriHazirla()
    {
        Text = "Yeni Bilgi Varlığı Ekle";
        Size = new Size(460, 380);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(16)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _cmbTur.Properties.Items.AddRange(Enum.GetValues<VarlikTuru>().Cast<object>().ToArray());
        _cmbTur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbTur.SelectedIndex = 0;

        _spnKritiklik.Properties.MinValue = 1;
        _spnKritiklik.Properties.MaxValue = 5;
        _spnKritiklik.Properties.IsFloatValue = false;
        _spnKritiklik.Value = 4;

        _txtSahip.Text = "Kişisel";

        _txtAd.Dock = DockStyle.Fill;
        _cmbTur.Dock = DockStyle.Fill;
        _spnKritiklik.Dock = DockStyle.Fill;
        _txtSahip.Dock = DockStyle.Fill;
        _txtAciklama.Dock = DockStyle.Fill;

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        layout.Controls.Add(new LabelControl { Text = "Varlık Adı:", Dock = DockStyle.Fill }, 0, 0);
        layout.Controls.Add(_txtAd, 1, 0);

        layout.Controls.Add(new LabelControl { Text = "Varlık Türü:", Dock = DockStyle.Fill }, 0, 1);
        layout.Controls.Add(_cmbTur, 1, 1);

        layout.Controls.Add(new LabelControl { Text = "Kritiklik (1-5):", Dock = DockStyle.Fill }, 0, 2);
        layout.Controls.Add(_spnKritiklik, 1, 2);

        layout.Controls.Add(new LabelControl { Text = "Sahip / Birim:", Dock = DockStyle.Fill }, 0, 3);
        layout.Controls.Add(_txtSahip, 1, 3);

        layout.Controls.Add(new LabelControl { Text = "Açıklama:", Dock = DockStyle.Fill }, 0, 4);
        layout.Controls.Add(_txtAciklama, 1, 4);

        var butonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };
        _btnKaydet.Text = "Kaydet";
        _btnKaydet.Width = 100;
        _btnKaydet.Click += async (_, _) => await KaydetAsync();

        _btnIptal.Text = "İptal";
        _btnIptal.Width = 90;
        _btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        butonPanel.Controls.Add(_btnKaydet);
        butonPanel.Controls.Add(_btnIptal);
        layout.Controls.Add(butonPanel, 1, 5);

        Controls.Add(layout);
    }

    private async Task KaydetAsync()
    {
        try
        {
            var yeniVarlik = new Varlik
            {
                Ad = _txtAd.Text,
                Tur = _cmbTur.SelectedItem is VarlikTuru tur ? tur : VarlikTuru.KisiselBilgisayar,
                KritiklikDerecesi = Convert.ToInt32(_spnKritiklik.Value),
                Sahip = _txtSahip.Text,
                Aciklama = _txtAciklama.Text
            };

            EklenenVarlik = await _servis.VarlikEkleAsync(yeniVarlik);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            ThemeHelper.HataGoster(ex, "Varlık Kayıt Hatası");
        }
    }
}
