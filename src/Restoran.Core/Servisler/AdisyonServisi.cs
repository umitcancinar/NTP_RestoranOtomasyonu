using System;
using System.Collections.Generic;
using System.Linq;
using Restoran.Core.Modeller;
using Restoran.Core.Veri;

namespace Restoran.Core.Servisler
{
    /// <summary>Siparişin açılmasından hesabın kapanmasına kadar bütün kurallar.</summary>
    public class AdisyonServisi
    {
        private readonly Sistem _s;
        internal AdisyonServisi(Sistem s) { _s = s; }

        // ---- Okuma ----

        public Adisyon Getir(int id) => _s.Vt.Oku(o => Getir(o, id));

        public List<AdisyonKalem> Kalemler(int adisyonId) => _s.Vt.Oku(o => Kalemler(o, adisyonId));

        public List<Odeme> Odemeler(int adisyonId) => _s.Vt.Oku(o => o.Sorgu<Odeme>(
            "SELECT o.*, p.ad AS personel_ad FROM odeme o JOIN personel p ON p.id = o.personel_id WHERE adisyon_id = @adisyonId ORDER BY o.id", new { adisyonId }));

        /// <summary>Kapanmış ve iptal edilmiş eski adisyonlar.</summary>
        public List<Adisyon> Gecmis(DateTime bas, DateTime bit) => _s.Vt.Oku(o => o.Sorgu<Adisyon>(
            "SELECT * FROM v_adisyon WHERE durum <> 1 AND kapanis >= @bas AND kapanis < @bit ORDER BY id DESC", new { bas, bit }));

        public List<Adisyon> MusteriAdisyonlari(int musteriId) => _s.Vt.Oku(o => o.Sorgu<Adisyon>(
            "SELECT * FROM v_adisyon WHERE musteri_id = @musteriId AND durum <> 3 ORDER BY id DESC", new { musteriId }));

        /// <summary>Teslim edilmemiş paket ve gel-al siparişleri (ödemesi önden alınmış olabilir).</summary>
        public List<Adisyon> AktifPaketler() => _s.Vt.Oku(o => o.Sorgu<Adisyon>(
            "SELECT * FROM v_adisyon WHERE tur IN (2, 3) AND durum <> 3 AND paket_durum <> 3 ORDER BY id"));

        private static Adisyon Getir(Oturum o, int id)
        {
            var a = o.Tek<Adisyon>("SELECT * FROM v_adisyon WHERE id = @id", new { id });
            if (a == null) throw new IsKuraliHatasi("Adisyon bulunamadı.");
            return a;
        }

        private static Adisyon AcikGetir(Oturum o, int id)
        {
            var a = Getir(o, id);
            if (a.Durum != AdisyonDurum.Acik) throw new IsKuraliHatasi("Bu adisyon kapanmış.");
            return a;
        }

        private static List<AdisyonKalem> Kalemler(Oturum o, int adisyonId) =>
            o.Sorgu<AdisyonKalem>("SELECT * FROM v_kalem WHERE adisyon_id = @adisyonId ORDER BY id", new { adisyonId });

        private static AdisyonKalem KalemGetir(Oturum o, int id)
        {
            var k = o.Tek<AdisyonKalem>("SELECT * FROM v_kalem WHERE id = @id", new { id });
            if (k == null) throw new IsKuraliHatasi("Sipariş satırı bulunamadı.");
            return k;
        }

        // ---- Açma ve satır işlemleri ----

        /// <summary>Masada açık adisyon varsa onu, yoksa yenisini verir.</summary>
        public int MasaAc(int masaId)
        {
            _s.Iste(Izin.SiparisAl);
            return _s.Vt.Islem(o =>
            {
                var var_ = o.Sayi("SELECT COALESCE(MAX(id), 0) FROM adisyon WHERE masa_id = @masaId AND durum = 1", new { masaId });
                return var_ > 0 ? var_ : Ac(o, AdisyonTuru.Masa, masaId, null, null);
            });
        }

