using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;
using Restoran.UI.Fisler;

namespace Restoran.UI.Formlar
{
    /// <summary>Sipariş ekranı. Solda menü karoları, sağda adisyon.</summary>
    internal partial class SiparisFormu : XtraForm
    {
        private readonly int _id;
        private readonly List<Urun> _menu;
        private readonly List<Kategori> _kategoriListesi;
        private readonly Dictionary<int, Color> _kategoriRenkleri;
        private int _kategori;

        private AdisyonServisi A => Uygulama.S.Adisyonlar;
        private AdisyonKalem Secili => _satirlar.GetFocusedRow() as AdisyonKalem;

        public static void Goster(Form sahip, int adisyonId)
        {
            using (var f = new SiparisFormu(adisyonId)) f.ShowDialog(sahip);
            // Hiç ürün girilmeden çıkıldıysa masa boş yere dolu görünmesin.
            var a = Uygulama.S.Adisyonlar.Getir(adisyonId);
            if (a.Durum == AdisyonDurum.Acik && Uygulama.S.Adisyonlar.Kalemler(adisyonId).Count == 0 && a.Odenen == 0)
                Arayuz.Dene(() => Uygulama.S.Adisyonlar.IptalEt(adisyonId, null));
        }

        /// <summary>Visual Studio Form Designer için parametresiz kurucu.</summary>
        public SiparisFormu()
        {
            InitializeComponent();
        }

        private SiparisFormu(int id)
        {
            _id = id;
            InitializeComponent();
            TabloVeIkonlariHazirla();
            OlaylariBagla();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            _menu = Uygulama.S.Urunler.Listele();
            _kategoriListesi = Uygulama.S.Urunler.Kategoriler();
            _kategoriRenkleri = _kategoriListesi.ToDictionary(k => k.Id, k => ColorTranslator.FromHtml(k.Renk));

            btnIkram.Visible = Uygulama.S.Yetkili(Izin.IndirimVeIkram);
            btnIndirim.Visible = Uygulama.S.Yetkili(Izin.IndirimVeIkram);
            btnOdeme.Visible = Uygulama.S.Yetkili(Izin.OdemeAl);

            KategoriEkle(new Kategori { Id = 0, Ad = "Tümü", Renk = "#64748B" });
            foreach (var k in _kategoriListesi) KategoriEkle(k);

            Load += (s, e) => { bol.SplitterPosition = Math.Max(460, bol.Width - 540); UrunleriCiz(); Yenile(); };
        }

        private void TabloVeIkonlariHazirla()
        {
            Arayuz.Kolon(_satirlar, "Adet", "Adet", "0.##", 50);
            Arayuz.Kolon(_satirlar, "UrunAd", "Ürün", null, 170);
            Arayuz.Kolon(_satirlar, "Notu", "Not", null, 90);
            Arayuz.Kolon(_satirlar, "Durum", "Durum", null, 95);
            Arayuz.Kolon(_satirlar, "Tutar", "Tutar", "n2", 80);

            Ikon(btnAdet, "duzenle");
            Ikon(btnNot, "not");
            Ikon(btnSatirIptal, "sil");
            Ikon(btnIkram, "hediye");
            Ikon(btnIndirim, "indirim");
            Ikon(btnMusteri, "musteri");
            Ikon(btnTasi, "tasi");
            Ikon(btnBirlestir, "masa");
            Ikon(btnYazdir, "yazdir");
            Ikon(btnAdisyonIptal, "sil");
            Ikon(btnServis, "tamam");
            Ikon(btnGonder, "gonder", "#FFFFFF");
            Ikon(btnOdeme, "kasa", "#FFFFFF");
        }

        private static void Ikon(SimpleButton b, string ad, string renk = "#64748B")
        {
            b.ImageOptions.SvgImage = Ikonlar.Al(ad, renk);
            b.ImageOptions.SvgImageSize = new Size(20, 20);
        }

        private void OlaylariBagla()
        {
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F5) Gonder();
                else if (e.KeyCode == Keys.F8) Odeme();
                else if (e.KeyCode == Keys.Escape) Close();
            };

