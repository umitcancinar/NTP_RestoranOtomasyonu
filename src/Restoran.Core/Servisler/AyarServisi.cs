using System;
using Restoran.Core.Modeller;

namespace Restoran.Core.Servisler
{
    public class AyarServisi
    {
        public const string IsletmeAdi = "isletme_adi", Adres = "adres", Telefon = "telefon", FisNotu = "fis_notu", KoyuTema = "koyu_tema", MutfakFisi = "mutfak_fisi";
        private readonly Sistem _s;
        internal AyarServisi(Sistem s) { _s = s; }

        public string Oku(string anahtar, string varsayilan = "") => _s.Vt.Oku(o =>
            Convert.ToString(o.Skaler("SELECT deger FROM ayar WHERE anahtar = @anahtar", new { anahtar }) ?? varsayilan));

        public void Yaz(string anahtar, string deger)
        {
            _s.Iste(Izin.AyarYonet);
            _s.Vt.Islem(o => { o.Calistir("INSERT OR REPLACE INTO ayar (anahtar, deger) VALUES (@anahtar, @deger)", new { anahtar, deger }); });
        }

        public void Yedekle(string hedef) => _s.Vt.Yedekle(hedef);

        /// <summary>Boş veritabanına örnek menü, masa ve stok yükler. Sunum ve deneme içindir.</summary>
        public void OrnekVeriYukle()
        {
            _s.Iste(Izin.AyarYonet);
            if (_s.Urunler.Listele(true).Count > 0) throw new IsKuraliHatasi("Örnek veri yalnızca boş menüye yüklenir.");

            var salonlar = new[] { "Salon", "Bahçe", "Teras" };
            for (var i = 0; i < salonlar.Length; i++)
            {
                var salon = new Salon { Ad = salonlar[i], Sira = i };
                _s.Masalar.SalonKaydet(salon);
                for (var n = 1; n <= (i == 0 ? 10 : 6); n++)
                    _s.Masalar.Kaydet(new Masa { SalonId = salon.Id, Ad = $"{salon.Ad} {n}", Kapasite = n % 3 == 0 ? 6 : 4 });
            }

            Func<string, string, decimal, decimal, decimal, int> malzeme = (ad, birim, miktar, kritik, maliyet) =>
            {
                var m = new Malzeme { Ad = ad, Birim = birim, KritikMiktar = kritik };
                _s.Stok.Kaydet(m);
                _s.Stok.Giris(m.Id, miktar, maliyet, "Açılış stoğu");
                return m.Id;
            };
            int kiyma = malzeme("Dana kıyma", "kg", 25, 5, 620), tavuk = malzeme("Tavuk göğsü", "kg", 20, 5, 240),
                un = malzeme("Un", "kg", 50, 10, 32), peynir = malzeme("Kaşar peyniri", "kg", 12, 3, 410),
                domates = malzeme("Domates", "kg", 30, 5, 45), mercimek = malzeme("Kırmızı mercimek", "kg", 15, 3, 70),
                pirinc = malzeme("Pirinç", "kg", 25, 5, 85), makarna = malzeme("Makarna", "kg", 15, 3, 60),
                sut = malzeme("Süt", "lt", 20, 5, 42), kahve = malzeme("Kahve", "kg", 3, 1, 900),
                cay = malzeme("Çay", "kg", 5, 1, 260), kola = malzeme("Kola 330 ml", "adet", 96, 24, 28),
                ayran = malzeme("Ayran 300 ml", "adet", 8, 24, 14), su = malzeme("Su 500 ml", "adet", 120, 24, 5);

            var sira = 0;
            Func<string, string, int> kategori = (ad, renk) =>
            {
                var k = new Kategori { Ad = ad, Renk = renk, Sira = sira++ };
                _s.Urunler.KategoriKaydet(k);
                return k.Id;
            };
            Action<int, string, decimal, bool, object[]> urun = (kat, ad, fiyat, mutfak, recete) =>
            {
                var satirlar = new ReceteSatiri[recete.Length / 2];
                for (var i = 0; i < satirlar.Length; i++)
                    satirlar[i] = new ReceteSatiri { MalzemeId = (int)recete[i * 2], Miktar = Convert.ToDecimal(recete[i * 2 + 1]) };
                _s.Urunler.Kaydet(new Urun { KategoriId = kat, Ad = ad, Fiyat = fiyat, MutfagaGider = mutfak }, satirlar);
            };

            var corba = kategori("Çorbalar", "#D97706");
            urun(corba, "Mercimek çorbası", 120, true, new object[] { mercimek, 0.08m });
            urun(corba, "Domates çorbası", 130, true, new object[] { domates, 0.2m, sut, 0.05m });
            var ana = kategori("Ana yemekler", "#B91C1C");
            urun(ana, "Izgara köfte", 390, true, new object[] { kiyma, 0.18m, pirinc, 0.08m });
            urun(ana, "Tavuk şiş", 320, true, new object[] { tavuk, 0.2m, pirinc, 0.08m });
            urun(ana, "Tavuklu makarna", 290, true, new object[] { tavuk, 0.1m, makarna, 0.12m, sut, 0.1m });
            var pide = kategori("Pide ve pizza", "#7C3AED");
            urun(pide, "Kıymalı pide", 280, true, new object[] { un, 0.2m, kiyma, 0.1m });
            urun(pide, "Kaşarlı pide", 260, true, new object[] { un, 0.2m, peynir, 0.12m });
            urun(pide, "Margarita pizza", 310, true, new object[] { un, 0.2m, peynir, 0.13m, domates, 0.1m });
            var tatli = kategori("Tatlılar", "#DB2777");
            urun(tatli, "Sütlaç", 140, true, new object[] { sut, 0.2m, pirinc, 0.03m });
            urun(tatli, "Künefe", 210, true, new object[] { peynir, 0.1m });
            var icecek = kategori("İçecekler", "#0284C7");
            urun(icecek, "Çay", 30, false, new object[] { cay, 0.003m });
            urun(icecek, "Türk kahvesi", 90, true, new object[] { kahve, 0.008m });
            urun(icecek, "Kola", 80, false, new object[] { kola, 1m });
            urun(icecek, "Ayran", 50, false, new object[] { ayran, 1m });
            urun(icecek, "Su", 20, false, new object[] { su, 1m });

            _s.Musteriler.Kaydet(new Musteri { Ad = "Örnek Müşteri", Telefon = "0500 000 00 00", Adres = "Örnek Mah. Deneme Sok. No: 1" });
        }
    }
}
