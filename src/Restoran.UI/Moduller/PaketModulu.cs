using System;
using System.Linq;
using DevExpress.XtraGrid.Views.Grid;
using Restoran.Core.Modeller;
using Restoran.UI.Araclar;
using Restoran.UI.Formlar;

namespace Restoran.UI.Moduller
{
    internal class PaketModulu : Modul
    {
        private readonly GridView _tablo;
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
            var satir = _tablo.FocusedRowHandle;
            _tablo.GridControl.DataSource = Uygulama.S.Adisyonlar.AktifPaketler();
            _tablo.FocusedRowHandle = satir;
        }

        private void YeniPaket()
        {
            var id = 0;
            using (var f = new KayitFormu("Paket siparişi"))
            {
                var m = f.Secim("Kayıtlı müşteri", Uygulama.S.Musteriler.Listele(), null);
                var ad = f.Metin("ya da yeni müşteri adı", "");
                var tel = f.Metin("Telefon", "");
                var adres = f.UzunMetin("Adres", "");
                var not = f.Metin("Sipariş notu", "");
                m.EditValueChanged += (s, e) =>
                {
                    var secilen = Uygulama.S.Musteriler.Listele().FirstOrDefault(x => x.Id == KayitFormu.Id(m));
                    if (secilen == null) return;
                    ad.Text = secilen.Ad; tel.Text = secilen.Telefon; adres.Text = secilen.Adres;
                };
                if (!f.Ac(() =>
                {
                    // Seçilen müşterinin bilgisi burada değiştiyse kaydı da güncellenir.
                    var k = Uygulama.S.Musteriler.Listele().FirstOrDefault(x => x.Id == KayitFormu.Id(m)) ?? new Musteri();
                    k.Ad = ad.Text; k.Telefon = tel.Text; k.Adres = adres.Text;
                    Uygulama.S.Musteriler.Kaydet(k);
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
