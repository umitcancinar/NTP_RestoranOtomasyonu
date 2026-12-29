using System;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using Restoran.Core.Servisler;

namespace Restoran.UI
{
    /// <summary>Açık olan sistemi ve dosya yollarını tutar.</summary>
    internal static class Uygulama
    {
        public static Sistem S { get; private set; }

        public static string Klasor { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RestoranOtomasyonu");
        public static string VeriDosyasi => Path.Combine(Klasor, "restoran.db");
        public static string YedekKlasoru => Path.Combine(Klasor, "Yedekler");

        public static void Baslat()
        {
            Directory.CreateDirectory(YedekKlasoru);
            S = new Sistem(() => Baglanti(VeriDosyasi));
        }

        private static SqliteConnection Baglanti(string dosya) =>
            new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = dosya, Pooling = false }.ToString());

        /// <summary>Günde bir kez otomatik yedek alır, son 14 taneyi saklar.</summary>
        public static void GunlukYedek()
        {
            var bugun = Path.Combine(YedekKlasoru, "otomatik-" + DateTime.Now.ToString("yyyy-MM-dd") + ".db");
            if (!File.Exists(bugun)) S.Ayarlar.Yedekle(bugun);
            foreach (var eski in Directory.GetFiles(YedekKlasoru, "otomatik-*.db").OrderByDescending(x => x).Skip(14))
                File.Delete(eski);
        }

        /// <summary>Yedeği doğrular, mevcut veriyi kenara kopyalar, sonra yedeği yerine koyar.</summary>
        public static void YedektenDon(string yedek)
        {
            if (!GecerliYedek(yedek)) throw new IsKuraliHatasi("Bu dosya bir restoran yedeği değil.");
            S.Ayarlar.Yedekle(Path.Combine(YedekKlasoru, "geri-donus-oncesi-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".db"));
            // Eski günlük dosyaları kalırsa yeni veritabanına karışır.
            foreach (var ek in new[] { "-wal", "-shm" }) File.Delete(VeriDosyasi + ek);
            File.Copy(yedek, VeriDosyasi, true);
        }

        private static bool GecerliYedek(string dosya)
        {
            try
            {
                using (var b = Baglanti(dosya))
                {
                    b.Open();
                    using (var k = b.CreateCommand())
                    {
                        k.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE name IN ('adisyon', 'personel', 'urun')";
                        return Convert.ToInt32(k.ExecuteScalar()) == 3;
                    }
                }
            }
            catch (SqliteException) { return false; }
        }
    }
}
