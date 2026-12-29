using System;
using System.Collections.Generic;
using Restoran.Core.Modeller;
using Restoran.Core.Veri;

namespace Restoran.Core.Servisler
{
    public class StokServisi
    {
        private readonly Sistem _s;
        internal StokServisi(Sistem s) { _s = s; }

        public List<Malzeme> Listele() => _s.Vt.Oku(o =>
            o.Sorgu<Malzeme>("SELECT * FROM malzeme WHERE aktif = 1 ORDER BY ad"));

        public List<Malzeme> Kritikler() => _s.Vt.Oku(o =>
            o.Sorgu<Malzeme>("SELECT * FROM malzeme WHERE aktif = 1 AND miktar <= kritik_miktar ORDER BY ad"));

        public List<StokHareketi> Hareketler(DateTime bas, DateTime bit) => _s.Vt.Oku(o => o.Sorgu<StokHareketi>(
            @"SELECT h.*, m.ad AS malzeme_ad, m.birim, p.ad AS personel_ad FROM stok_hareket h
              JOIN malzeme m ON m.id = h.malzeme_id JOIN personel p ON p.id = h.personel_id
              WHERE h.tarih >= @bas AND h.tarih < @bit ORDER BY h.id DESC", new { bas, bit }));

        /// <summary>Kart bilgisini kaydeder. Miktar buradan değişmez, yalnızca stok hareketiyle değişir.</summary>
        public void Kaydet(Malzeme m)
        {
            _s.Iste(Izin.StokYonet);
            m.Ad = Sistem.Zorunlu(m.Ad, "Malzeme adı");
            m.Birim = Sistem.Zorunlu(m.Birim, "Birim");
            if (m.BirimMaliyet < 0 || m.KritikMiktar < 0) throw new IsKuraliHatasi("Eksi değer girilemez.");
            _s.Vt.Islem(o =>
            {
                var p = new { m.Ad, m.Birim, m.KritikMiktar, maliyet = Oturum.Kurus(m.BirimMaliyet), m.Id };
                if (m.Id == 0)
                    m.Id = o.Ekle("INSERT INTO malzeme (ad, birim, kritik_miktar, birim_maliyet) VALUES (@Ad, @Birim, @KritikMiktar, @maliyet)", p);
                else
                    o.Calistir("UPDATE malzeme SET ad = @Ad, birim = @Birim, kritik_miktar = @KritikMiktar, birim_maliyet = @maliyet WHERE id = @Id", p);
            });
        }

        /// <summary>Mal girişi. Birim maliyet, eldeki stokla ağırlıklı ortalama alınarak güncellenir.</summary>
        public void Giris(int malzemeId, decimal miktar, decimal birimMaliyet, string aciklama)
        {
            _s.Iste(Izin.StokYonet);
            if (miktar <= 0) throw new IsKuraliHatasi("Miktar sıfırdan büyük olmalı.");
            if (birimMaliyet < 0) throw new IsKuraliHatasi("Maliyet eksi olamaz.");
            _s.Vt.Islem(o =>
            {
                var m = Getir(o, malzemeId);
                var eldeki = Math.Max(0, m.Miktar);
                var yeni = (eldeki * m.BirimMaliyet + miktar * birimMaliyet) / (eldeki + miktar);
                o.Calistir("UPDATE malzeme SET birim_maliyet = @maliyet WHERE id = @malzemeId", new { maliyet = Oturum.Kurus(yeni), malzemeId });
                Hareket(o, malzemeId, StokHareketTuru.Giris, miktar, birimMaliyet, aciklama, null);
            });
        }

        public void Fire(int malzemeId, decimal miktar, string aciklama)
        {
            _s.Iste(Izin.StokYonet);
            if (miktar <= 0) throw new IsKuraliHatasi("Miktar sıfırdan büyük olmalı.");
            _s.Vt.Islem(o =>
            {
                var m = Getir(o, malzemeId);
                if (miktar > m.Miktar) throw new IsKuraliHatasi($"Stokta {m.Miktar:0.###} {m.Birim} var.");
                Hareket(o, malzemeId, StokHareketTuru.Fire, -miktar, m.BirimMaliyet, Sistem.Zorunlu(aciklama, "Fire nedeni"), null);
            });
        }

        /// <summary>Sayımda bulunan gerçek miktarı girer, farkı hareket olarak yazar.</summary>
        public void Sayim(int malzemeId, decimal sayilan)
        {
            _s.Iste(Izin.StokYonet);
            if (sayilan < 0) throw new IsKuraliHatasi("Miktar eksi olamaz.");
            _s.Vt.Islem(o =>
            {
                var m = Getir(o, malzemeId);
                if (sayilan != m.Miktar)
                    Hareket(o, malzemeId, StokHareketTuru.Sayim, sayilan - m.Miktar, m.BirimMaliyet, "Sayım", null);
            });
        }

        public void Sil(int id)
        {
            _s.Iste(Izin.StokYonet);
            _s.Vt.Islem(o =>
            {
                if (o.Sayi("SELECT COUNT(*) FROM recete r JOIN urun u ON u.id = r.urun_id WHERE r.malzeme_id = @id AND u.aktif = 1", new { id }) > 0)
                    throw new IsKuraliHatasi("Malzeme bir reçetede kullanılıyor.");
                o.Calistir("UPDATE malzeme SET aktif = 0 WHERE id = @id", new { id });
            });
        }

        private static Malzeme Getir(Oturum o, int id)
        {
            var m = o.Tek<Malzeme>("SELECT * FROM malzeme WHERE id = @id", new { id });
            if (m == null) throw new IsKuraliHatasi("Malzeme seçin.");
            return m;
        }

        /// <summary>Stok miktarını değiştiren tek yer. Hareket kaydı olmadan stok değişemez.</summary>
        private void Hareket(Oturum o, int malzemeId, StokHareketTuru tur, decimal miktar, decimal maliyet, string aciklama, int? kalemId)
        {
            o.Calistir(@"INSERT INTO stok_hareket (malzeme_id, tur, miktar, birim_maliyet, aciklama, kalem_id, tarih, personel_id)
                         VALUES (@malzemeId, @tur, @miktar, @maliyet, @aciklama, @kalemId, @tarih, @kisi)",
                new { malzemeId, tur, miktar, maliyet = Oturum.Kurus(maliyet), aciklama, kalemId, tarih = _s.Saat(), kisi = _s.Aktif.Id });
            o.Calistir("UPDATE malzeme SET miktar = ROUND(miktar + @miktar, 4) WHERE id = @malzemeId", new { miktar, malzemeId });
        }

        /// <summary>Satılan ürünün reçetesini stoktan düşer.</summary>
        internal void ReceteDus(Oturum o, AdisyonKalem k)
        {
            var satirlar = o.Sorgu<ReceteSatiri>("SELECT malzeme_id, miktar FROM recete WHERE urun_id = @UrunId", new { k.UrunId });
            foreach (var r in satirlar)
                Hareket(o, r.MalzemeId, StokHareketTuru.Satis, -r.Miktar * k.Adet, Getir(o, r.MalzemeId).BirimMaliyet, k.UrunAd, k.Id);
        }

        /// <summary>İptalde, o satır için gerçekte düşülmüş miktarı geri koyar (reçete sonradan değişmiş olabilir).</summary>
        internal void ReceteIade(Oturum o, AdisyonKalem k)
        {
            var satirlar = o.Sorgu<IadeSatiri>(
                "SELECT malzeme_id, -SUM(miktar) AS miktar, MAX(birim_maliyet) AS birim_maliyet FROM stok_hareket WHERE kalem_id = @Id GROUP BY malzeme_id", new { k.Id });
            foreach (var r in satirlar)
                if (r.Miktar > 0)
                    Hareket(o, r.MalzemeId, StokHareketTuru.Iade, r.Miktar, r.BirimMaliyet, k.UrunAd + " iptal", k.Id);
        }

        private class IadeSatiri
        {
            public int MalzemeId { get; set; }
            public decimal Miktar { get; set; }
            [Para] public decimal BirimMaliyet { get; set; }
        }
    }
}