        public int PaketAc(AdisyonTuru tur, int? musteriId, string notu = null)
        {
            _s.Iste(Izin.SiparisAl);
            if (tur == AdisyonTuru.Masa) throw new IsKuraliHatasi("Masa siparişi masadan açılır.");
            if (tur == AdisyonTuru.Paket && musteriId == null) throw new IsKuraliHatasi("Paket servis için müşteri seçin.");
            return _s.Vt.Islem(o =>
            {
                if (tur == AdisyonTuru.Paket && string.IsNullOrWhiteSpace(Convert.ToString(
                        o.Skaler("SELECT adres FROM musteri WHERE id = @musteriId", new { musteriId }))))
                    throw new IsKuraliHatasi("Müşterinin adresi kayıtlı değil.");
                return Ac(o, tur, null, musteriId, notu);
            });
        }

        private int Ac(Oturum o, AdisyonTuru tur, int? masaId, int? musteriId, string notu) =>
            o.Ekle(@"INSERT INTO adisyon (tur, masa_id, musteri_id, paket_durum, notu, acilis, personel_id)
                     VALUES (@tur, @masaId, @musteriId, @paket, @notu, @acilis, @kisi)",
                new { tur, masaId, musteriId, paket = tur == AdisyonTuru.Masa ? (PaketDurum?)null : PaketDurum.Hazirlaniyor,
                      notu, acilis = _s.Saat(), kisi = _s.Aktif.Id });

        /// <summary>Ürün ekler. Aynı ürün henüz gönderilmemiş ve notsuzsa adedi artar.</summary>
        public int KalemEkle(int adisyonId, int urunId, decimal adet = 1, string notu = null)
        {
            _s.Iste(Izin.SiparisAl);
            if (adet <= 0) throw new IsKuraliHatasi("Adet sıfırdan büyük olmalı.");
            notu = string.IsNullOrWhiteSpace(notu) ? null : notu.Trim();
            return _s.Vt.Islem(o =>
            {
                AcikGetir(o, adisyonId);
                var u = o.Tek<Urun>("SELECT * FROM urun WHERE id = @urunId AND aktif = 1", new { urunId });
                if (u == null) throw new IsKuraliHatasi("Ürün satışta değil.");
                var ayni = Kalemler(o, adisyonId).FirstOrDefault(k => k.UrunId == urunId && k.Durum == KalemDurum.Yeni
                    && !k.Ikram && k.Notu == notu && k.BirimFiyat == u.Fiyat);
                if (ayni != null)
                {
                    o.Calistir("UPDATE adisyon_kalem SET adet = adet + @adet WHERE id = @Id", new { adet, ayni.Id });
                    return ayni.Id;
                }
                // Ad ve fiyat kopyalanır: yarın zam gelse de bugünkü adisyon değişmez.
                return o.Ekle(@"INSERT INTO adisyon_kalem (adisyon_id, urun_id, urun_ad, birim_fiyat, kdv, adet, notu, eklenme, personel_id)
                                VALUES (@adisyonId, @urunId, @Ad, @fiyat, @Kdv, @adet, @notu, @tarih, @kisi)",
                    new { adisyonId, urunId, u.Ad, fiyat = Oturum.Kurus(u.Fiyat), u.Kdv, adet, notu, tarih = _s.Saat(), kisi = _s.Aktif.Id });
            });
        }

        public void AdetDegistir(int kalemId, decimal adet)
        {
            _s.Iste(Izin.SiparisAl);
            if (adet <= 0) throw new IsKuraliHatasi("Adet sıfırdan büyük olmalı.");
            YeniKalemde(kalemId, o => { o.Calistir("UPDATE adisyon_kalem SET adet = @adet WHERE id = @kalemId", new { adet, kalemId }); });
        }

        public void NotYaz(int kalemId, string notu)
        {
            _s.Iste(Izin.SiparisAl);
            YeniKalemde(kalemId, o => { o.Calistir("UPDATE adisyon_kalem SET notu = @notu WHERE id = @kalemId",
                new { notu = string.IsNullOrWhiteSpace(notu) ? null : notu.Trim(), kalemId }); });
        }

        private void YeniKalemde(int kalemId, Action<Oturum> is_) => _s.Vt.Islem(o =>
        {
            var k = KalemGetir(o, kalemId);
            AcikGetir(o, k.AdisyonId);
            if (k.Durum != KalemDurum.Yeni) throw new IsKuraliHatasi("Mutfağa gönderilmiş satır değiştirilemez. İptal edip yeniden ekleyin.");
            is_(o);
            FazlaOdemeKontrol(o, k.AdisyonId);
        });

