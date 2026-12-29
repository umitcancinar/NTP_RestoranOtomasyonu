using System;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;
using Restoran.UI.Formlar;

namespace Restoran.UI.Moduller
{
    internal class PaketModulu : Modul
    {
        private readonly GridView _tablo;
        private string _sonHal;
        public override bool Canli => true;
        private Adisyon Secili => _tablo.GetFocusedRow() as Adisyon;

        public PaketModulu()
        {
            _tablo = Arayuz.Tablo(this);
            Arayuz.Kolon(_tablo, "Id", "No", "0", 50);
            Arayuz.Kolon(_tablo, "Tur", "Tür");
            Arayuz.Kolon(_tablo, "MusteriAd", "Müşteri");
            Arayuz.Kolon(_tablo, "MusteriTelefon", "Telefon");
            Arayuz.Kolon(_tablo, "MusteriAdres", "Adres", null, 220);
            Arayuz.Kolon(_tablo, "Acilis", "Saat", "HH:mm");
            Arayuz.Kolon(_tablo, "PaketDurum", "Aşama");
            Arayuz.Kolon(_tablo, "Kurye", "Kurye");
            Arayuz.Kolon(_tablo, "Toplam", "Toplam", "n2");
            Arayuz.Kolon(_tablo, "Kalan", "Kalan", "n2");
            _tablo.DoubleClick += (s, e) => Ac();
            Controls.Add(Arayuz.Serit(
                Arayuz.Dugme("Paket siparişi", "paket", YeniPaket, Arayuz.Mavi), Arayuz.Dugme("Gel-al siparişi", "ekle", YeniGelAl, Arayuz.Mavi),
                Arayuz.Dugme("Aç", "duzenle", Ac), Arayuz.Dugme("Yola çıkar", "gonder", YolaCikar), Arayuz.Dugme("Teslim edildi", "tamam", Teslim)));
        }

        public override void Yenile()
        {
            var liste = Uygulama.S.Adisyonlar.AktifPaketler();
            // Veri değişmediyse DataSource yenilenmez; arama ve sıralama bozulmaz.
            var hal = string.Join("|", liste.Select(a => $"{a.Id}:{a.Durum}:{a.PaketDurum}:{a.Kurye}:{a.Toplam}:{a.Odenen}:{a.MusteriAd}"));
            if (hal == _sonHal) return;
            _sonHal = hal;
            var seciliId = Secili?.Id;
            _tablo.GridControl.DataSource = liste;
            if (seciliId.HasValue)
                for (var i = 0; i < _tablo.DataRowCount; i++)
                    if ((_tablo.GetRow(i) as Adisyon)?.Id == seciliId.Value) { _tablo.FocusedRowHandle = i; break; }
        }

        private void YeniPaket()
        {
            var id = 0;
            var musteriler = Uygulama.S.Musteriler.Listele();
            using (var f = new KayitFormu("Paket siparişi"))
            {
                var m = f.Secim("Kayıtlı müşteri", musteriler, null);
                m.Properties.AllowNullInput = DefaultBoolean.True;
                var ad = f.Metin("ya da yeni müşteri adı", "");
                var tel = f.Metin("Telefon", "");
                var adres = f.UzunMetin("Adres", "");
                var not = f.Metin("Sipariş notu", "");
                m.EditValueChanged += (s, e) =>
                {
                    var secilen = musteriler.FirstOrDefault(x => x.Id == KayitFormu.Id(m));
                    if (secilen == null) { ad.Text = ""; tel.Text = ""; adres.Text = ""; return; }
                    ad.Text = secilen.Ad; tel.Text = secilen.Telefon; adres.Text = secilen.Adres;
                };
                if (!f.Ac(() =>
                {
                    // Adres kontrolü kayıt öncesi yapılır; hata halinde veritabanında adressiz artık müşteri kalmaz.
                    if (string.IsNullOrWhiteSpace(ad.Text)) throw new IsKuraliHatasi("Müşteri adı boş bırakılamaz.");
                    if (string.IsNullOrWhiteSpace(adres.Text)) throw new IsKuraliHatasi("Paket servis için müşteri adresi zorunludur.");

                    var secilen = musteriler.FirstOrDefault(x => x.Id == KayitFormu.Id(m));
                    // Kayıtlı müşteriden farklı bir isim yazıldıysa eski kaydı ezmek yerine yeni müşteri oluşturulur.
                    var k = (secilen != null && string.Equals(secilen.Ad, ad.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                        ? secilen
                        : new Musteri();
                    k.Ad = ad.Text; k.Telefon = tel.Text; k.Adres = adres.Text;
                    Uygulama.S.Musteriler.Kaydet(k);
                    if (!musteriler.Any(x => x.Id == k.Id)) musteriler.Add(k);
                    m.EditValue = k.Id;
                    id = Uygulama.S.Adisyonlar.PaketAc(AdisyonTuru.Paket, k.Id, not.Text);
                }, "Devam")) return;
            }
            SiparisFormu.Goster(FindForm(), id);
            Yenile();
        }

        private void YeniGelAl()
        {
            var id = 0;
            if (!Arayuz.Dene(() => id = Uygulama.S.Adisyonlar.PaketAc(AdisyonTuru.GelAl, null))) return;
            SiparisFormu.Goster(FindForm(), id);
            Yenile();
        }

        private void Ac()
        {
            var a = Secili;
            if (a == null) return;
            if (a.Durum == AdisyonDurum.Kapali) { Arayuz.Bilgi("Ödemesi alınmış. Teslim edilmesi bekleniyor."); return; }
            SiparisFormu.Goster(FindForm(), a.Id);
            Yenile();
        }

        private void YolaCikar()
        {
            var a = Secili;
            if (a == null) return;
            var kurye = KayitFormu.MetinSor("Yola çıkar", "Kurye adı", a.Kurye);
            if (kurye != null) Arayuz.Dene(() => Uygulama.S.Adisyonlar.YolaCikar(a.Id, kurye));
            Yenile();
        }

        private void Teslim()
        {
            var a = Secili;
            if (a == null) return;
            Arayuz.Dene(() => Uygulama.S.Adisyonlar.TeslimEt(a.Id));
            Yenile();
        }
    }
}
