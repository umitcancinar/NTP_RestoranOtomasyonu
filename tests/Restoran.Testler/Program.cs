using System;
using System.Data.Common;
using System.IO;
using System.Linq;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;

namespace Restoran.Testler
{
    /// <summary>
    /// Paket gerektirmeyen küçük test koşucusu: dotnet run --project tests/Restoran.Testler
    /// Her test sıfırdan bir veritabanı dosyasıyla başlar.
    /// </summary>
    internal static partial class Program
    {
        private static int _gecen, _kalan;
        private static DateTime _saat;

        private static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Test("Hesap: toplam, yüzde indirim, parça ödeme, otomatik kapanış", s =>
            {
                var a = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(a, U(s, "Izgara köfte"), 2);      // 780
                s.Adisyonlar.KalemEkle(a, U(s, "Kola"));                 // 80
                Esit(860m, s.Adisyonlar.Getir(a).Toplam);
                s.Adisyonlar.IndirimYap(a, 10, 0);
                Esit(774m, s.Adisyonlar.Getir(a).Toplam);
                Esit(false, s.Adisyonlar.OdemeAl(a, OdemeTuru.Nakit, 300));
                Esit(474m, s.Adisyonlar.Getir(a).Kalan);
                Hata(() => s.Adisyonlar.OdemeAl(a, OdemeTuru.Kart, 474.01m));
                Esit(true, s.Adisyonlar.OdemeAl(a, OdemeTuru.Kart, 474));
                Esit(AdisyonDurum.Kapali, s.Adisyonlar.Getir(a).Durum);
                Hata(() => s.Adisyonlar.KalemEkle(a, U(s, "Kola")));
                Esit(1, s.Adisyonlar.Gecmis(_saat.Date, _saat.Date.AddDays(1)).Count);
            });

            Test("Kuruş kaymaz: 3 x 33,33 ve yarım porsiyon", s =>
            {
                s.Urunler.Kaydet(new Urun { Ad = "Deneme", KategoriId = s.Urunler.Kategoriler()[0].Id, Fiyat = 33.33m });
                var a = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(a, U(s, "Deneme"), 3);
                Esit(99.99m, s.Adisyonlar.Getir(a).Toplam);
                s.Adisyonlar.KalemEkle(a, U(s, "Izgara köfte"), 1.5m);
                Esit(684.99m, s.Adisyonlar.Getir(a).Toplam);
            });

            Test("Stok: gönderince düşer, bekleyen iptalde döner, pişen iptalde dönmez", s =>
            {
                var a = Masa(s, "Salon 1");
                var k1 = s.Adisyonlar.KalemEkle(a, U(s, "Izgara köfte"), 2);
                Esit(25m, Stok(s, "Dana kıyma"));
                s.Adisyonlar.MutfagaGonder(a);
                Esit(24.64m, Stok(s, "Dana kıyma"));
                Hata(() => s.Adisyonlar.KalemIptal(k1, ""));
                s.Adisyonlar.KalemIptal(k1, "Vazgeçti");
                Esit(25m, Stok(s, "Dana kıyma"));
                var k2 = s.Adisyonlar.KalemEkle(a, U(s, "Izgara köfte"), 2);
                s.Adisyonlar.MutfagaGonder(a);
                s.Mutfak.Ilerlet(k2);
                s.Adisyonlar.KalemIptal(k2, "Geç kaldı");
                Esit(24.64m, Stok(s, "Dana kıyma"));
                Esit(0m, s.Adisyonlar.Getir(a).Toplam);
            });

            Test("Stok: hazır içecek iptalinde şişe rafa döner", s =>
            {
                var a = Masa(s, "Salon 1");
                var k = s.Adisyonlar.KalemEkle(a, U(s, "Kola"), 3);
                s.Adisyonlar.MutfagaGonder(a);
                Esit(93m, Stok(s, "Kola 330 ml"));
                Esit(0, s.Mutfak.Bekleyenler().Count);
                s.Adisyonlar.KalemIptal(k, "Yanlış");
                Esit(96m, Stok(s, "Kola 330 ml"));
            });

