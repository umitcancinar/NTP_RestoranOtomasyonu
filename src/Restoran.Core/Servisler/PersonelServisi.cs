using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Restoran.Core.Modeller;
using Restoran.Core.Veri;

namespace Restoran.Core.Servisler
{
    public class PersonelServisi
    {
        private const int Tekrar = 100000;
        private const int DenemeHakki = 5;
        private readonly Sistem _s;
        private readonly Dictionary<int, int> _hatali = new Dictionary<int, int>();
        private readonly Dictionary<int, DateTime> _kilit = new Dictionary<int, DateTime>();

        internal PersonelServisi(Sistem s) { _s = s; }

        private class PinKaydi
        {
            public string PinOzet { get; set; }
            public string PinTuz { get; set; }
        }

        public bool HicYok() => _s.Vt.Oku(o => o.Sayi("SELECT COUNT(*) FROM personel")) == 0;

        public List<Personel> Listele(bool pasifler = false) => _s.Vt.Oku(o =>
            o.Sorgu<Personel>("SELECT id, ad, rol, aktif FROM personel WHERE aktif = 1 OR @pasifler = 1 ORDER BY rol, ad", new { pasifler }));

        /// <summary>Program ilk açıldığında, henüz kimse yokken yöneticiyi oluşturur.</summary>
        public void IlkYonetici(string ad, string pin)
        {
            if (!HicYok()) throw new IsKuraliHatasi("Kurulum zaten yapılmış.");
            PinKontrol(pin);
            _s.Vt.Islem(o => Ekle(o, new Personel { Ad = Sistem.Zorunlu(ad, "Ad"), Rol = Rol.Yonetici }, pin));
        }

        public Personel Giris(int id, string pin)
        {
            DateTime kilit;
            if (_kilit.TryGetValue(id, out kilit) && kilit > _s.Saat())
                throw new IsKuraliHatasi("Çok fazla hatalı deneme. Biraz bekleyip tekrar deneyin.");

            var kisi = Listele().FirstOrDefault(x => x.Id == id);
            var kayit = _s.Vt.Oku(o => o.Tek<PinKaydi>("SELECT pin_ozet, pin_tuz FROM personel WHERE id = @id", new { id }));
            if (kisi == null || kayit == null || !Esit(Ozet(pin ?? "", kayit.PinTuz), kayit.PinOzet))
            {
                int n;
                _hatali.TryGetValue(id, out n);
                _hatali[id] = ++n;
                if (n >= DenemeHakki)
                {
                    _kilit[id] = _s.Saat().AddSeconds(30);
                    _hatali[id] = 0;
                }
                throw new IsKuraliHatasi("PIN hatalı.");
            }
            _hatali.Remove(id);
            _s.Aktif = kisi;
            _s.Vt.Islem(o => _s.Logla(o, "Giriş", kisi.Ad));
            return kisi;
        }

        public void Cikis() => _s.Aktif = null;

        /// <summary>Yeni kayıtta PIN zorunlu, düzenlemede boş bırakılırsa eski PIN kalır.</summary>
        public void Kaydet(Personel p, string pin)
        {
            _s.Iste(Izin.PersonelYonet);
            p.Ad = Sistem.Zorunlu(p.Ad, "Ad");
            if (p.Id == 0 || !string.IsNullOrEmpty(pin)) PinKontrol(pin);
            _s.Vt.Islem(o =>
            {
                if (o.Sayi("SELECT COUNT(*) FROM personel WHERE ad = @Ad AND id <> @Id", new { p.Ad, p.Id }) > 0)
                    throw new IsKuraliHatasi("Bu adda bir personel zaten var.");
                if (p.Id == 0) Ekle(o, p, pin);
                else
                {
                    o.Calistir("UPDATE personel SET ad = @Ad, rol = @Rol, aktif = @Aktif WHERE id = @Id", new { p.Ad, p.Rol, p.Aktif, p.Id });
                    if (!string.IsNullOrEmpty(pin))
                    {
                        var tuz = YeniTuz();
                        o.Calistir("UPDATE personel SET pin_ozet = @ozet, pin_tuz = @tuz WHERE id = @Id", new { ozet = Ozet(pin, tuz), tuz, p.Id });
                    }
                }
                if (o.Sayi("SELECT COUNT(*) FROM personel WHERE rol = 1 AND aktif = 1") == 0)
                    throw new IsKuraliHatasi("En az bir aktif yönetici kalmalı.");
                _s.Logla(o, "Personel kaydı", p.Ad);
            });
        }

        private static void Ekle(Oturum o, Personel p, string pin)
        {
            var tuz = YeniTuz();
            p.Id = o.Ekle("INSERT INTO personel (ad, rol, pin_ozet, pin_tuz, aktif) VALUES (@Ad, @Rol, @ozet, @tuz, @Aktif)",
                new { p.Ad, p.Rol, ozet = Ozet(pin, tuz), tuz, p.Aktif });
        }

        private static void PinKontrol(string pin)
        {
            if (pin == null || pin.Length < 4 || pin.Length > 8 || !pin.All(c => c >= '0' && c <= '9'))
                throw new IsKuraliHatasi("PIN 4 ile 8 rakam arasında olmalı.");
        }

        private static string YeniTuz()
        {
            var b = new byte[16];
            using (var r = RandomNumberGenerator.Create()) r.GetBytes(b);
            return Convert.ToBase64String(b);
        }

        /// <summary>PIN'in kendisi saklanmaz; geri döndürülemeyen özeti (PBKDF2) saklanır.</summary>
        private static string Ozet(string pin, string tuz)
        {
#if NET
            return Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(pin, Convert.FromBase64String(tuz), Tekrar, HashAlgorithmName.SHA256, 32));
#else
            using (var k = new Rfc2898DeriveBytes(pin, Convert.FromBase64String(tuz), Tekrar, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(k.GetBytes(32));
#endif
        }

        private static bool Esit(string a, string b)
        {
            if (a.Length != b.Length) return false;
            var fark = 0;
            for (var i = 0; i < a.Length; i++) fark |= a[i] ^ b[i];
            return fark == 0;
        }
    }
}
