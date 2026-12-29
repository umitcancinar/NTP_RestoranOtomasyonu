using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Restoran.Core.Modeller;

namespace Restoran.Core.Veri
{
    /// <summary>
    /// SQLite dosyasına açılan kapı. Çekirdek katman SQLite paketini tanımaz;
    /// bağlantıyı nasıl açacağını dışarıdan alır (bağımlılığın tersine çevrilmesi).
    /// </summary>
    public class Veritabani
    {
        private readonly Func<DbConnection> _baglantiUret;

        public Veritabani(Func<DbConnection> baglantiUret)
        {
            _baglantiUret = baglantiUret;
        }

        /// <summary>Tek seferlik okuma.</summary>
        public T Oku<T>(Func<Oturum, T> is_)
        {
            using (var b = Ac())
                return is_(new Oturum(b, null));
        }

        /// <summary>
        /// Birden çok yazmayı tek pakette yapar: hepsi olur ya da hiçbiri olmaz.
        /// Örneğin sipariş mutfağa giderken stok düşmesi yarıda kalamaz.
        /// </summary>
        public T Islem<T>(Func<Oturum, T> is_)
        {
            using (var b = Ac())
            using (var t = b.BeginTransaction())
            {
                var sonuc = is_(new Oturum(b, t));
                t.Commit();   // Buraya gelmeden hata çıkarsa Dispose geri alır
                return sonuc;
            }
        }

        public void Islem(Action<Oturum> is_) => Islem(o => { is_(o); return 0; });

        private DbConnection Ac()
        {
            var b = _baglantiUret();
            b.Open();
            var o = new Oturum(b, null);
            o.Calistir("PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;");
            return b;
        }

        public void SemayiKur()
        {
            Oku(o => { o.Skaler("PRAGMA journal_mode = WAL"); return 0; });
            Islem(o =>
            {
                var surum = Convert.ToInt32(o.Skaler("PRAGMA user_version"));
                for (var i = surum; i < Sema.Surumler.Length; i++)
                {
                    o.Calistir(Sema.Surumler[i]);
                    o.Calistir("PRAGMA user_version = " + (i + 1));
                }
            });
        }

        /// <summary>Program açıkken bile tutarlı bir kopya çıkarır.</summary>
        public void Yedekle(string hedef)
        {
            if (File.Exists(hedef)) File.Delete(hedef);
            Oku(o => { o.Calistir("VACUUM INTO @hedef", new { hedef }); return 0; });
        }
    }

    /// <summary>Açık bir bağlantı üzerinde sorgu çalıştıran küçük yardımcı (mini ORM).</summary>
    public class Oturum
    {
        private readonly DbConnection _baglanti;
        private readonly DbTransaction _islem;

        internal Oturum(DbConnection baglanti, DbTransaction islem)
        {
            _baglanti = baglanti;
            _islem = islem;
        }

        public int Calistir(string sql, object p = null)
        {
            using (var k = Komut(sql, p)) return k.ExecuteNonQuery();
        }

        public object Skaler(string sql, object p = null)
        {
            using (var k = Komut(sql, p))
            {
                var d = k.ExecuteScalar();
                return d is DBNull ? null : d;
            }
        }

        public int Sayi(string sql, object p = null) => Convert.ToInt32(Skaler(sql, p) ?? 0, CultureInfo.InvariantCulture);

        public decimal ParaOku(string sql, object p = null) => Convert.ToDecimal(Skaler(sql, p) ?? 0, CultureInfo.InvariantCulture) / 100m;

        public int Ekle(string sql, object p)
        {
            Calistir(sql, p);
            return Sayi("SELECT last_insert_rowid()");
        }

        public T Tek<T>(string sql, object p = null) where T : class, new() => Sorgu<T>(sql, p).FirstOrDefault();

        public List<T> Sorgu<T>(string sql, object p = null) where T : class, new()
        {
            var liste = new List<T>();
            using (var k = Komut(sql, p))
            using (var r = k.ExecuteReader())
            {
                // urun_ad kolonu -> UrunAd özelliği
                var ozellikler = typeof(T).GetProperties().Where(x => x.CanWrite)
                    .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);
                var esleme = new PropertyInfo[r.FieldCount];
                for (var i = 0; i < r.FieldCount; i++)
                    ozellikler.TryGetValue(r.GetName(i).Replace("_", ""), out esleme[i]);

                while (r.Read())
                {
                    var n = new T();
                    for (var i = 0; i < esleme.Length; i++)
                        if (esleme[i] != null && !r.IsDBNull(i))
                            esleme[i].SetValue(n, Oku(r.GetValue(i), esleme[i]), null);
                    liste.Add(n);
                }
            }
            return liste;
        }

        private static object Oku(object ham, PropertyInfo ozellik)
        {
            var c = CultureInfo.InvariantCulture;
            var tip = Nullable.GetUnderlyingType(ozellik.PropertyType) ?? ozellik.PropertyType;
            if (tip.IsEnum) return Enum.ToObject(tip, Convert.ToInt32(ham, c));
            if (tip == typeof(bool)) return Convert.ToInt64(ham, c) != 0;
            if (tip == typeof(DateTime))
                return ham is DateTime ? ham : DateTime.ParseExact(Convert.ToString(ham, c), TarihBicimi, c);
            if (tip == typeof(decimal))
            {
                var d = Convert.ToDecimal(ham, c);
                return ozellik.IsDefined(typeof(ParaAttribute), false) ? d / 100m : d;
            }
            return Convert.ChangeType(ham, tip, c);
        }

        public const string TarihBicimi = "yyyy-MM-dd HH:mm:ss";

        /// <summary>TL tutarını veritabanındaki kuruş karşılığına çevirir.</summary>
        public static long Kurus(decimal tl) => (long)Math.Round(tl * 100m, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Değerler SQL metnine eklenmez, parametre olarak gönderilir.
        /// Böylece SQL injection mümkün olmaz.
        /// </summary>
        private DbCommand Komut(string sql, object p)
        {
            var k = _baglanti.CreateCommand();
            k.CommandText = sql;
            k.Transaction = _islem;
            if (p != null)
                foreach (var o in p.GetType().GetProperties())
                {
                    var prm = k.CreateParameter();
                    prm.ParameterName = "@" + o.Name;
                    prm.Value = Yaz(o.GetValue(p, null));
                    k.Parameters.Add(prm);
                }
            return k;
        }

        private static object Yaz(object d)
        {
            if (d == null) return DBNull.Value;
            if (d is DateTime) return ((DateTime)d).ToString(TarihBicimi, CultureInfo.InvariantCulture);
            if (d is bool) return (bool)d ? 1L : 0L;
            if (d is Enum || d is int) return Convert.ToInt64(d, CultureInfo.InvariantCulture);
            if (d is decimal) return Convert.ToDouble(d, CultureInfo.InvariantCulture);
            return d;
        }
    }
}