        /// <summary>Yeni satırları mutfağa yollar ve reçeteye göre stoktan düşer. Gönderilen satırları döndürür.</summary>
        public List<AdisyonKalem> MutfagaGonder(int adisyonId)
        {
            _s.Iste(Izin.SiparisAl);
            return _s.Vt.Islem(o => { AcikGetir(o, adisyonId); return Gonder(o, adisyonId); });
        }

        private List<AdisyonKalem> Gonder(Oturum o, int adisyonId)
        {
            var yeniler = Kalemler(o, adisyonId).Where(k => k.Durum == KalemDurum.Yeni).ToList();
            foreach (var k in yeniler)
            {
                // Kola gibi mutfağa gitmeyen ürünler doğrudan servis edilmiş sayılır.
                k.Durum = MutfagaGider(o, k.UrunId) ? KalemDurum.Bekliyor : KalemDurum.ServisEdildi;
                o.Calistir("UPDATE adisyon_kalem SET durum = @Durum, gonderme = @tarih WHERE id = @Id", new { k.Durum, tarih = _s.Saat(), k.Id });
                _s.Stok.ReceteDus(o, k);
            }
            return yeniler;
        }

        private static bool MutfagaGider(Oturum o, int urunId) => o.Sayi("SELECT mutfaga_gider FROM urun WHERE id = @urunId", new { urunId }) == 1;

        /// <summary>
        /// Satır iptali. Gönderilmemişse iz bırakmadan silinir. Mutfak başlamadıysa malzeme stoğa döner;
        /// başladıysa malzeme harcanmıştır, geri dönmez.
        /// </summary>
        public void KalemIptal(int kalemId, string neden)
        {
            _s.Iste(Izin.SiparisAl);
            _s.Vt.Islem(o =>
            {
                var k = KalemGetir(o, kalemId);
                AcikGetir(o, k.AdisyonId);
                if (k.Durum == KalemDurum.Iptal) throw new IsKuraliHatasi("Satır zaten iptal edilmiş.");
                if (k.Durum == KalemDurum.Yeni) o.Calistir("DELETE FROM adisyon_kalem WHERE id = @kalemId", new { kalemId });
                else
                {
                    _s.Iste(Izin.SiparisIptal);
                    Iptal(o, k, Sistem.Zorunlu(neden, "İptal nedeni"));
                    _s.Logla(o, "Ürün iptali", $"#{k.AdisyonId} {k.Adet:0.##} x {k.UrunAd}: {neden}");
                }
                FazlaOdemeKontrol(o, k.AdisyonId);
            });
        }

        private void Iptal(Oturum o, AdisyonKalem k, string neden)
        {
            o.Calistir("UPDATE adisyon_kalem SET durum = 9, iptal_nedeni = @neden WHERE id = @Id", new { neden, k.Id });
            if (k.Durum == KalemDurum.Bekliyor || !MutfagaGider(o, k.UrunId)) _s.Stok.ReceteIade(o, k);
        }

        public void IkramYap(int kalemId, bool ikram)
        {
            _s.Iste(Izin.IndirimVeIkram);
            _s.Vt.Islem(o =>
            {
                var k = KalemGetir(o, kalemId);
                AcikGetir(o, k.AdisyonId);
                if (k.Durum == KalemDurum.Iptal) throw new IsKuraliHatasi("İptal edilmiş satır ikram olamaz.");
                o.Calistir("UPDATE adisyon_kalem SET ikram = @ikram WHERE id = @kalemId", new { ikram, kalemId });
                _s.Logla(o, ikram ? "İkram" : "İkram geri alındı", $"#{k.AdisyonId} {k.UrunAd}");
                FazlaOdemeKontrol(o, k.AdisyonId);
            });
        }

