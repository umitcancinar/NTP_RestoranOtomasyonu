using System;
using System.Collections.Generic;
using Restoran.Core.Modeller;
using Restoran.Core.Veri;

namespace Restoran.Core.Servisler
{
    public class KasaServisi
    {
        private readonly Sistem _s;
        internal KasaServisi(Sistem s) { _s = s; }

        public List<Gider> Giderler(DateTime bas, DateTime bit) => _s.Vt.Oku(o => o.Sorgu<Gider>(
            @"SELECT g.*, p.ad AS personel_ad FROM gider g JOIN personel p ON p.id = g.personel_id
              WHERE g.tarih >= @bas AND g.tarih < @bit ORDER BY g.id DESC", new { bas, bit }));

        public void GiderEkle(Gider g)
        {
            _s.Iste(Izin.GiderGir);
            g.Kategori = Sistem.Zorunlu(g.Kategori, "Gider türü");
            if (g.Tutar <= 0) throw new IsKuraliHatasi("Tutar sıfırdan büyük olmalı.");
            _s.Vt.Islem(o =>
            {
                g.Tarih = _s.Saat();
                g.Id = o.Ekle(@"INSERT INTO gider (kategori, aciklama, tutar, odeme_turu, tarih, personel_id)
                                VALUES (@Kategori, @Aciklama, @kurus, @OdemeTuru, @Tarih, @kisi)",
                    new { g.Kategori, g.Aciklama, kurus = Oturum.Kurus(g.Tutar), g.OdemeTuru, g.Tarih, kisi = _s.Aktif.Id });
            });
        }

        public List<GunSonu> Gecmis() => _s.Vt.Oku(o => o.Sorgu<GunSonu>(
            "SELECT g.*, p.ad AS personel_ad FROM gun_sonu g JOIN personel p ON p.id = g.personel_id ORDER BY g.id DESC"));

        public int AcikAdisyonSayisi() => _s.Vt.Oku(o => o.Sayi("SELECT COUNT(*) FROM adisyon WHERE durum = 1"));

        /// <summary>Son gün sonundan bu ana kadar kasada ne olması gerektiğini hesaplar.</summary>
        public GunSonu Hazirla(decimal acilisNakit)
        {
            _s.Iste(Izin.GunSonuAl);
            return _s.Vt.Oku(o => Hesapla(o, acilisNakit));
        }

        private GunSonu Hesapla(Oturum o, decimal acilisNakit)
        {
            // İki gün sonu arası boşluk ya da çakışma olmasın diye başlangıç, bir öncekinin bitişidir.
            // İlk gün sonunda gider veya tahsilat ilk adisyondan önce girilmiş olabilir; tüm kayıtların en erkeni alınır.
            var son = o.Skaler("SELECT MAX(bitis) FROM gun_sonu") ?? o.Skaler(
                @"SELECT MIN(t) FROM (
                    SELECT MIN(acilis) AS t FROM adisyon
                    UNION ALL SELECT MIN(tarih) FROM gider
                    UNION ALL SELECT MIN(tarih) FROM cari_hareket
                    UNION ALL SELECT MIN(tarih) FROM odeme
                  ) WHERE t IS NOT NULL");
            var g = new GunSonu { AcilisNakit = acilisNakit, Bitis = _s.Saat() };
            g.Baslangic = son == null ? g.Bitis.Date
                : DateTime.ParseExact(son.ToString(), Oturum.TarihBicimi, System.Globalization.CultureInfo.InvariantCulture);
            var p = new { bas = g.Baslangic, bit = g.Bitis };
            Func<OdemeTuru, decimal> odeme = t => o.ParaOku(
                "SELECT COALESCE(SUM(tutar), 0) FROM odeme WHERE tur = @t AND tarih >= @bas AND tarih < @bit", new { t, p.bas, p.bit });
            g.Nakit = odeme(OdemeTuru.Nakit);
            g.Kart = odeme(OdemeTuru.Kart);
            g.YemekKarti = odeme(OdemeTuru.YemekKarti);
            g.Veresiye = odeme(OdemeTuru.Veresiye);
            g.TahsilatNakit = o.ParaOku("SELECT COALESCE(-SUM(tutar), 0) FROM cari_hareket WHERE odeme_turu = 1 AND tarih >= @bas AND tarih < @bit", p);
            g.GiderNakit = o.ParaOku("SELECT COALESCE(SUM(tutar), 0) FROM gider WHERE odeme_turu = 1 AND tarih >= @bas AND tarih < @bit", p);
            return g;
        }

        public GunSonu GunSonuAl(decimal acilisNakit, decimal sayilanNakit)
        {
            _s.Iste(Izin.GunSonuAl);
            if (acilisNakit < 0 || sayilanNakit < 0) throw new IsKuraliHatasi("Eksi tutar girilemez.");
            return _s.Vt.Islem(o =>
            {
                if (o.Sayi("SELECT COUNT(*) FROM adisyon WHERE durum = 1") > 0)
                    throw new IsKuraliHatasi("Açık adisyon varken gün sonu alınamaz.");
                var g = Hesapla(o, acilisNakit);
                g.SayilanNakit = sayilanNakit;
                g.PersonelAd = _s.Aktif.Ad;
                g.Id = o.Ekle(@"INSERT INTO gun_sonu (baslangic, bitis, acilis_nakit, nakit, kart, yemek_karti, veresiye,
                                  tahsilat_nakit, gider_nakit, sayilan_nakit, personel_id)
                                VALUES (@Baslangic, @Bitis, @acilis, @nakit, @kart, @yemek, @veresiye, @tahsilat, @gider, @sayilan, @kisi)",
                    new { g.Baslangic, g.Bitis, acilis = Oturum.Kurus(g.AcilisNakit), nakit = Oturum.Kurus(g.Nakit), kart = Oturum.Kurus(g.Kart),
                          yemek = Oturum.Kurus(g.YemekKarti), veresiye = Oturum.Kurus(g.Veresiye), tahsilat = Oturum.Kurus(g.TahsilatNakit),
                          gider = Oturum.Kurus(g.GiderNakit), sayilan = Oturum.Kurus(g.SayilanNakit), kisi = _s.Aktif.Id });
                _s.Logla(o, "Gün sonu", $"Fark {g.Fark:N2} TL");
                return g;
            });
        }
    }
}
