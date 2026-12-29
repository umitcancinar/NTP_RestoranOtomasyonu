using DevExpress.XtraEditors;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;
using System.Windows.Forms;

namespace Restoran.UI.Formlar
{
    /// <summary>Yalnızca ilk açılışta görünür. Hazır şifre yoktur, yöneticinin PIN'ini kullanan belirler.</summary>
    internal class IlkKurulumFormu : KayitFormu
    {
        private readonly TextEdit _isletme, _ad, _pin, _pin2;
        private readonly CheckEdit _ornek;

        public IlkKurulumFormu() : base("Restoran Otomasyonu - ilk kurulum")
        {
            StartPosition = FormStartPosition.CenterScreen;
            _isletme = Metin("İşletme adı", "");
            _ad = Metin("Yönetici adı", "");
            _pin = Pin("Yönetici PIN'i (4-8 rakam)");
            _pin2 = Pin("PIN tekrar");
            _ornek = Onay("Örnek menü, masa ve stokla başla", true);
        }

        public new DialogResult ShowDialog() => Ac(Kur, "Kurulumu bitir") ? DialogResult.OK : DialogResult.Cancel;

        private void Kur()
        {
            var s = Uygulama.S;
            if (string.IsNullOrWhiteSpace(_isletme.Text)) throw new IsKuraliHatasi("İşletme adını yazın.");
            if (_pin.Text != _pin2.Text) throw new IsKuraliHatasi("PIN'ler aynı değil.");
            s.Personeller.IlkYonetici(_ad.Text, _pin.Text);
            s.Personeller.Giris(s.Personeller.Listele()[0].Id, _pin.Text);
            s.Ayarlar.Yaz(AyarServisi.IsletmeAdi, _isletme.Text.Trim());
            s.Ayarlar.Yaz(AyarServisi.FisNotu, "Afiyet olsun, yine bekleriz.");
            if (_ornek.Checked) s.Ayarlar.OrnekVeriYukle();
            s.Personeller.Cikis();
        }
    }
}