        public void IndirimYap(int adisyonId, int yuzde, decimal tutar)
        {
            _s.Iste(Izin.IndirimVeIkram);
            if (yuzde < 0 || yuzde > 100 || tutar < 0) throw new IsKuraliHatasi("İndirim değeri geçersiz.");
            _s.Vt.Islem(o =>
            {
                AcikGetir(o, adisyonId);
                o.Calistir("UPDATE adisyon SET indirim_yuzde = @yuzde, indirim_tutar = @kurus WHERE id = @adisyonId",
                    new { yuzde, kurus = Oturum.Kurus(tutar), adisyonId });
                _s.Logla(o, "İndirim", $"#{adisyonId} %{yuzde} + {tutar:N2} TL");
                FazlaOdemeKontrol(o, adisyonId);
            });
        }

        private static void FazlaOdemeKontrol(Oturum o, int adisyonId)
        {
            if (Getir(o, adisyonId).Kalan < 0)
                throw new IsKuraliHatasi("Alınan ödeme yeni toplamı aşıyor. Önce ödemeyi geri alın.");
        }

        public void MusteriBagla(int adisyonId, int? musteriId)
        {
            _s.Iste(Izin.SiparisAl);
            _s.Vt.Islem(o =>
            {
                if (AcikGetir(o, adisyonId).Tur == AdisyonTuru.Paket && musteriId == null)
                    throw new IsKuraliHatasi("Paket siparişte müşteri kaldırılamaz.");
                if (o.Sayi("SELECT COUNT(*) FROM odeme WHERE adisyon_id = @adisyonId AND tur = 4", new { adisyonId }) > 0)
                    throw new IsKuraliHatasi("Veresiye yazılmış adisyonun müşterisi değiştirilemez.");
                o.Calistir("UPDATE adisyon SET musteri_id = @musteriId WHERE id = @adisyonId", new { musteriId, adisyonId });
            });
        }

        // ---- Masa taşıma ve birleştirme ----

        public void MasaTasi(int adisyonId, int yeniMasaId)
        {
            _s.Iste(Izin.SiparisAl);
            _s.Vt.Islem(o =>
            {
                var a = AcikGetir(o, adisyonId);
                if (a.Tur != AdisyonTuru.Masa) throw new IsKuraliHatasi("Yalnızca masa adisyonu taşınabilir.");
                if (o.Sayi("SELECT COUNT(*) FROM masa WHERE id = @yeniMasaId AND aktif = 1", new { yeniMasaId }) == 0)
                    throw new IsKuraliHatasi("Hedef masa bulunamadı veya pasif.");
                if (o.Sayi("SELECT COUNT(*) FROM adisyon WHERE masa_id = @yeniMasaId AND durum = 1", new { yeniMasaId }) > 0)
                    throw new IsKuraliHatasi("Hedef masa dolu. Birleştirmeyi kullanın.");
                o.Calistir("UPDATE adisyon SET masa_id = @yeniMasaId WHERE id = @adisyonId", new { yeniMasaId, adisyonId });
                _s.Logla(o, "Masa taşındı", $"#{adisyonId} {a.MasaAd}");
            });
        }

        /// <summary>Kaynak adisyonun satırlarını ve ödemelerini hedefe aktarır, kaynağı kapatır.</summary>
        public void Birlestir(int kaynakId, int hedefId)
        {
            _s.Iste(Izin.SiparisAl);
            if (kaynakId == hedefId) throw new IsKuraliHatasi("Farklı iki masa seçin.");
            _s.Vt.Islem(o =>
            {
                var k = AcikGetir(o, kaynakId);
                var h = AcikGetir(o, hedefId);
                if (k.Tur != AdisyonTuru.Masa || h.Tur != AdisyonTuru.Masa) throw new IsKuraliHatasi("Yalnızca masalar birleştirilebilir.");
                if (k.IndirimYuzde > 0 || k.IndirimTutar > 0 || h.IndirimYuzde > 0 || h.IndirimTutar > 0)
                    throw new IsKuraliHatasi("Önce indirimleri kaldırın, birleştirdikten sonra yeniden uygulayın.");
                var p = new { kaynakId, hedefId };
                o.Calistir("UPDATE adisyon_kalem SET adisyon_id = @hedefId WHERE adisyon_id = @kaynakId", p);
                o.Calistir("UPDATE odeme SET adisyon_id = @hedefId WHERE adisyon_id = @kaynakId", p);
                o.Calistir("UPDATE cari_hareket SET adisyon_id = @hedefId WHERE adisyon_id = @kaynakId", p);
                o.Calistir("UPDATE adisyon SET durum = 3, iptal_nedeni = @neden, kapanis = @tarih WHERE id = @kaynakId",
                    new { neden = $"#{hedefId} ile birleştirildi", tarih = _s.Saat(), kaynakId });
                _s.Logla(o, "Masa birleştirme", $"{k.MasaAd} -> {h.MasaAd}");
            });
        }