            _ara.EditValueChanged += (s, e) => UrunleriCiz();
            _ara.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = true; Barkod(); } };
            _urunler.ItemClick += (s, e) => UrunEkle((int)e.Item.Tag);

            _satirlar.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Value is Enum) { e.DisplayText = Arayuz.Yazi((Enum)e.Value); return; }
                if (e.Value is bool) { e.DisplayText = (bool)e.Value ? "Evet" : "Hayır"; return; }
                if (e.Column.FieldName != "Tutar" || e.ListSourceRowIndex < 0) return;
                var liste = _satirlar.DataSource as List<AdisyonKalem>;
                if (liste != null && e.ListSourceRowIndex < liste.Count && liste[e.ListSourceRowIndex].Ikram) e.DisplayText = "İkram";
            };
            _satirlar.RowStyle += (s, e) =>
            {
                var k = _satirlar.GetRow(e.RowHandle) as AdisyonKalem;
                if (k == null) return;
                if (k.Durum == KalemDurum.Iptal) e.Appearance.FontStyleDelta = FontStyle.Strikeout;
                else if (k.Durum == KalemDurum.Yeni) e.Appearance.FontStyleDelta = FontStyle.Bold;
            };

            btnAdet.Click += (s, e) => AdetDegistir();
            btnNot.Click += (s, e) => NotYaz();
            btnSatirIptal.Click += (s, e) => SatirIptal();
            btnIkram.Click += (s, e) => Ikram();
            btnIndirim.Click += (s, e) => Indirim();
            btnMusteri.Click += (s, e) => Musteri();
            btnTasi.Click += (s, e) => Tasi();
            btnBirlestir.Click += (s, e) => Birlestir();
            btnYazdir.Click += (s, e) => Fis.Adisyon(_id);
            btnAdisyonIptal.Click += (s, e) => AdisyonIptal();
            btnServis.Click += (s, e) => ServisEt();
            btnGonder.Click += (s, e) => Gonder();
            btnOdeme.Click += (s, e) => Odeme();
        }

        private void KategoriEkle(Kategori k)
        {
            var d = Arayuz.Dugme(k.Ad, null, () => { _kategori = k.Id; UrunleriCiz(); }, ColorTranslator.FromHtml(k.Renk), 140, 46);
            _kategoriler.Controls.Add(d);
        }

        private void UrunleriCiz()
        {
            var tr = new System.Globalization.CultureInfo("tr-TR").CompareInfo;
            var aranan = _ara.Text.Trim();
            _urunler.BeginUpdate();
            _urunler.Groups.Clear();
            var g = new TileGroup();
            foreach (var u in _menu.Where(u => aranan != ""
                         ? tr.IndexOf(u.Ad, aranan, System.Globalization.CompareOptions.IgnoreCase) >= 0 || u.Barkod == aranan
                         : _kategori == 0 || u.KategoriId == _kategori))
                g.Items.Add(Karo.Oge(u.Id, _kategoriRenkleri[u.KategoriId], u.Ad, "", $"{u.Fiyat:n2} ₺"));
            _urunler.Groups.Add(g);
            _urunler.EndUpdate();
        }

        private void Barkod()
        {
            var aranan = _ara.Text.Trim();
            var u = _menu.FirstOrDefault(x => x.Barkod != null && x.Barkod == aranan);
            if (u == null) return;
            UrunEkle(u.Id);
            _ara.Text = "";
        }

        private void Yenile()
        {
            var a = A.Getir(_id);
            var kalemler = A.Kalemler(_id);
            grdSatirlar.DataSource = kalemler;
            _baslik.Text = $"{a.Baslik}  #{a.Id}" + (a.MusteriAd == null ? "" : "  -  " + a.MusteriAd);
            _toplam.Text = $"{a.Kalan:n2} ₺";
            var parca = new List<string> { $"Ara toplam {a.AraToplam:n2}" };
            if (a.Indirim > 0) parca.Add($"İndirim {a.Indirim:n2}");
            if (a.Odenen > 0) parca.Add($"Ödenen {a.Odenen:n2}");
            var yeni = kalemler.Count(k => k.Durum == KalemDurum.Yeni);
            if (yeni > 0) parca.Add($"{yeni} satır mutfağa gönderilmedi");
            _detay.Text = string.Join("   |   ", parca);
        }

        /// <summary>İşi dener ve ekranı tazeler.</summary>
        private void Yap(Action is_) { Arayuz.Dene(is_); Yenile(); }

        private void SatirdaYap(Action<AdisyonKalem> is_)
        {
            var k = Secili;
            if (k == null) { Arayuz.Bilgi("Önce listeden bir satır seçin."); return; }
            Yap(() => is_(k));
        }

        private void UrunEkle(int urunId)
        {
            Yap(() => A.KalemEkle(_id, urunId, _adet.Value));
            _adet.Value = 1;
            _satirlar.MoveLast();
        }

        private void AdetDegistir() => SatirdaYap(k =>
        {
            using (var f = new KayitFormu("Adet"))
            {
                var s = f.Sayi(k.UrunAd, k.Adet, "n2", 0.5m, 999);
                f.Ac(() => A.AdetDegistir(k.Id, s.Value));
            }
        });

        private void NotYaz() => SatirdaYap(k =>
        {
            var n = KayitFormu.MetinSor("Mutfak notu", k.UrunAd, k.Notu);
            if (n != null) A.NotYaz(k.Id, n);
        });

        private void SatirIptal() => SatirdaYap(k =>
        {
            var neden = k.Durum == KalemDurum.Yeni ? "" : KayitFormu.MetinSor("İptal nedeni", k.UrunAd);
            if (neden != null) A.KalemIptal(k.Id, neden);
        });

        private void Ikram() => SatirdaYap(k => A.IkramYap(k.Id, !k.Ikram));

        private void Indirim()
        {
            var a = A.Getir(_id);
            using (var f = new KayitFormu("İndirim"))
            {
                var y = f.Sayi("Yüzde (%)", a.IndirimYuzde, "n0", 0, 100);
                var t = f.Sayi("Tutar (₺)", a.IndirimTutar);
                f.Ac(() => A.IndirimYap(_id, (int)y.Value, t.Value), "Uygula");
            }
            Yenile();
        }

        private void Musteri()
        {
            using (var f = new KayitFormu("Müşteri"))
            {
                var m = f.Secim("Müşteri", Uygulama.S.Musteriler.Listele(), A.Getir(_id).MusteriId);
                f.Ac(() => A.MusteriBagla(_id, KayitFormu.Id(m) == 0 ? (int?)null : KayitFormu.Id(m)));
            }
            Yenile();
        }

        private void Tasi()
        {
            using (var f = new KayitFormu("Masa taşı"))
            {
                var m = f.Secim("Boş masa", Uygulama.S.Masalar.Durumlar().Where(x => !x.Dolu).ToList(), null);
                f.Ac(() => { MasaSecildi(m); A.MasaTasi(_id, KayitFormu.Id(m)); }, "Taşı");
            }
            Yenile();
        }

        private void Birlestir()
        {
            var dolu = Uygulama.S.Masalar.Durumlar().Where(x => x.Dolu && x.AdisyonId != _id).ToList();
            var bitti = false;
            using (var f = new KayitFormu("Masa birleştir"))
            {
                var m = f.Secim("Bu hesap hangi masaya aktarılsın?", dolu, null);
                bitti = f.Ac(() => { MasaSecildi(m); A.Birlestir(_id, dolu.First(x => x.Id == KayitFormu.Id(m)).AdisyonId.Value); }, "Birleştir");
            }
            if (bitti) Close(); else Yenile();
        }

        private static void MasaSecildi(LookUpEdit m)
        {
            if (KayitFormu.Id(m) == 0) throw new IsKuraliHatasi("Masa seçin.");
        }

        private void AdisyonIptal()
        {
            var neden = KayitFormu.MetinSor("Adisyonu iptal et", "İptal nedeni");
            if (neden == null) return;
            if (Arayuz.Dene(() => A.IptalEt(_id, neden))) Close(); else Yenile();
        }

        private void Gonder()
        {
            var yeniler = new List<AdisyonKalem>();
            Yap(() => yeniler = A.MutfagaGonder(_id));
            var mutfaga = yeniler.Where(k => k.Durum == KalemDurum.Bekliyor).ToList();
            if (mutfaga.Count > 0 && Uygulama.S.Ayarlar.Oku(AyarServisi.MutfakFisi) == "1") Fis.Mutfak(A.Getir(_id), mutfaga);
        }

        /// <summary>Mutfağın hazırladığı satırları masaya götürüldü olarak işaretler.</summary>
        private void ServisEt()
        {
            var hazir = A.Kalemler(_id).Where(k => k.Durum == KalemDurum.Hazir).Select(k => k.Id).ToList();
            if (hazir.Count == 0) { Arayuz.Bilgi("Hazır bekleyen ürün yok."); return; }
            Yap(() => Uygulama.S.Mutfak.Ilerlet(hazir));
        }

        private void Odeme()
        {
            if (!Uygulama.S.Yetkili(Izin.OdemeAl)) return;
            var a = A.Getir(_id);
            if (a.Kalan == 0)
            {
                if (Arayuz.Sor("Ödenecek tutar yok. Hesap kapatılsın mı?") && Arayuz.Dene(() => A.OdemesizKapat(_id))) Close();
                return;
            }
            using (var f = new OdemeFormu(_id)) f.ShowDialog(this);
            if (A.Getir(_id).Durum == AdisyonDurum.Kapali) Close(); else Yenile();
        }
    }
}