            Test("Stok: giriş maliyeti ağırlıklı ortalama, sayım ve fire", s =>
            {
                var m = s.Stok.Listele().First(x => x.Ad == "Un");       // 50 kg, 32 TL
                s.Stok.Giris(m.Id, 50, 40, "Fatura");
                Esit(36m, s.Stok.Listele().First(x => x.Id == m.Id).BirimMaliyet);
                s.Stok.Fire(m.Id, 5, "Nemlendi");
                s.Stok.Sayim(m.Id, 90);
                Esit(90m, Stok(s, "Un"));
                Hata(() => s.Stok.Fire(m.Id, 1000, "x"));
                Esit("Ayran 300 ml", s.Stok.Kritikler().Single().Ad);
            });

            Test("Mutfak: sıra, durum ilerleme ve kapanmış gel-al siparişi", s =>
            {
                var g = s.Adisyonlar.PaketAc(AdisyonTuru.GelAl, null);
                var k = s.Adisyonlar.KalemEkle(g, U(s, "Kıymalı pide"));
                Esit(true, s.Adisyonlar.OdemeAl(g, OdemeTuru.Nakit, 280));
                Esit(1, s.Mutfak.Bekleyenler().Count);                   // Ödendi ama hâlâ pişecek
                Hata(() => s.Adisyonlar.TeslimEt(g));
                s.Mutfak.Ilerlet(k); s.Mutfak.Ilerlet(k);
                Esit(KalemDurum.Hazir, s.Mutfak.Bekleyenler()[0].Durum);
                s.Adisyonlar.TeslimEt(g);
                Esit(0, s.Mutfak.Bekleyenler().Count);
                Esit(0, s.Adisyonlar.AktifPaketler().Count);
                Hata(() => s.Mutfak.Ilerlet(k));
            });

            Test("Paket servis: adres, kurye ve teslim kuralları", s =>
            {
                Hata(() => s.Adisyonlar.PaketAc(AdisyonTuru.Paket, null));
                var m = s.Musteriler.Listele()[0];
                var p = s.Adisyonlar.PaketAc(AdisyonTuru.Paket, m.Id);
                var k = s.Adisyonlar.KalemEkle(p, U(s, "Kaşarlı pide"));
                Hata(() => s.Adisyonlar.YolaCikar(p, "Ali"));
                s.Adisyonlar.MutfagaGonder(p);
                s.Mutfak.Ilerlet(k); s.Mutfak.Ilerlet(k);
                s.Adisyonlar.YolaCikar(p, "Ali");
                Hata(() => s.Adisyonlar.TeslimEt(p));
                s.Adisyonlar.OdemeAl(p, OdemeTuru.Nakit, 260);
                Esit(1, s.Adisyonlar.AktifPaketler().Count);
                s.Adisyonlar.TeslimEt(p);
                Esit(0, s.Adisyonlar.AktifPaketler().Count);
            });

            Test("Masa: taşıma ve birleştirme", s =>
            {
                var a = Masa(s, "Salon 1"); var b = Masa(s, "Salon 2");
                Esit(a, Masa(s, "Salon 1"));                             // Aynı masada ikinci adisyon açılmaz
                s.Adisyonlar.KalemEkle(a, U(s, "Kola"));
                s.Adisyonlar.KalemEkle(b, U(s, "Su"));
                s.Adisyonlar.OdemeAl(a, OdemeTuru.Nakit, 30);
                Hata(() => s.Adisyonlar.MasaTasi(a, M(s, "Salon 2")));
                s.Adisyonlar.MasaTasi(a, M(s, "Teras 1"));
                s.Adisyonlar.Birlestir(a, b);
                var sonuc = s.Adisyonlar.Getir(b);
                Esit(100m, sonuc.Toplam); Esit(30m, sonuc.Odenen);
                Esit(1, s.Masalar.Durumlar().Count(x => x.Dolu));
            });