        // ---- Ödeme ve kapanış ----

        /// <summary>
        /// Tam ya da parça ödeme alır. Kalan sıfırlanınca adisyon kendiliğinden kapanır.
        /// Dönen değer: adisyon kapandı mı?
        /// </summary>
        public bool OdemeAl(int adisyonId, OdemeTuru tur, decimal tutar)
        {
            _s.Iste(Izin.OdemeAl);
            tutar = Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
            if (tutar <= 0) throw new IsKuraliHatasi("Tutar sıfırdan büyük olmalı.");
            return _s.Vt.Islem(o =>
            {
                var a = AcikGetir(o, adisyonId);
                if (tutar > a.Kalan) throw new IsKuraliHatasi($"Kalan tutar {a.Kalan:N2} TL.");
                Gonder(o, adisyonId);
                o.Calistir("INSERT INTO odeme (adisyon_id, tur, tutar, tarih, personel_id) VALUES (@adisyonId, @tur, @kurus, @tarih, @kisi)",
                    new { adisyonId, tur, kurus = Oturum.Kurus(tutar), tarih = _s.Saat(), kisi = _s.Aktif.Id });
                if (tur == OdemeTuru.Veresiye)
                {
                    if (a.MusteriId == null) throw new IsKuraliHatasi("Veresiye için adisyona müşteri bağlayın.");
                    _s.Musteriler.HareketYaz(o, a.MusteriId.Value, tutar, null, adisyonId, $"Adisyon #{adisyonId}");
                }
                if (tutar < a.Kalan) return false;
                Kapat(o, adisyonId);
                return true;
            });
        }

        /// <summary>Yanlış alınan ödemeyi geri alır (yalnızca açık adisyonda ve gün sonu alınmadan).</summary>
        public void OdemeSil(int odemeId)
        {
            _s.Iste(Izin.SiparisIptal);
            _s.Vt.Islem(o =>
            {
                var adisyonId = o.Sayi("SELECT adisyon_id FROM odeme WHERE id = @odemeId", new { odemeId });
                var a = AcikGetir(o, adisyonId);
                var od = o.Tek<Odeme>("SELECT * FROM odeme WHERE id = @odemeId", new { odemeId });
                if (o.Sayi("SELECT COUNT(*) FROM gun_sonu WHERE bitis > @Tarih", new { od.Tarih }) > 0)
                    throw new IsKuraliHatasi("Gün sonu alınmış ödeme silinemez.");
                o.Calistir("DELETE FROM odeme WHERE id = @odemeId", new { odemeId });
                if (od.Tur == OdemeTuru.Veresiye)
                    _s.Musteriler.HareketYaz(o, a.MusteriId.Value, -od.Tutar, null, adisyonId, $"Adisyon #{adisyonId} düzeltme");
                _s.Logla(o, "Ödeme geri alındı", $"#{adisyonId} {od.Tur} {od.Tutar:N2} TL");
            });
        }

        /// <summary>Tamamı ikram ya da %100 indirimli hesabı ödeme almadan kapatır.</summary>
        public void OdemesizKapat(int adisyonId)
        {
            _s.Iste(Izin.OdemeAl);
            _s.Vt.Islem(o =>
            {
                if (AcikGetir(o, adisyonId).Kalan != 0) throw new IsKuraliHatasi("Ödenmemiş tutar var.");
                if (!Kalemler(o, adisyonId).Any(k => k.Durum != KalemDurum.Iptal))
                    throw new IsKuraliHatasi("Adisyonda ürün yok. İptal etmeyi kullanın.");
                Gonder(o, adisyonId);
                Kapat(o, adisyonId);
            });
        }

