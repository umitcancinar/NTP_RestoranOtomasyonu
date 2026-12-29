using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;

namespace Restoran.UI.Formlar
{
    /// <summary>Dokunmatik ekrana uygun giriş: kişi seçilir, PIN tuşlanır.</summary>
    internal partial class GirisFormu : XtraForm
    {
        public GirisFormu()
        {
            InitializeComponent();
            OlaylariBagla();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            lblBaslik.Text = Uygulama.S.Ayarlar.Oku(AyarServisi.IsletmeAdi, "Restoran Otomasyonu");
            var kisiler = Uygulama.S.Personeller.Listele();
            lueKisi.Properties.DataSource = kisiler;
            if (kisiler.Count > 0) lueKisi.EditValue = kisiler[0].Id;
        }

        private void OlaylariBagla()
        {
            txtPin.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = true; Giris(); } };
            foreach (var d in new[] { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9, btnSil, btnGiris })
            {
                var tus = d.Text;
                d.Click += (s, e) => Tus(tus);
            }
            Shown += (s, e) => txtPin.Focus();
        }

        private void Tus(string t)
        {
            if (t == "Giriş") Giris();
            else if (t == "Sil") txtPin.Text = "";
            else if (txtPin.Text.Length < 8) txtPin.Text += t;
        }

        private void Giris()
        {
            if (Arayuz.Dene(() => Uygulama.S.Personeller.Giris(KayitFormu.Id(lueKisi), txtPin.Text))) DialogResult = DialogResult.OK;
            else { txtPin.Text = ""; txtPin.Focus(); }
        }
    }
}
