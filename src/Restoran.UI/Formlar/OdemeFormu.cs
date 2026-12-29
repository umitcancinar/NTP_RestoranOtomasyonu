using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Restoran.Core.Modeller;
using Restoran.UI.Araclar;
using Restoran.UI.Fisler;

namespace Restoran.UI.Formlar
{
    /// <summary>Tam, parçalı veya kişi sayısına bölünmüş ödeme. Nakitte para üstünü hesaplar.</summary>
    internal partial class OdemeFormu : XtraForm
    {
        private readonly int _id;

        /// <summary>Visual Studio Form Designer için parametresiz kurucu.</summary>
        public OdemeFormu()
        {
            InitializeComponent();
        }

        public OdemeFormu(int id)
        {
            _id = id;
            InitializeComponent();
            TabloVeIkonlariHazirla();
            OlaylariBagla();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            Text = "Ödeme - adisyon #" + id;
            Load += (s, e) => Yenile();
        }

        private void TabloVeIkonlariHazirla()
        {
            Arayuz.Kolon(viewOdemeler, "Tur", "Ödeme");
            Arayuz.Kolon(viewOdemeler, "Tutar", "Tutar", "n2");
            Arayuz.Kolon(viewOdemeler, "Tarih", "Saat", "HH:mm");
            Arayuz.Kolon(viewOdemeler, "PersonelAd", "Alan");
            viewOdemeler.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Value is Enum) e.DisplayText = Arayuz.Yazi((Enum)e.Value);
            };

            btnGeriAl.ImageOptions.SvgImage = Ikonlar.Al("sil");
            btnGeriAl.ImageOptions.SvgImageSize = new Size(20, 20);
            btnMusteri.ImageOptions.SvgImage = Ikonlar.Al("musteri");
            btnMusteri.ImageOptions.SvgImageSize = new Size(20, 20);
            btnYazdir.ImageOptions.SvgImage = Ikonlar.Al("yazdir");
            btnYazdir.ImageOptions.SvgImageSize = new Size(20, 20);
        }

        private void OlaylariBagla()
        {
            spnKisi.EditValueChanged += (s, e) => KisiyeBol();
            spnVerilen.EditValueChanged += (s, e) => ParaUstu();
            spnTutar.EditValueChanged += (s, e) => ParaUstu();

            btnNakit.Click += (s, e) => Al(OdemeTuru.Nakit);
            btnKart.Click += (s, e) => Al(OdemeTuru.Kart);
            btnYemekKarti.Click += (s, e) => Al(OdemeTuru.YemekKarti);
            btnVeresiye.Click += (s, e) => Al(OdemeTuru.Veresiye);

            btnGeriAl.Click += (s, e) => GeriAl();
            btnMusteri.Click += (s, e) => MusteriBagla();
            btnYazdir.Click += (s, e) => Fis.Adisyon(_id);
            btnKapat.Click += (s, e) => Close();
        }

        private decimal Kalan => Uygulama.S.Adisyonlar.Getir(_id).Kalan;

        private void Yenile()
        {
            grdOdemeler.DataSource = Uygulama.S.Adisyonlar.Odemeler(_id);
            lblKalan.Text = $"Kalan: {Kalan:n2} ₺";
            spnVerilen.Value = 0;
            KisiyeBol();
        }

        /// <summary>Kalanı kişi sayısına böler. Kuruş artarsa son kişi kalanı öder.</summary>
        private void KisiyeBol()
        {
            var kalan = Kalan;
            spnTutar.Value = spnKisi.Value <= 1 ? kalan : Math.Max(0.01m, Math.Floor(kalan / spnKisi.Value * 100) / 100);
        }

        private void ParaUstu() =>
            lblParaUstu.Text = spnVerilen.Value > spnTutar.Value ? $"Para üstü: {spnVerilen.Value - spnTutar.Value:n2} ₺" : "";

        private void Al(OdemeTuru tur)
        {
            var kapandi = false;
            if (!Arayuz.Dene(() => kapandi = Uygulama.S.Adisyonlar.OdemeAl(_id, tur, spnTutar.Value))) return;
            if (kapandi)
            {
                if (Arayuz.Sor("Hesap kapandı. Fiş yazdırılsın mı?")) Fis.Adisyon(_id);
                DialogResult = DialogResult.OK;
                return;
            }
            if (spnKisi.Value > 1) spnKisi.Value -= 1;   // Bir kişi ödedi, kalan kişiler için yeniden böl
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
            var o = viewOdemeler.GetFocusedRow() as Odeme;
            if (o == null || !Arayuz.Sor($"{Arayuz.Yazi(o.Tur)} {o.Tutar:n2} ₺ ödeme geri alınsın mı?")) return;
            Arayuz.Dene(() => Uygulama.S.Adisyonlar.OdemeSil(o.Id));
            Yenile();
        }
    }
}
