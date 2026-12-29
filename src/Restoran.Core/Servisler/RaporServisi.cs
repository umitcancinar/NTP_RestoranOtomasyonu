using System;
using System.Collections.Generic;
using Restoran.Core.Modeller;

namespace Restoran.Core.Servisler
{
    /// <summary>Bütün raporlar kapanmış adisyonlar üzerinden, [bas, bit) aralığında çalışır.</summary>
    public class RaporServisi
    {
        private readonly Sistem _s;
        internal RaporServisi(Sistem s) { _s = s; }

        private const string Aralik = "a.durum = 2 AND a.kapanis >= @bas AND a.kapanis < @bit";

        private List<RaporSatiri> Rapor(string sql, DateTime bas, DateTime bit)
        {
            _s.Iste(Izin.RaporGor);
            return _s.Vt.Oku(o => o.Sorgu<RaporSatiri>(sql, new { bas, bit }));
        }

        public GunlukOzet Ozet(DateTime bas, DateTime bit)
        {
            _s.Iste(Izin.RaporGor);
            return _s.Vt.Oku(o => o.Tek<GunlukOzet>(
                @"SELECT COALESCE(SUM(a.toplam), 0) AS ciro, COUNT(*) AS adisyon_sayisi, COALESCE(SUM(a.indirim), 0) AS indirim,
                    (SELECT COALESCE(SUM(CAST(ROUND(k.adet * k.birim_fiyat) AS INTEGER)), 0) FROM adisyon_kalem k JOIN adisyon a ON a.id = k.adisyon_id
                       WHERE k.ikram = 1 AND k.durum <> 9 AND " + Aralik + @") AS ikram,
                    (SELECT COALESCE(SUM(tutar), 0) FROM gider WHERE tarih >= @bas AND tarih < @bit) AS gider,
                    (SELECT COALESCE(-SUM(h.miktar * h.birim_maliyet), 0) FROM stok_hareket h
                       WHERE h.tur IN (2, 3, 5) AND h.tarih >= @bas AND h.tarih < @bit) AS malzeme_maliyeti
                  FROM v_adisyon a WHERE " + Aralik, new { bas, bit }));
        }

        public List<RaporSatiri> GunlukCiro(DateTime bas, DateTime bit) => Rapor(
            "SELECT substr(a.kapanis, 1, 10) AS ad, COUNT(*) AS adet, SUM(a.toplam) AS tutar FROM v_adisyon a WHERE " + Aralik + " GROUP BY 1 ORDER BY 1", bas, bit);

        public List<RaporSatiri> SaatlikYogunluk(DateTime bas, DateTime bit) => Rapor(
            "SELECT substr(a.acilis, 12, 2) || ':00' AS ad, COUNT(*) AS adet, SUM(a.toplam) AS tutar FROM v_adisyon a WHERE " + Aralik + " GROUP BY 1 ORDER BY 1", bas, bit);

        /// <summary>Ürün satışları, adisyon indirimi düşülmeden önceki satır tutarlarıdır.</summary>
        public List<RaporSatiri> UrunSatis(DateTime bas, DateTime bit) => Rapor(
            @"SELECT k.urun_ad AS ad, SUM(k.adet) AS adet, SUM(k.tutar) AS tutar FROM v_kalem k JOIN adisyon a ON a.id = k.adisyon_id
              WHERE k.durum <> 9 AND " + Aralik + " GROUP BY k.urun_id, k.urun_ad ORDER BY 3 DESC", bas, bit);

        public List<RaporSatiri> KategoriSatis(DateTime bas, DateTime bit) => Rapor(
            @"SELECT c.ad AS ad, SUM(k.adet) AS adet, SUM(k.tutar) AS tutar FROM v_kalem k JOIN adisyon a ON a.id = k.adisyon_id
              JOIN urun u ON u.id = k.urun_id JOIN kategori c ON c.id = u.kategori_id
              WHERE k.durum <> 9 AND " + Aralik + " GROUP BY c.id ORDER BY 3 DESC", bas, bit);

        public List<RaporSatiri> OdemeDagilimi(DateTime bas, DateTime bit) => Rapor(
            @"SELECT CASE tur WHEN 1 THEN 'Nakit' WHEN 2 THEN 'Kart' WHEN 3 THEN 'Yemek kartı' ELSE 'Veresiye' END AS ad,
                COUNT(*) AS adet, SUM(tutar) AS tutar FROM odeme WHERE tarih >= @bas AND tarih < @bit GROUP BY tur ORDER BY tur", bas, bit);

        public List<RaporSatiri> PersonelSatis(DateTime bas, DateTime bit) => Rapor(
            "SELECT a.personel_ad AS ad, COUNT(*) AS adet, SUM(a.toplam) AS tutar FROM v_adisyon a WHERE " + Aralik + " GROUP BY a.personel_id ORDER BY 3 DESC", bas, bit);

        public List<LogKaydi> Loglar(DateTime bas, DateTime bit)
        {
            _s.Iste(Izin.RaporGor);
            return _s.Vt.Oku(o => o.Sorgu<LogKaydi>(
                @"SELECT l.*, p.ad AS personel_ad FROM islem_log l LEFT JOIN personel p ON p.id = l.personel_id
                  WHERE l.tarih >= @bas AND l.tarih < @bit ORDER BY l.id DESC", new { bas, bit }));
        }
    }
}
