using System.Collections.Generic;
using Restoran.Core.Modeller;
using Restoran.Core.Veri;

namespace Restoran.Core.Servisler
{
    public class MusteriServisi
    {
        private readonly Sistem _s;
        internal MusteriServisi(Sistem s) { _s = s; }

        public List<Musteri> Listele() => _s.Vt.Oku(o => o.Sorgu<Musteri>(
            @"SELECT m.*, COALESCE((SELECT SUM(tutar) FROM cari_hareket c WHERE c.musteri_id = m.id), 0) AS bakiye,
                COALESCE(s.sayi, 0) AS siparis_sayisi, COALESCE(s.toplam, 0) AS toplam_harcama, s.son AS son_siparis
              FROM musteri m
              LEFT JOIN (SELECT musteri_id, COUNT(*) AS sayi, SUM(toplam) AS toplam, MAX(acilis) AS son
                         FROM v_adisyon WHERE durum = 2 AND musteri_id IS NOT NULL GROUP BY musteri_id) s ON s.musteri_id = m.id
              WHERE m.aktif = 1 ORDER BY m.ad"));

        public List<CariHareket> Hareketler(int musteriId) => _s.Vt.Oku(o => o.Sorgu<CariHareket>(
            @"SELECT c.*, p.ad AS personel_ad FROM cari_hareket c JOIN personel p ON p.id = c.personel_id
              WHERE musteri_id = @musteriId ORDER BY c.id DESC", new { musteriId }));

        public void Kaydet(Musteri m)
        {
            _s.Iste(Izin.MusteriYonet);
            m.Ad = Sistem.Zorunlu(m.Ad, "Müşteri adı");
            _s.Vt.Islem(o =>
            {
                var p = new { m.Ad, m.Telefon, m.Adres, m.Notu, m.Id };
                if (m.Id == 0) m.Id = o.Ekle("INSERT INTO musteri (ad, telefon, adres, notu) VALUES (@Ad, @Telefon, @Adres, @Notu)", p);
                else o.Calistir("UPDATE musteri SET ad = @Ad, telefon = @Telefon, adres = @Adres, notu = @Notu WHERE id = @Id", p);
            });
        }

        public void Sil(int id)
        {
            _s.Iste(Izin.MusteriYonet);
            _s.Vt.Islem(o =>
            {
                if (Bakiye(o, id) != 0) throw new IsKuraliHatasi("Bakiyesi olan müşteri silinemez.");
                o.Calistir("UPDATE musteri SET aktif = 0 WHERE id = @id", new { id });
            });
        }

        /// <summary>Müşterinin veresiye borcundan tahsilat alır.</summary>
        public void Tahsilat(int musteriId, decimal tutar, OdemeTuru tur)
        {
            _s.Iste(Izin.TahsilatAl);
            if (tutar <= 0) throw new IsKuraliHatasi("Tutar sıfırdan büyük olmalı.");
            if (tur == OdemeTuru.Veresiye) throw new IsKuraliHatasi("Tahsilat veresiye olamaz.");
            _s.Vt.Islem(o =>
            {
                var borc = Bakiye(o, musteriId);
                if (tutar > borc) throw new IsKuraliHatasi($"Müşterinin borcu {borc:N2} TL.");
                HareketYaz(o, musteriId, -tutar, tur, null, "Tahsilat");
            });
        }

        private static decimal Bakiye(Oturum o, int musteriId) =>
            o.ParaOku("SELECT COALESCE(SUM(tutar), 0) FROM cari_hareket WHERE musteri_id = @musteriId", new { musteriId });

        internal void HareketYaz(Oturum o, int musteriId, decimal tutar, OdemeTuru? tur, int? adisyonId, string aciklama) =>
            o.Calistir(@"INSERT INTO cari_hareket (musteri_id, tutar, odeme_turu, adisyon_id, aciklama, tarih, personel_id)
                         VALUES (@musteriId, @kurus, @tur, @adisyonId, @aciklama, @tarih, @kisi)",
                new { musteriId, kurus = Oturum.Kurus(tutar), tur, adisyonId, aciklama, tarih = _s.Saat(), kisi = _s.Aktif.Id });
    }
}
