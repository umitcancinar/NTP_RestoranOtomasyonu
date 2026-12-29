using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;
using Restoran.UI.Fisler;

namespace Restoran.UI.Moduller
{
    /// <summary>Üstünde tarih aralığı seçimi olan sayfaların ortak kısmı.</summary>
    internal abstract class TarihliModul : Modul
    {
        private readonly DateEdit _bas = new DateEdit { Width = 130, Margin = new Padding(4, 10, 4, 4) };
        private readonly DateEdit _bit = new DateEdit { Width = 130, Margin = new Padding(4, 10, 4, 4) };
        protected DateTime Bas => _bas.DateTime.Date;
        protected DateTime Bit => _bit.DateTime.Date.AddDays(1);

        protected FlowLayoutPanel TarihSeridi(int gunOnce, params Control[] ekler)
        {
            _bas.DateTime = DateTime.Today.AddDays(-gunOnce);
            _bit.DateTime = DateTime.Today;
            EventHandler degisti = (s, e) => Yenile();
            _bas.EditValueChanged += degisti;
            _bit.EditValueChanged += degisti;
            var serit = Arayuz.Serit(_bas, Arayuz.Etiket("-"), _bit,
                Arayuz.Dugme("Bugün", null, () => Ayarla(DateTime.Today), null, 80),
                Arayuz.Dugme("Bu ay", null, () => Ayarla(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)), null, 80));
            serit.Controls.AddRange(ekler);
            return serit;
        }

