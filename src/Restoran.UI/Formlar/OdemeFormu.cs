using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Restoran.Core.Modeller;
using Restoran.UI.Araclar;
using Restoran.UI.Fisler;

namespace Restoran.UI.Formlar
{
    /// <summary>Tam, parçalı veya kişi sayısına bölünmüş ödeme. Nakitte para üstünü hesaplar.</summary>
    internal class OdemeFormu : XtraForm
    {
        private readonly int _id;
        private readonly LabelControl _kalanYazi = Arayuz.Etiket("", 20, true);
        private readonly LabelControl _paraUstu = Arayuz.Etiket("", 12, true);
        private readonly SpinEdit _tutar = new SpinEdit();
        private readonly SpinEdit _verilen = new SpinEdit();
        private readonly SpinEdit _kisi = new SpinEdit();
        private readonly GridView _odemeler;

        public OdemeFormu(int id)
        {
            _id = id;
            Text = "Ödeme - adisyon #" + id;
            ClientSize = new Size(620, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            Yerlestir(_kalanYazi, 24, 14, 570, 44);
            Alan("Alınacak tutar", _tutar, 24, "n2");
            Alan("Verilen nakit", _verilen, 220, "n2");
            Alan("Kişiye böl", _kisi, 416, "n0");
            _kisi.Properties.MinValue = 1;
            _kisi.Properties.MaxValue = 50;
            _kisi.Value = 1;
            _kisi.EditValueChanged += (s, e) => KisiyeBol();
            _verilen.EditValueChanged += (s, e) => ParaUstu();
            _tutar.EditValueChanged += (s, e) => ParaUstu();
            Yerlestir(_paraUstu, 24, 142, 570, 30);

            var x = 24;
            foreach (var t in new[] { OdemeTuru.Nakit, OdemeTuru.Kart, OdemeTuru.YemekKarti, OdemeTuru.Veresiye })
            {
                var tur = t;
                var renk = t == OdemeTuru.Nakit ? Arayuz.Yesil : t == OdemeTuru.Kart ? Arayuz.Mavi : t == OdemeTuru.YemekKarti ? Arayuz.Mor : Arayuz.Turuncu;
                var d = Arayuz.Dugme(Arayuz.Yazi(t), null, () => Al(tur), renk);
                d.SetBounds(x, 184, 135, 70);
                Controls.Add(d);
                x += 145;
            }

            var panel = new PanelControl();
            panel.SetBounds(24, 274, 570, 260);
            Controls.Add(panel);
            _odemeler = Arayuz.Tablo(panel, false);
            Arayuz.Kolon(_odemeler, "Tur", "Ödeme");
            Arayuz.Kolon(_odemeler, "Tutar", "Tutar", "n2");
            Arayuz.Kolon(_odemeler, "Tarih", "Saat", "HH:mm");
            Arayuz.Kolon(_odemeler, "PersonelAd", "Alan");

            var geri = Arayuz.Dugme("Ödemeyi geri al", "sil", GeriAl, null, 180);
            geri.SetBounds(24, 552, 180, 44);
            var musteri = Arayuz.Dugme("Müşteri", "musteri", MusteriBagla, null, 120);
            musteri.SetBounds(214, 552, 120, 44);
            var yazdir = Arayuz.Dugme("Yazdır", "yazdir", () => Fis.Adisyon(_id), null, 120);
            yazdir.SetBounds(344, 552, 120, 44);
            var kapat = Arayuz.Dugme("Kapat", null, Close, null, 120);
            kapat.SetBounds(474, 552, 120, 44);
            Controls.AddRange(new Control[] { geri, musteri, yazdir, kapat });
            Load += (s, e) => Yenile();
        }

        private void Yerlestir(LabelControl l, int x, int y, int en, int boy)
        {
            l.AutoSizeMode = LabelAutoSizeMode.None;
            l.SetBounds(x, y, en, boy);
            Controls.Add(l);
        }

        private void Alan(string ad, SpinEdit s, int x, string bicim)
        {
            var l = Arayuz.Etiket(ad);
            l.Location = new Point(x, 70);
            s.Properties.EditMask = bicim;
            s.Properties.IsFloatValue = bicim != "n0";
            s.Properties.MaxValue = 9999999;
            s.SetBounds(x, 96, 178, 36);
            Controls.Add(l);
            Controls.Add(s);
        }

        private decimal Kalan => Uygulama.S.Adisyonlar.Getir(_id).Kalan;

        private void Yenile()
        {
            _odemeler.GridControl.DataSource = Uygulama.S.Adisyonlar.Odemeler(_id);
            _kalanYazi.Text = $"Kalan: {Kalan:n2} ₺";
            _verilen.Value = 0;
            KisiyeBol();
        }

        /// <summary>Kalanı kişi sayısına böler. Kuruş artarsa son kişi kalanı öder.</summary>
        private void KisiyeBol()
        {
            var kalan = Kalan;
            _tutar.Value = _kisi.Value <= 1 ? kalan : Math.Max(0.01m, Math.Floor(kalan / _kisi.Value * 100) / 100);
        }

        private void ParaUstu() =>
            _paraUstu.Text = _verilen.Value > _tutar.Value ? $"Para üstü: {_verilen.Value - _tutar.Value:n2} ₺" : "";

        private void Al(OdemeTuru tur)
        {
            var kapandi = false;
            if (!Arayuz.Dene(() => kapandi = Uygulama.S.Adisyonlar.OdemeAl(_id, tur, _tutar.Value))) return;
            if (kapandi)
            {
                if (Arayuz.Sor("Hesap kapandı. Fiş yazdırılsın mı?")) Fis.Adisyon(_id);
                DialogResult = DialogResult.OK;
                return;
            }
            if (_kisi.Value > 1) _kisi.Value -= 1;   // Bir kişi ödedi, kalan kişiler için yeniden böl
            Yenile();
        }

        private void MusteriBagla()
        {
            using (var f = new KayitFormu("Müşteri bağla"))
            {
                var m = f.Secim("Müşteri", Uygulama.S.Musteriler.Listele(), Uygulama.S.Adisyonlar.Getir(_id).MusteriId);
                f.Ac(() => Uygulama.S.Adisyonlar.MusteriBagla(_id, KayitFormu.Id(m) == 0 ? (int?)null : KayitFormu.Id(m)));
            }
            Yenile();
        }

        private void GeriAl()
        {
            var o = _odemeler.GetFocusedRow() as Odeme;
            if (o == null || !Arayuz.Sor($"{Arayuz.Yazi(o.Tur)} {o.Tutar:n2} ₺ ödeme geri alınsın mı?")) return;
            Arayuz.Dene(() => Uygulama.S.Adisyonlar.OdemeSil(o.Id));
            Yenile();
        }
    }
}