        private void Kapat(Oturum o, int adisyonId)
        {
            o.Calistir("UPDATE adisyon SET durum = 2, kapanis = @tarih WHERE id = @adisyonId", new { tarih = _s.Saat(), adisyonId });
            // Masa kalktıysa hazır bekleyen satırlar servis edilmiştir; paketler teslimde kapanır.
            o.Calistir(@"UPDATE adisyon_kalem SET durum = 4 WHERE adisyon_id = @adisyonId AND durum = 3
                         AND (SELECT tur FROM adisyon WHERE id = @adisyonId) = 1", new { adisyonId });
        }

        public void IptalEt(int adisyonId, string neden)
        {
            _s.Iste(Izin.SiparisAl);
            _s.Vt.Islem(o =>
            {
                var a = AcikGetir(o, adisyonId);
                if (a.Odenen > 0) throw new IsKuraliHatasi("Ödeme alınmış adisyon iptal edilemez. Önce ödemeyi geri alın.");
                var satirlar = Kalemler(o, adisyonId).Where(k => k.Durum != KalemDurum.Iptal).ToList();
                // Boş açılmış masayı garson da kapatabilir; gönderilmiş sipariş varsa yetki gerekir.
                if (satirlar.Any(k => k.Durum != KalemDurum.Yeni))
                {
                    _s.Iste(Izin.SiparisIptal);
                    Sistem.Zorunlu(neden, "İptal nedeni");
                }
                foreach (var k in satirlar)
                    if (k.Durum == KalemDurum.Yeni) o.Calistir("DELETE FROM adisyon_kalem WHERE id = @Id", new { k.Id });
                    else Iptal(o, k, neden);
                o.Calistir("UPDATE adisyon SET durum = 3, iptal_nedeni = @neden, kapanis = @tarih WHERE id = @adisyonId",
                    new { neden = string.IsNullOrWhiteSpace(neden) ? "Sipariş girilmedi" : neden, tarih = _s.Saat(), adisyonId });
                _s.Logla(o, "Adisyon iptali", $"#{adisyonId} {neden}");
            });
        }

        // ---- Paket servis ----

        public void YolaCikar(int adisyonId, string kurye)
        {
            _s.Iste(Izin.SiparisAl);
            _s.Vt.Islem(o =>
            {
                var a = Getir(o, adisyonId);
                if (a.Tur != AdisyonTuru.Paket || a.Durum == AdisyonDurum.Iptal) throw new IsKuraliHatasi("Bu bir paket siparişi değil.");
                if (a.PaketDurum == PaketDurum.TeslimEdildi) throw new IsKuraliHatasi("Bu paket zaten teslim edilmiş.");
                if (Kalemler(o, adisyonId).Any(k => k.Durum < KalemDurum.Hazir)) throw new IsKuraliHatasi("Mutfakta bekleyen ürün var.");
                o.Calistir("UPDATE adisyon SET paket_durum = 2, kurye = @kurye WHERE id = @adisyonId", new { kurye = Sistem.Zorunlu(kurye, "Kurye"), adisyonId });
            });
        }

        public void TeslimEt(int adisyonId)
        {
            _s.Iste(Izin.SiparisAl);
            _s.Vt.Islem(o =>
            {
                var a = Getir(o, adisyonId);
                if (a.Tur == AdisyonTuru.Masa) throw new IsKuraliHatasi("Bu bir paket siparişi değil.");
                if (a.Durum == AdisyonDurum.Iptal) throw new IsKuraliHatasi("İptal edilmiş sipariş teslim edilemez.");
                if (a.PaketDurum == PaketDurum.TeslimEdildi) throw new IsKuraliHatasi("Bu sipariş zaten teslim edilmiş.");
                if (a.Durum == AdisyonDurum.Acik) throw new IsKuraliHatasi("Önce ödemeyi alın.");
                if (Kalemler(o, adisyonId).Any(k => k.Durum < KalemDurum.Hazir)) throw new IsKuraliHatasi("Mutfakta bekleyen ürün var.");
                o.Calistir("UPDATE adisyon SET paket_durum = 3 WHERE id = @adisyonId", new { adisyonId });
                o.Calistir("UPDATE adisyon_kalem SET durum = 4 WHERE adisyon_id = @adisyonId AND durum = 3", new { adisyonId });
            });
        }
    }
}