        private void Ayarla(DateTime bas)
        {
            _bas.DateTime = bas;
            _bit.DateTime = DateTime.Today;
        }
    }

    /// <summary>Eski adisyonlar: ara, içini gör, yeniden yazdır.</summary>
    internal class GecmisModulu : TarihliModul
    {
        private readonly GridView _tablo, _satirlar;

        public GecmisModulu()
        {
            var bol = new SplitContainerControl { Dock = DockStyle.Fill, FixedPanel = SplitFixedPanel.Panel2 };
            Controls.Add(bol);
            _tablo = Arayuz.Tablo(bol.Panel1);
            Arayuz.Kolon(_tablo, "Id", "No", "0", 50);
            Arayuz.Kolon(_tablo, "Kapanis", "Kapanış", "dd.MM.yyyy HH:mm", 120);
            Arayuz.Kolon(_tablo, "Tur", "Tür");
            Arayuz.Kolon(_tablo, "MasaAd", "Masa");
            Arayuz.Kolon(_tablo, "MusteriAd", "Müşteri");
            Arayuz.Kolon(_tablo, "PersonelAd", "Personel");
            Arayuz.Kolon(_tablo, "Durum", "Durum");
            Arayuz.Kolon(_tablo, "IptalNedeni", "İptal nedeni");
            Arayuz.Kolon(_tablo, "Indirim", "İndirim", "n2");
            Arayuz.Kolon(_tablo, "Toplam", "Toplam", "n2", 90, true);
            _tablo.OptionsView.ShowGroupPanel = true;
            _tablo.GroupPanelText = "Gruplamak için kolon başlığını buraya sürükleyin";
            _satirlar = Arayuz.Tablo(bol.Panel2, false);
            Arayuz.Kolon(_satirlar, "Adet", "Adet", "0.##", 45);
            Arayuz.Kolon(_satirlar, "UrunAd", "Ürün", null, 150);
            Arayuz.Kolon(_satirlar, "Durum", "Durum");
            Arayuz.Kolon(_satirlar, "Ikram", "İkram", null, 50);
            Arayuz.Kolon(_satirlar, "Tutar", "Tutar", "n2");
            _tablo.FocusedRowObjectChanged += (s, e) =>
            {
                var a = _tablo.GetFocusedRow() as Adisyon;
                _satirlar.GridControl.DataSource = a == null ? null : Uygulama.S.Adisyonlar.Kalemler(a.Id);
            };
            Controls.Add(TarihSeridi(7,
                Arayuz.Dugme("Fişi göster", "yazdir", () => { var a = _tablo.GetFocusedRow() as Adisyon; if (a != null) Fis.Adisyon(a.Id); }),
                Arayuz.Dugme("Excel'e aktar", "excel", () => Arayuz.ExcelAktar(_tablo, "Adisyonlar"))));
            Load += (s, e) => bol.SplitterPosition = Math.Max(520, bol.Width - 460);
        }

        public override void Yenile() => _tablo.GridControl.DataSource = Uygulama.S.Adisyonlar.Gecmis(Bas, Bit);
    }

    internal class MusteriModulu : Modul
    {
        private readonly GridView _tablo;
        private Musteri Secili => _tablo.GetFocusedRow() as Musteri;

        public MusteriModulu()
        {
            _tablo = Arayuz.Tablo(this);
            Arayuz.Kolon(_tablo, "Ad", "Müşteri", null, 160);
            Arayuz.Kolon(_tablo, "Telefon", "Telefon");
            Arayuz.Kolon(_tablo, "Adres", "Adres", null, 220);
            Arayuz.Kolon(_tablo, "SiparisSayisi", "Sipariş", "0", 60);
            Arayuz.Kolon(_tablo, "ToplamHarcama", "Toplam harcama", "n2");
            Arayuz.Kolon(_tablo, "SonSiparis", "Son sipariş", "dd.MM.yyyy");
            Arayuz.Kolon(_tablo, "Bakiye", "Borç", "n2", 90, true);
            _tablo.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "Bakiye" && e.CellValue is decimal && (decimal)e.CellValue > 0) e.Appearance.ForeColor = Arayuz.Kirmizi;
            };
            _tablo.DoubleClick += (s, e) => Duzenle(Secili);
            Controls.Add(Arayuz.Serit(
                Arayuz.Dugme("Yeni müşteri", "ekle", () => Duzenle(new Musteri()), Arayuz.Mavi), Arayuz.Dugme("Düzenle", "duzenle", () => Duzenle(Secili)),
                Arayuz.Dugme("Tahsilat al", "kasa", Tahsilat), Arayuz.Dugme("Hesap hareketleri", "fis", Hareketler, null, 180),
                Arayuz.Dugme("Sil", "sil", Sil, null, 100), Arayuz.Dugme("Excel'e aktar", "excel", () => Arayuz.ExcelAktar(_tablo, "Müşteriler"))));
        }

        public override void Yenile() => _tablo.GridControl.DataSource = Uygulama.S.Musteriler.Listele();

        private void Duzenle(Musteri m)
        {
            if (m == null) return;
            using (var f = new KayitFormu(m.Id == 0 ? "Yeni müşteri" : "Müşteri düzenle"))
            {
                var ad = f.Metin("Ad soyad", m.Ad);
                var tel = f.Metin("Telefon", m.Telefon);
                var adres = f.UzunMetin("Adres", m.Adres);
                var not = f.UzunMetin("Not", m.Notu);
                f.Ac(() =>
                {
                    m.Ad = ad.Text; m.Telefon = tel.Text; m.Adres = adres.Text; m.Notu = not.Text;
                    Uygulama.S.Musteriler.Kaydet(m);
                });
            }
            Yenile();
        }

        private void Tahsilat()
        {
            var m = Secili;
            if (m == null) return;
            if (m.Bakiye <= 0) { Arayuz.Bilgi("Bu müşterinin borcu yok."); return; }
            using (var f = new KayitFormu("Tahsilat - " + m.Ad))
            {
                var t = f.Sayi("Tutar (₺)", m.Bakiye);
                var tur = f.Secim("Ödeme şekli", Arayuz.Secenekler<OdemeTuru>(x => x != OdemeTuru.Veresiye), 1);
                f.Ac(() => Uygulama.S.Musteriler.Tahsilat(m.Id, t.Value, (OdemeTuru)KayitFormu.Id(tur)), "Tahsil et");
            }
            Yenile();
        }

        private void Hareketler()
        {
            var m = Secili;
            if (m == null) return;
            using (var f = new XtraForm { Text = "Hesap hareketleri - " + m.Ad, Size = new System.Drawing.Size(760, 520), StartPosition = FormStartPosition.CenterParent })
            {
                var v = Arayuz.Tablo(f);
                Arayuz.Kolon(v, "Tarih", "Tarih", "dd.MM.yyyy HH:mm");
                Arayuz.Kolon(v, "Aciklama", "Açıklama");
                Arayuz.Kolon(v, "Tutar", "Tutar (borç +, tahsilat -)", "n2", 0, true);
                Arayuz.Kolon(v, "PersonelAd", "Personel");
                v.GridControl.DataSource = Uygulama.S.Musteriler.Hareketler(m.Id);
                f.ShowDialog(FindForm());
            }
        }

        private void Sil()
        {
            var m = Secili;
            if (m == null || !Arayuz.Sor(m.Ad + " silinsin mi?")) return;
            Arayuz.Dene(() => Uygulama.S.Musteriler.Sil(m.Id));
            Yenile();
        }
    }

    internal class RezervasyonModulu : Modul
    {
        private readonly GridView _tablo;
        private Rezervasyon Secili => _tablo.GetFocusedRow() as Rezervasyon;

        public RezervasyonModulu()
        {
            _tablo = Arayuz.Tablo(this);
            Arayuz.Kolon(_tablo, "Tarih", "Tarih", "dd.MM.yyyy HH:mm");
            Arayuz.Kolon(_tablo, "MusteriAd", "Müşteri");
            Arayuz.Kolon(_tablo, "Telefon", "Telefon");
            Arayuz.Kolon(_tablo, "MasaAd", "Masa");
            Arayuz.Kolon(_tablo, "Kisi", "Kişi", "0", 50);
            Arayuz.Kolon(_tablo, "Notu", "Not");
            Arayuz.Kolon(_tablo, "Durum", "Durum");
            _tablo.DoubleClick += (s, e) => Duzenle(Secili);
            Controls.Add(Arayuz.Serit(
                Arayuz.Dugme("Yeni rezervasyon", "ekle", () => Duzenle(new Rezervasyon { Tarih = DateTime.Now.Date.AddHours(DateTime.Now.Hour + 2) }), Arayuz.Mavi, 180),
                Arayuz.Dugme("Düzenle", "duzenle", () => Duzenle(Secili)), Arayuz.Dugme("Bekliyor", "yenile", () => Durum(RezervasyonDurum.Bekliyor), null, 110),
                Arayuz.Dugme("Geldi", "tamam", () => Durum(RezervasyonDurum.Geldi), null, 100),
                Arayuz.Dugme("Gelmedi", null, () => Durum(RezervasyonDurum.Gelmedi), null, 100), Arayuz.Dugme("İptal", "sil", () => Durum(RezervasyonDurum.Iptal), null, 100)));
        }

        // Rezervasyon geleceğe dönüktür: bugünden sonraki 60 gün listelenir.
        public override void Yenile() =>
            _tablo.GridControl.DataSource = Uygulama.S.Masalar.Rezervasyonlar(DateTime.Today, DateTime.Today.AddDays(60));

        private void Duzenle(Rezervasyon r)
        {
            if (r == null) return;
            using (var f = new KayitFormu("Rezervasyon"))
            {
                var ad = f.Metin("Müşteri", r.MusteriAd);
                var tel = f.Metin("Telefon", r.Telefon);
                var tarih = f.Tarih("Tarih ve saat", r.Tarih);
                var masa = f.Secim("Masa", Uygulama.S.Masalar.Listele(), r.MasaId);
                var kisi = f.Sayi("Kişi", r.Kisi, "n0", 1, 100);
                var not = f.Metin("Not", r.Notu);
                f.Ac(() =>
                {
                    r.MusteriAd = ad.Text; r.Telefon = tel.Text; r.Tarih = tarih.DateTime; r.MasaId = KayitFormu.Id(masa);
                    r.Kisi = (int)kisi.Value; r.Notu = not.Text;
                    Uygulama.S.Masalar.RezervasyonKaydet(r);
                });
            }
            Yenile();
        }

        private void Durum(RezervasyonDurum d)
        {
            var r = Secili;
            if (r == null) return;
            r.Durum = d;
            Arayuz.Dene(() => Uygulama.S.Masalar.RezervasyonKaydet(r));
            Yenile();
        }
    }

    internal class GiderModulu : TarihliModul
    {
        private readonly GridView _tablo;

        public GiderModulu()
        {
            _tablo = Arayuz.Tablo(this);
            Arayuz.Kolon(_tablo, "Tarih", "Tarih", "dd.MM.yyyy HH:mm");
            Arayuz.Kolon(_tablo, "Kategori", "Tür");
            Arayuz.Kolon(_tablo, "Aciklama", "Açıklama", null, 240);
            Arayuz.Kolon(_tablo, "OdemeTuru", "Ödeme");
            Arayuz.Kolon(_tablo, "Tutar", "Tutar", "n2", 90, true);
            Arayuz.Kolon(_tablo, "PersonelAd", "Giren");
            Controls.Add(TarihSeridi(30, Arayuz.Dugme("Yeni gider", "ekle", Yeni, Arayuz.Mavi),
                Arayuz.Dugme("Excel'e aktar", "excel", () => Arayuz.ExcelAktar(_tablo, "Giderler"))));
        }

        public override void Yenile() => _tablo.GridControl.DataSource = Uygulama.S.Kasa.Giderler(Bas, Bit);

        private void Yeni()
        {
            using (var f = new KayitFormu("Yeni gider"))
            {
                var tur = new ComboBoxEdit();
                tur.Properties.Items.AddRange(new object[] { "Kira", "Elektrik, su, gaz", "Maaş", "Market", "Temizlik", "Bakım", "Diğer" });
                f.Ekle("Gider türü", tur);
                var ac = f.Metin("Açıklama", "");
                var tutar = f.Sayi("Tutar (₺)", 0);
                var od = f.Secim("Ödeme şekli", Arayuz.Secenekler<OdemeTuru>(x => x == OdemeTuru.Nakit || x == OdemeTuru.Kart), 1);
                f.Ac(() => Uygulama.S.Kasa.GiderEkle(new Gider { Kategori = tur.Text, Aciklama = ac.Text, Tutar = tutar.Value, OdemeTuru = (OdemeTuru)KayitFormu.Id(od) }));
            }
            Yenile();
        }
    }

    internal class GunSonuModulu : Modul
    {
        private readonly GridView _tablo;
        private readonly LabelControl _ozet = Arayuz.Etiket("", 11);

        public GunSonuModulu()
        {
            _tablo = Arayuz.Tablo(this, false);
            Arayuz.Kolon(_tablo, "Bitis", "Kapanış", "dd.MM.yyyy HH:mm", 120);
            Arayuz.Kolon(_tablo, "Nakit", "Nakit", "n2");
            Arayuz.Kolon(_tablo, "Kart", "Kart", "n2");
            Arayuz.Kolon(_tablo, "YemekKarti", "Yemek kartı", "n2");
            Arayuz.Kolon(_tablo, "Veresiye", "Veresiye", "n2");
            Arayuz.Kolon(_tablo, "ToplamSatis", "Toplam", "n2");
            Arayuz.Kolon(_tablo, "BeklenenNakit", "Beklenen nakit", "n2");
            Arayuz.Kolon(_tablo, "SayilanNakit", "Sayılan nakit", "n2");
            Arayuz.Kolon(_tablo, "Fark", "Fark", "n2");
            Arayuz.Kolon(_tablo, "PersonelAd", "Alan");
            _tablo.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "Fark" && e.CellValue is decimal && (decimal)e.CellValue < 0) e.Appearance.ForeColor = Arayuz.Kirmizi;
            };
            Controls.Add(Arayuz.Serit(_ozet));
            Controls.Add(Arayuz.Serit(Arayuz.Dugme("Gün sonu al", "kasa", Al, Arayuz.Mavi),
                Arayuz.Dugme("Raporu göster", "yazdir", () => { var g = _tablo.GetFocusedRow() as GunSonu; if (g != null) Fis.GunSonu(g); })));
        }

        public override void Yenile()
        {
            _tablo.GridControl.DataSource = Uygulama.S.Kasa.Gecmis();
            var g = Uygulama.S.Kasa.Hazirla(0);
            _ozet.Text = $"Son gün sonundan beri ({g.Baslangic:dd.MM HH:mm}):  Nakit {g.Nakit:n2}   Kart {g.Kart:n2}   Yemek kartı {g.YemekKarti:n2}   " +
                         $"Veresiye {g.Veresiye:n2}   Toplam {g.ToplamSatis:n2} ₺   Açık adisyon: {Uygulama.S.Kasa.AcikAdisyonSayisi()}";
        }

        private void Al()
        {
            if (Uygulama.S.Kasa.AcikAdisyonSayisi() > 0) { Arayuz.Bilgi("Önce açık adisyonları kapatın."); return; }
            GunSonu sonuc = null;
            using (var f = new KayitFormu("Gün sonu"))
            {
                var acilis = f.Sayi("Gün başında kasadaki nakit (₺)", 0);
                var sayilan = f.Sayi("Şimdi kasada sayılan nakit (₺)", 0);
                f.Ac(() => sonuc = Uygulama.S.Kasa.GunSonuAl(acilis.Value, sayilan.Value), "Gün sonu al");
            }
            Yenile();
            if (sonuc != null) Fis.GunSonu(sonuc);
        }
    }
}
