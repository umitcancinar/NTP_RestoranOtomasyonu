using System.Collections.Generic;
using System.Linq;
using Restoran.Core.Modeller;

namespace Restoran.Core.Servisler
{
    public class MutfakServisi
    {
        private readonly Sistem _s;
        internal MutfakServisi(Sistem s) { _s = s; }

        /// <summary>
        /// Mutfaktaki işler, en eski önce. Adisyonun açık olması şart değil:
        /// gel-al müşterisi önden ödese de yemeği pişmeye devam eder.
        /// </summary>
        public List<MutfakKalemi> Bekleyenler() => _s.Vt.Oku(o => o.Sorgu<MutfakKalemi>(
            @"SELECT k.id, k.adisyon_id, k.urun_ad, k.adet, k.notu, k.durum, k.gonderme, p.ad AS personel_ad,
                CASE a.tur WHEN 1 THEN m.ad WHEN 2 THEN 'Gel-al' ELSE 'Paket' END AS yer
              FROM adisyon_kalem k JOIN adisyon a ON a.id = k.adisyon_id
              JOIN personel p ON p.id = k.personel_id LEFT JOIN masa m ON m.id = a.masa_id
              WHERE k.durum IN (1, 2, 3) ORDER BY k.gonderme, k.id"));

        /// <summary>Bekliyor → Hazırlanıyor → Hazır → Servis edildi.</summary>
        public void Ilerlet(int kalemId) => Ilerlet(new[] { kalemId });

        public void Ilerlet(IEnumerable<int> kalemIdler)
        {
            _s.Vt.Islem(o =>
            {
                foreach (var id in kalemIdler.ToList())
                {
                    var durum = (KalemDurum)o.Sayi("SELECT durum FROM adisyon_kalem WHERE id = @id", new { id });
                    if (durum == KalemDurum.Yeni || durum >= KalemDurum.ServisEdildi)
                        throw new IsKuraliHatasi("Satırın durumu değişmiş, ekranı yenileyin.");
                    // Hazır yemeği garson servis eder, öncesini mutfak yürütür.
                    if (durum == KalemDurum.Hazir && _s.Yetkili(Izin.SiparisAl)) { }
                    else _s.Iste(Izin.Mutfak);
                    var yeni = durum + 1;
                    o.Calistir("UPDATE adisyon_kalem SET durum = @yeni, hazir = CASE WHEN @yeni = 3 THEN @tarih ELSE hazir END WHERE id = @id",
                        new { yeni, tarih = _s.Saat(), id });
                }
            });
        }
    }
}