            Test("Veresiye: borç, tahsilat ve bakiye koruması", s =>
            {
                var a = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(a, U(s, "Künefe"));
                Hata(() => s.Adisyonlar.OdemeAl(a, OdemeTuru.Veresiye, 210));
                Esit(KalemDurum.Yeni, s.Adisyonlar.Kalemler(a)[0].Durum); // Hata olunca hiçbir şey değişmemeli
                var m = s.Musteriler.Listele()[0];
                s.Adisyonlar.MusteriBagla(a, m.Id);
                s.Adisyonlar.OdemeAl(a, OdemeTuru.Veresiye, 210);
                Esit(210m, s.Musteriler.Listele()[0].Bakiye);
                Hata(() => s.Musteriler.Sil(m.Id));
                Hata(() => s.Musteriler.Tahsilat(m.Id, 211, OdemeTuru.Nakit));
                s.Musteriler.Tahsilat(m.Id, 200, OdemeTuru.Nakit);
                Esit(10m, s.Musteriler.Listele()[0].Bakiye);
                Esit(1, s.Musteriler.Listele()[0].SiparisSayisi);
            });

            Test("Ödeme alındıktan sonra toplam ödemenin altına inemez", s =>
            {
                var a = Masa(s, "Salon 1");
                var k = s.Adisyonlar.KalemEkle(a, U(s, "Künefe"));
                s.Adisyonlar.KalemEkle(a, U(s, "Çay"));
                s.Adisyonlar.OdemeAl(a, OdemeTuru.Nakit, 200);
                Hata(() => s.Adisyonlar.KalemIptal(k, "x"));
                Hata(() => s.Adisyonlar.IkramYap(k, true));
                Hata(() => s.Adisyonlar.IndirimYap(a, 50, 0));
                Hata(() => s.Adisyonlar.IptalEt(a, "x"));
                s.Adisyonlar.OdemeSil(s.Adisyonlar.Odemeler(a)[0].Id);
                s.Adisyonlar.IptalEt(a, "Müşteri kalktı");
                Esit(AdisyonDurum.Iptal, s.Adisyonlar.Getir(a).Durum);
            });

            Test("İkram: tamamı ikram hesap ödemesiz kapanır", s =>
            {
                var a = Masa(s, "Salon 1");
                Hata(() => s.Adisyonlar.OdemesizKapat(a));
                var k = s.Adisyonlar.KalemEkle(a, U(s, "Çay"), 2);
                s.Adisyonlar.IkramYap(k, true);
                Esit(0m, s.Adisyonlar.Getir(a).Toplam);
                s.Adisyonlar.OdemesizKapat(a);
                Esit(60m, s.Raporlar.Ozet(_saat.Date, _saat.Date.AddDays(1)).Ikram);
            });

            Test("Fiyat değişse de eski adisyon değişmez", s =>
            {
                var a = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(a, U(s, "Kola"));
                var u = s.Urunler.Listele().First(x => x.Ad == "Kola");
                u.Fiyat = 100; s.Urunler.Kaydet(u);
                Esit(80m, s.Adisyonlar.Getir(a).Toplam);
                Esit(1, s.Urunler.Recete(u.Id).Count);                    // Reçete verilmezse korunur
            });

            Test("Gün sonu: kasa hesabı ve devreden aralık", s =>
            {
                var a = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(a, U(s, "Izgara köfte"));
                Hata(() => s.Kasa.GunSonuAl(500, 0));                    // Açık adisyon var
                s.Adisyonlar.OdemeAl(a, OdemeTuru.Nakit, 300);
                s.Adisyonlar.OdemeAl(a, OdemeTuru.Kart, 90);
                s.Kasa.GiderEkle(new Gider { Kategori = "Market", Tutar = 50 });
                _saat = _saat.AddMinutes(1);
                var g = s.Kasa.GunSonuAl(500, 740);
                Esit(750m, g.BeklenenNakit); Esit(-10m, g.Fark); Esit(390m, g.ToplamSatis);
                var b = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(b, U(s, "Kola"));
                s.Adisyonlar.OdemeAl(b, OdemeTuru.Nakit, 80);
                _saat = _saat.AddMinutes(1);
                Esit(80m, s.Kasa.Hazirla(0).Nakit);                      // Önceki gün tekrar sayılmaz
            });

