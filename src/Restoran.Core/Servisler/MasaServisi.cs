using System;
using System.Collections.Generic;
using Restoran.Core.Modeller;

namespace Restoran.Core.Servisler
{
    public class MasaServisi
    {
        private readonly Sistem _s;
        internal MasaServisi(Sistem s) { _s = s; }

        public List<Salon> Salonlar() => _s.Vt.Oku(o => o.Sorgu<Salon>("SELECT * FROM salon ORDER BY sira, id"));

        public List<Masa> Listele() => _s.Vt.Oku(o => o.Sorgu<Masa>(
            @"SELECT m.*, s.ad AS salon_ad FROM masa m JOIN salon s ON s.id = m.salon_id
              WHERE m.aktif = 1 ORDER BY s.sira, s.id, m.id"));

        /// <summary>Masa planı: her masanın o anki hali tek sorguda.</summary>
        public List<MasaDurumu> Durumlar()
        {
            var simdi = _s.Saat();
            return _s.Vt.Oku(o => o.Sorgu<MasaDurumu>(
                @"SELECT m.id, m.ad, m.kapasite, m.salon_id, s.ad AS salon_ad,
                    a.id AS adisyon_id, a.acilis, a.personel_ad, a.toplam, a.odenen,
                    (SELECT COUNT(*) FROM adisyon_kalem k WHERE k.adisyon_id = a.id AND k.durum = 3) AS hazir_sayisi,
                    (SELECT MIN(r.tarih) FROM rezervasyon r WHERE r.masa_id = m.id AND r.durum = 1
                       AND r.tarih BETWEEN @bas AND @bit) AS rezervasyon
                  FROM masa m JOIN salon s ON s.id = m.salon_id
                  LEFT JOIN v_adisyon a ON a.masa_id = m.id AND a.durum = 1
                  WHERE m.aktif = 1 ORDER BY s.sira, s.id, m.id",
                new { bas = simdi.AddMinutes(-30), bit = simdi.AddHours(3) }));
        }

        public void SalonKaydet(Salon x)
        {
            _s.Iste(Izin.AyarYonet);
            x.Ad = Sistem.Zorunlu(x.Ad, "Salon adı");
            _s.Vt.Islem(o =>
            {
                if (o.Sayi("SELECT COUNT(*) FROM salon WHERE ad = @Ad AND id <> @Id", new { x.Ad, x.Id }) > 0)
                    throw new IsKuraliHatasi("Bu adda bir salon zaten var.");
                if (x.Id == 0) x.Id = o.Ekle("INSERT INTO salon (ad, sira) VALUES (@Ad, @Sira)", new { x.Ad, x.Sira });
                else o.Calistir("UPDATE salon SET ad = @Ad, sira = @Sira WHERE id = @Id", new { x.Ad, x.Sira, x.Id });
            });
        }

        public void Kaydet(Masa m)
        {
            _s.Iste(Izin.AyarYonet);
            m.Ad = Sistem.Zorunlu(m.Ad, "Masa adı");
            if (m.SalonId == 0) throw new IsKuraliHatasi("Salon seçin.");
            _s.Vt.Islem(o =>
            {
                if (m.Id == 0)
                    m.Id = o.Ekle("INSERT INTO masa (salon_id, ad, kapasite) VALUES (@SalonId, @Ad, @Kapasite)", new { m.SalonId, m.Ad, m.Kapasite });
                else
                    o.Calistir("UPDATE masa SET salon_id = @SalonId, ad = @Ad, kapasite = @Kapasite WHERE id = @Id", new { m.SalonId, m.Ad, m.Kapasite, m.Id });
            });
        }

        /// <summary>Masa silinmez, pasife alınır; eski adisyonlar masasını kaybetmesin.</summary>
        public void Sil(int id)
        {
            _s.Iste(Izin.AyarYonet);
            _s.Vt.Islem(o =>
            {
                if (o.Sayi("SELECT COUNT(*) FROM adisyon WHERE masa_id = @id AND durum = 1", new { id }) > 0)
                    throw new IsKuraliHatasi("Masada açık adisyon var.");
                o.Calistir("UPDATE masa SET aktif = 0 WHERE id = @id", new { id });
            });
        }

        // ---- Rezervasyon ----

        public List<Rezervasyon> Rezervasyonlar(DateTime bas, DateTime bit) => _s.Vt.Oku(o => o.Sorgu<Rezervasyon>(
            @"SELECT r.*, m.ad AS masa_ad FROM rezervasyon r JOIN masa m ON m.id = r.masa_id
              WHERE r.tarih >= @bas AND r.tarih < @bit ORDER BY r.tarih", new { bas, bit }));

        public void RezervasyonKaydet(Rezervasyon r)
        {
            _s.Iste(Izin.SiparisAl);
            r.MusteriAd = Sistem.Zorunlu(r.MusteriAd, "Müşteri adı");
            if (r.MasaId == 0) throw new IsKuraliHatasi("Masa seçin.");
            if (r.Kisi < 1) throw new IsKuraliHatasi("Kişi sayısı en az 1 olmalı.");
            _s.Vt.Islem(o =>
            {
                if (o.Sayi("SELECT COUNT(*) FROM masa WHERE id = @MasaId AND aktif = 1", new { r.MasaId }) == 0)
                    throw new IsKuraliHatasi("Seçilen masa bulunamadı veya pasif.");
                var cakisan = r.Durum == RezervasyonDurum.Bekliyor ? o.Sayi(
                    @"SELECT COUNT(*) FROM rezervasyon WHERE masa_id = @MasaId AND durum = 1 AND id <> @Id
                      AND tarih > @bas AND tarih < @bit",
                    new { r.MasaId, r.Id, bas = r.Tarih.AddHours(-2), bit = r.Tarih.AddHours(2) }) : 0;
                if (cakisan > 0) throw new IsKuraliHatasi("Bu masada 2 saat içinde başka bir rezervasyon var.");
                var p = new { r.MusteriAd, r.Telefon, r.MasaId, r.Tarih, r.Kisi, r.Notu, r.Durum, r.Id };
                if (r.Id == 0)
                    r.Id = o.Ekle(@"INSERT INTO rezervasyon (musteri_ad, telefon, masa_id, tarih, kisi, notu, durum)
                                    VALUES (@MusteriAd, @Telefon, @MasaId, @Tarih, @Kisi, @Notu, @Durum)", p);
                else
                    o.Calistir(@"UPDATE rezervasyon SET musteri_ad = @MusteriAd, telefon = @Telefon, masa_id = @MasaId,
                                 tarih = @Tarih, kisi = @Kisi, notu = @Notu, durum = @Durum WHERE id = @Id", p);
            });
        }
    }
}
