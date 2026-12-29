using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;

namespace Restoran.UI.Formlar
{
    /// <summary>Dokunmatik ekrana uygun giriş: kişi seçilir, PIN tuşlanır.</summary>
    internal class GirisFormu : XtraForm
    {
        private readonly LookUpEdit _kisi;
        private readonly TextEdit _pin;

        public GirisFormu()
        {
            Text = "Giriş";
            ClientSize = new Size(380, 590);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var ad = Arayuz.Etiket(Uygulama.S.Ayarlar.Oku(AyarServisi.IsletmeAdi, "Restoran Otomasyonu"), 18, true);
            ad.AutoSizeMode = LabelAutoSizeMode.None;
            ad.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            ad.SetBounds(30, 24, 320, 44);

            _kisi = new LookUpEdit();
            var kisiler = Uygulama.S.Personeller.Listele();
            _kisi.Properties.DataSource = kisiler;
            _kisi.Properties.ValueMember = "Id";
            _kisi.Properties.DisplayMember = "Ad";
            _kisi.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Ad"));
            _kisi.Properties.ShowHeader = false;
            _kisi.Properties.ShowFooter = false;
            _kisi.EditValue = kisiler[0].Id;
            _kisi.SetBounds(30, 84, 320, 36);

            _pin = new TextEdit();
            _pin.Properties.UseSystemPasswordChar = true;
            _pin.Properties.MaxLength = 8;
            _pin.Properties.NullValuePrompt = "PIN";
            _pin.Properties.Appearance.Font = new Font("Segoe UI", 16f);
            _pin.Properties.Appearance.Options.UseFont = true;
            _pin.SetBounds(30, 130, 320, 44);
            _pin.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = true; Giris(); } };

            Controls.AddRange(new Control[] { ad, _kisi, _pin });

            var tuslar = new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "Sil", "0", "Giriş" };
            for (var i = 0; i < tuslar.Length; i++)
            {
                var t = tuslar[i];
                var d = Arayuz.Dugme(t, null, () => Tus(t), t == "Giriş" ? Arayuz.Mavi : (Color?)null);
                d.Appearance.Font = new Font("Segoe UI", 15f);
                d.Appearance.Options.UseFont = true;
                d.SetBounds(30 + i % 3 * 110, 192 + i / 3 * 94, 100, 84);
                Controls.Add(d);
            }
            Shown += (s, e) => _pin.Focus();
        }

        private void Tus(string t)
        {
            if (t == "Giriş") Giris();
            else if (t == "Sil") _pin.Text = "";
            else if (_pin.Text.Length < 8) _pin.Text += t;
        }

        private void Giris()
        {
            if (Arayuz.Dene(() => Uygulama.S.Personeller.Giris(KayitFormu.Id(_kisi), _pin.Text))) DialogResult = DialogResult.OK;
            else { _pin.Text = ""; _pin.Focus(); }
        }
    }
}