            Test("Raporlar birbirini tutar", s =>
            {
                foreach (var masa in new[] { "Salon 1", "Salon 2", "Salon 3" })
                {
                    var a = Masa(s, masa);
                    s.Adisyonlar.KalemEkle(a, U(s, "Tavuk şiş"));
                    s.Adisyonlar.KalemEkle(a, U(s, "Ayran"), 2);
                    s.Adisyonlar.OdemeAl(a, OdemeTuru.Kart, 420);
                }
                DateTime b = _saat.Date, e = b.AddDays(1);
                Esit(1260m, s.Raporlar.Ozet(b, e).Ciro);
                Esit(1260m, s.Raporlar.UrunSatis(b, e).Sum(x => x.Tutar));
                Esit(1260m, s.Raporlar.KategoriSatis(b, e).Sum(x => x.Tutar));
                Esit(1260m, s.Raporlar.OdemeDagilimi(b, e).Sum(x => x.Tutar));
                Esit(1260m, s.Raporlar.SaatlikYogunluk(b, e).Sum(x => x.Tutar));
                Esit(1260m, s.Raporlar.GunlukCiro(b, e).Single().Tutar);
                Esit(3m, s.Raporlar.PersonelSatis(b, e).Single().Adet);
                // 3 x (0,2 kg tavuk x 240 + 0,08 kg pirinç x 85) + 6 ayran x 14
                Esit(248.4m, s.Raporlar.Ozet(b, e).MalzemeMaliyeti);
            });

            Test("Rezervasyon: aynı masada 2 saat içinde çakışma", s =>
            {
                var t = _saat.AddHours(2);
                s.Masalar.RezervasyonKaydet(new Rezervasyon { MusteriAd = "Ayşe", MasaId = M(s, "Salon 5"), Tarih = t });
                Hata(() => s.Masalar.RezervasyonKaydet(new Rezervasyon { MusteriAd = "Can", MasaId = M(s, "Salon 5"), Tarih = t.AddHours(1) }));
                s.Masalar.RezervasyonKaydet(new Rezervasyon { MusteriAd = "Can", MasaId = M(s, "Salon 5"), Tarih = t.AddHours(2) });
                Esit(t.ToString("g"), s.Masalar.Durumlar().Single(x => x.Rezervasyon != null).Rezervasyon.Value.ToString("g"));
            });

            Test("Yetki: garson ödeme alamaz, mutfak sipariş giremez, PIN kilitlenir", s =>
            {
                s.Personeller.Kaydet(new Personel { Ad = "Garson", Rol = Rol.Garson }, "1111");
                s.Personeller.Kaydet(new Personel { Ad = "Aşçı", Rol = Rol.Mutfak }, "2222");
                Hata(() => s.Personeller.Kaydet(new Personel { Ad = "Kısa", Rol = Rol.Garson }, "12"));
                Hata(() => { var y = s.Personeller.Listele()[0]; y.Aktif = false; s.Personeller.Kaydet(y, null); });
                Func<string, int> p = ad => s.Personeller.Listele().First(x => x.Ad == ad).Id;
                s.Personeller.Giris(p("Garson"), "1111");
                var a = Masa(s, "Salon 1");
                var k = s.Adisyonlar.KalemEkle(a, U(s, "Kıymalı pide"));
                s.Adisyonlar.MutfagaGonder(a);
                Hata(() => s.Adisyonlar.OdemeAl(a, OdemeTuru.Nakit, 280));
                Hata(() => s.Adisyonlar.KalemIptal(k, "x"));
                Hata(() => s.Mutfak.Ilerlet(k));
                Hata(() => s.Raporlar.Ozet(_saat, _saat));
                s.Personeller.Giris(p("Aşçı"), "2222");
                Hata(() => s.Adisyonlar.KalemEkle(a, U(s, "Kola")));
                s.Mutfak.Ilerlet(k); s.Mutfak.Ilerlet(k);
                s.Personeller.Giris(p("Garson"), "1111");
                s.Mutfak.Ilerlet(k);                                     // Hazırı garson servis eder
                for (var i = 0; i < 5; i++) Hata(() => s.Personeller.Giris(p("Garson"), "9999"));
                Hata(() => s.Personeller.Giris(p("Garson"), "1111"));
                _saat = _saat.AddSeconds(31);
                s.Personeller.Giris(p("Garson"), "1111");
            });

