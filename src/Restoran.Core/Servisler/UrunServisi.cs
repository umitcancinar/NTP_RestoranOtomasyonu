using System.Collections.Generic;
using System.Linq;
using Restoran.Core.Modeller;
using Restoran.Core.Veri;

namespace Restoran.Core.Servisler
{
    public class UrunServisi
    {
        private readonly Sistem _s;
        internal UrunServisi(Sistem s) { _s = s; }

        public List<Kategori> Kategoriler() => _s.Vt.Oku(o =>
            o.Sorgu<Kategori>("SELECT * FROM kategori WHERE aktif = 1 ORDER BY sira, id"));

        public List<Urun> Listele(bool pasifler = false) => _s.Vt.Oku(o => o.Sorgu<Urun>(
            @"SELECT u.*, k.ad AS kategori_ad,
                COALESCE((SELECT SUM(r.miktar * m.birim_maliyet) FROM recete r JOIN malzeme m ON m.id = r.malzeme_id
                          WHERE r.urun_id = u.id), 0) AS maliyet
              FROM urun u JOIN kategori k ON k.id = u.kategori_id
              WHERE (u.aktif = 1 AND k.aktif = 1) OR @pasifler = 1 ORDER BY k.sira, k.id, u.ad", new { pasifler }));

        public List<ReceteSatiri> Recete(int urunId) => _s.Vt.Oku(o => o.Sorgu<ReceteSatiri>(
            @"SELECT r.malzeme_id, r.miktar, m.ad AS malzeme_ad, m.birim FROM recete r
              JOIN malzeme m ON m.id = r.malzeme_id WHERE r.urun_id = @urunId ORDER BY m.ad", new { urunId }));

        public void KategoriKaydet(Kategori k)
        {
            _s.Iste(Izin.UrunYonet);
            k.Ad = Sistem.Zorunlu(k.Ad, "Kategori adı");
            _s.Vt.Islem(o =>
            {
                if (k.Id == 0) k.Id = o.Ekle("INSERT INTO kategori (ad, renk, sira) VALUES (@Ad, @Renk, @Sira)", new { k.Ad, k.Renk, k.Sira });
                else o.Calistir("UPDATE kategori SET ad = @Ad, renk = @Renk, sira = @Sira WHERE id = @Id", new { k.Ad, k.Renk, k.Sira, k.Id });
            });
        }

        public void KategoriSil(int id)
        {
            _s.Iste(Izin.UrunYonet);
            _s.Vt.Islem(o =>
            {
                if (o.Sayi("SELECT COUNT(*) FROM urun WHERE kategori_id = @id AND aktif = 1", new { id }) > 0)
                    throw new IsKuraliHatasi("Kategoride ürün var. Önce ürünleri taşıyın veya pasife alın.");
                o.Calistir("UPDATE kategori SET aktif = 0 WHERE id = @id", new { id });
            });
        }

        /// <summary>Ürünü reçetesiyle birlikte kaydeder. recete null ise reçeteye dokunulmaz.</summary>
        public void Kaydet(Urun u, IEnumerable<ReceteSatiri> recete = null)
        {
            _s.Iste(Izin.UrunYonet);
            u.Ad = Sistem.Zorunlu(u.Ad, "Ürün adı");
            if (u.KategoriId == 0) throw new IsKuraliHatasi("Kategori seçin.");
            if (u.Fiyat < 0) throw new IsKuraliHatasi("Fiyat eksi olamaz.");
            u.Barkod = string.IsNullOrWhiteSpace(u.Barkod) ? null : u.Barkod.Trim();
            _s.Vt.Islem(o =>
            {
                if (u.Barkod != null && o.Sayi("SELECT COUNT(*) FROM urun WHERE barkod = @Barkod AND aktif = 1 AND id <> @Id", new { u.Barkod, u.Id }) > 0)
                    throw new IsKuraliHatasi("Bu barkod başka bir üründe kayıtlı.");
                var p = new { u.KategoriId, u.Ad, u.Barkod, fiyat = Oturum.Kurus(u.Fiyat), u.Kdv, u.MutfagaGider, u.Aktif, u.Id };
                if (u.Id == 0)
                    u.Id = o.Ekle(@"INSERT INTO urun (kategori_id, ad, barkod, fiyat, kdv, mutfaga_gider, aktif)
                                    VALUES (@KategoriId, @Ad, @Barkod, @fiyat, @Kdv, @MutfagaGider, @Aktif)", p);
                else
                {
                    var eski = o.ParaOku("SELECT fiyat FROM urun WHERE id = @Id", new { u.Id });
                    o.Calistir(@"UPDATE urun SET kategori_id = @KategoriId, ad = @Ad, barkod = @Barkod, fiyat = @fiyat,
                                 kdv = @Kdv, mutfaga_gider = @MutfagaGider, aktif = @Aktif WHERE id = @Id", p);
                    if (eski != u.Fiyat) _s.Logla(o, "Fiyat değişti", $"{u.Ad}: {eski:N2} -> {u.Fiyat:N2}");
                }
                if (recete == null) return;
                o.Calistir("DELETE FROM recete WHERE urun_id = @Id", new { u.Id });
                foreach (var g in recete.Where(x => x.MalzemeId > 0).GroupBy(x => x.MalzemeId))
                {
                    var miktar = g.Sum(x => x.Miktar);
                    if (miktar <= 0) throw new IsKuraliHatasi("Reçete miktarı sıfırdan büyük olmalı.");
                    o.Calistir("INSERT INTO recete (urun_id, malzeme_id, miktar) VALUES (@Id, @malzeme, @miktar)", new { u.Id, malzeme = g.Key, miktar });
                }
            });
        }

        /// <summary>Satılmış ürün silinirse geçmiş bozulur; bu yüzden pasife alınır.</summary>
        public void Sil(int id)
        {
            _s.Iste(Izin.UrunYonet);
            _s.Vt.Islem(o => { o.Calistir("UPDATE urun SET aktif = 0 WHERE id = @id", new { id }); });
        }
    }
}
