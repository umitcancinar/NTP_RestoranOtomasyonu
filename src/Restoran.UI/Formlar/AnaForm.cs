using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;
using Restoran.UI.Moduller;

namespace Restoran.UI.Formlar
{
    /// <summary>
    /// Ana pencere: DevExpress FluentDesignForm. Solda AccordionControl menü, sağda seçilen modül.
    /// Kullanıcının yetkisi olmayan modül menüye hiç eklenmez.
    /// </summary>
    internal partial class AnaForm : FluentDesignForm
    {
        private readonly Dictionary<string, Modul> _moduller = new Dictionary<string, Modul>();
        private readonly Dictionary<string, Func<Modul>> _uretici = new Dictionary<string, Func<Modul>>();
        private HashSet<int> _hazirlar;
        private Modul _acik;
        private AccordionControlElement _ilk;

        public bool OturumKapatildi { get; private set; }

        public AnaForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            var s = Uygulama.S;
            Text = s.Ayarlar.Oku(AyarServisi.IsletmeAdi, "Restoran Otomasyonu") + "  |  " + s.Aktif.Ad + " (" + Arayuz.Yazi(s.Aktif.Rol) + ")";
            MenuyuOlustur();

            if (_ilk != null)
            {
                _menu.SelectedElement = _ilk;
                Load += (a, b) => Ac(_ilk.Text);
            }

            _zamanlayici.Tick += (a, b) => Tazele();
            _zamanlayici.Start();
        }

        private void MenuyuOlustur()
        {
            var servis = Grup("Servis");
            Oge(servis, "Masalar", "masa", Izin.SiparisAl, () => new MasalarModulu());
            Oge(servis, "Paket ve gel-al", "paket", Izin.SiparisAl, () => new PaketModulu());
            Oge(servis, "Mutfak", "mutfak", Izin.Mutfak, () => new MutfakModulu());
            Oge(servis, "Rezervasyonlar", "takvim", Izin.SiparisAl, () => new RezervasyonModulu());
            var isletme = Grup("İşletme");
            Oge(isletme, "Eski adisyonlar", "fis", Izin.OdemeAl, () => new GecmisModulu());
            Oge(isletme, "Müşteriler", "musteri", Izin.MusteriYonet, () => new MusteriModulu());
            Oge(isletme, "Giderler", "gider", Izin.GiderGir, () => new GiderModulu());
            Oge(isletme, "Gün sonu", "kasa", Izin.GunSonuAl, () => new GunSonuModulu());
            var yonetim = Grup("Yönetim");
            Oge(yonetim, "Raporlar", "rapor", Izin.RaporGor, () => new RaporModulu());
            Oge(yonetim, "Ürünler", "urun", Izin.UrunYonet, () => new UrunModulu());
            Oge(yonetim, "Stok", "stok", Izin.StokYonet, () => new StokModulu());
            Oge(yonetim, "Personel", "personel", Izin.PersonelYonet, () => new PersonelModulu());
            Oge(yonetim, "Ayarlar", "ayar", Izin.AyarYonet, () => new AyarlarModulu());

            var cikis = new AccordionControlElement { Text = "Oturumu kapat", Style = ElementStyle.Item };
            cikis.ImageOptions.SvgImage = Ikonlar.Al("cikis");
            cikis.Click += (a, b) => { OturumKapatildi = true; Close(); };
            _menu.Elements.Add(cikis);
        }

        private static AccordionControlElement Grup(string ad) =>
            new AccordionControlElement { Text = ad, Style = ElementStyle.Group, Expanded = true };

        private void Oge(AccordionControlElement grup, string ad, string ikon, Izin izin, Func<Modul> uret)
        {
            if (!Uygulama.S.Yetkili(izin)) return;
            var e = new AccordionControlElement { Text = ad, Style = ElementStyle.Item };
            e.ImageOptions.SvgImage = Ikonlar.Al(ikon);
            e.Click += (a, b) => Ac(ad);
            _uretici[ad] = uret;
            if (_ilk == null) _ilk = e;
            if (grup.Elements.Count == 0) _menu.Elements.Add(grup);   // Yetkisi olmayan grup menüde boş görünmesin
            grup.Elements.Add(e);
        }

        /// <summary>Modül ilk tıklandığında oluşturulur, sonra saklanır; açılışta her şey yüklenmez.</summary>
        private void Ac(string ad)
        {
            Modul m;
            if (!_moduller.TryGetValue(ad, out m))
            {
                m = _uretici[ad]();
                m.Dock = DockStyle.Fill;
                _moduller[ad] = m;
                _icerik.Controls.Add(m);
            }
            _acik = m;
            m.BringToFront();
            Arayuz.Dene(m.Yenile);
        }

        public void ZamanlayiciDurdur() => _zamanlayici.Stop();
        public void ZamanlayiciBaslat() => _zamanlayici.Start();

        /// <summary>5 saniyede bir canlı ekranları yeniler ve yeni hazır olan yemekleri bildirir.</summary>
        private void Tazele()
        {
            if (_acik != null && _acik.Canli && ActiveForm == this) _acik.Yenile();
            if (!Uygulama.S.Yetkili(Izin.SiparisAl)) return;

            var hazir = Uygulama.S.Mutfak.Bekleyenler().Where(k => k.Durum == KalemDurum.Hazir).ToList();
            if (_hazirlar != null)
            {
                var yeni = hazir.Where(k => !_hazirlar.Contains(k.Id)).ToList();
                if (yeni.Count > 0)
                    _bildirim.Show(this, "Sipariş hazır", string.Join(Environment.NewLine, yeni.Take(4).Select(k => k.Yer + ": " + k.UrunAd)));
            }
            _hazirlar = new HashSet<int>(hazir.Select(k => k.Id));
        }
    }
}