            Test("Gün sonu: ilk adisyondan önceki gider de hesaba girer", s =>
            {
                s.Kasa.GiderEkle(new Gider { Kategori = "Market", Tutar = 100 });
                _saat = _saat.AddHours(2);
                var a = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(a, U(s, "Kola"));
                s.Adisyonlar.OdemeAl(a, OdemeTuru.Nakit, 80);
                _saat = _saat.AddMinutes(1);
                var g = s.Kasa.GunSonuAl(500, 480);
                Esit(100m, g.GiderNakit);
                Esit(480m, g.BeklenenNakit);
                Esit(0m, g.Fark);
            });

            Test("Yedek: kopya açılır ve veriyi taşır", s =>
            {
                var a = Masa(s, "Salon 1");
                s.Adisyonlar.KalemEkle(a, U(s, "Kola"));
                var yedek = Path.Combine(Path.GetTempPath(), "restoran-yedek-" + Guid.NewGuid().ToString("N") + ".db");
                try
                {
                    s.Ayarlar.Yedekle(yedek);
                    var y = new Sistem(() => Baglanti(yedek));
                    Esit(80m, y.Adisyonlar.Getir(a).Toplam);
                }
                finally
                {
                    foreach (var ek in new[] { "", "-wal", "-shm" }) try { File.Delete(yedek + ek); } catch (IOException) { }
                }
            });

            Console.WriteLine();
            Console.WriteLine($"{_gecen} geçti, {_kalan} kaldı");
            return _kalan == 0 ? 0 : 1;
        }

        private static void Test(string ad, Action<Sistem> govde)
        {
            var yol = Path.Combine(Path.GetTempPath(), "restoran-test-" + Guid.NewGuid().ToString("N") + ".db");
            _saat = new DateTime(2026, 5, 4, 12, 0, 0);
            try
            {
                var s = new Sistem(() => Baglanti(yol)) { Saat = () => _saat };
                s.Personeller.IlkYonetici("Yönetici", "1234");
                s.Personeller.Giris(s.Personeller.Listele()[0].Id, "1234");
                s.Ayarlar.OrnekVeriYukle();
                govde(s);
                _gecen++;
                Console.WriteLine("  GEÇTİ  " + ad);
            }
            catch (Exception h)
            {
                _kalan++;
                Console.WriteLine("  KALDI  " + ad + Environment.NewLine + "         " + h);
            }
            finally
            {
                foreach (var ek in new[] { "", "-wal", "-shm" }) try { File.Delete(yol + ek); } catch (IOException) { }
            }
        }

        private static int M(Sistem s, string ad) => s.Masalar.Listele().First(x => x.Ad == ad).Id;
        private static int Masa(Sistem s, string ad) => s.Adisyonlar.MasaAc(M(s, ad));
        private static int U(Sistem s, string ad) => s.Urunler.Listele().First(x => x.Ad == ad).Id;
        private static decimal Stok(Sistem s, string ad) => s.Stok.Listele().First(x => x.Ad == ad).Miktar;

        private static void Esit<T>(T beklenen, T gelen)
        {
            if (!Equals(beklenen, gelen)) throw new Exception($"Beklenen {beklenen}, gelen {gelen}");
        }

        private static void Hata(Action is_)
        {
            try { is_(); }
            catch (IsKuraliHatasi) { return; }
            throw new Exception("Kural ihlali bekleniyordu ama işlem geçti.");
        }
    }
}
