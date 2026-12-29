using System;
using System.Data.Common;
using System.Linq;
using Restoran.Core.Modeller;
using Restoran.Core.Veri;

namespace Restoran.Core.Servisler
{
    /// <summary>Kullanıcıya olduğu gibi gösterilebilecek iş kuralı ihlali.</summary>
    public class IsKuraliHatasi : Exception
    {
        public IsKuraliHatasi(string mesaj) : base(mesaj) { }
    }

    public enum Izin
    {
        SiparisAl, OdemeAl, IndirimVeIkram, SiparisIptal, Mutfak, UrunYonet, StokYonet,
        MusteriYonet, TahsilatAl, GiderGir, RaporGor, GunSonuAl, PersonelYonet, AyarYonet
    }

    /// <summary>Programın bütün servislerini ve oturum açmış kişiyi bir arada tutar.</summary>
    public class Sistem
    {
        public Veritabani Vt { get; }
        public Personel Aktif { get; internal set; }

        public PersonelServisi Personeller { get; }
        public MasaServisi Masalar { get; }
        public UrunServisi Urunler { get; }
        public StokServisi Stok { get; }
        public AdisyonServisi Adisyonlar { get; }
        public MutfakServisi Mutfak { get; }
        public MusteriServisi Musteriler { get; }
        public KasaServisi Kasa { get; }
        public RaporServisi Raporlar { get; }
        public AyarServisi Ayarlar { get; }

        /// <summary>Testlerde saati ileri alabilmek için tek noktadan okunur.</summary>
        public Func<DateTime> Saat { get; set; } = () => DateTime.Now;

        public Sistem(Func<DbConnection> baglanti)
        {
            Vt = new Veritabani(baglanti);
            Vt.SemayiKur();
            Personeller = new PersonelServisi(this);
            Masalar = new MasaServisi(this);
            Urunler = new UrunServisi(this);
            Stok = new StokServisi(this);
            Adisyonlar = new AdisyonServisi(this);
            Mutfak = new MutfakServisi(this);
            Musteriler = new MusteriServisi(this);
            Kasa = new KasaServisi(this);
            Raporlar = new RaporServisi(this);
            Ayarlar = new AyarServisi(this);
        }

        public bool Yetkili(Izin izin)
        {
            if (Aktif == null) return false;
            switch (Aktif.Rol)
            {
                case Rol.Yonetici: return true;
                case Rol.Kasiyer:
                    return new[] { Izin.SiparisAl, Izin.OdemeAl, Izin.IndirimVeIkram, Izin.SiparisIptal, Izin.Mutfak,
                        Izin.MusteriYonet, Izin.TahsilatAl, Izin.GiderGir, Izin.GunSonuAl }.Contains(izin);
                case Rol.Garson: return izin == Izin.SiparisAl || izin == Izin.MusteriYonet;
                case Rol.Mutfak: return izin == Izin.Mutfak;
                default: return false;
            }
        }

        /// <summary>Yetki ekranda gizlenen düğmeye değil, buraya emanet: her işlem kendisi kontrol eder.</summary>
        internal void Iste(Izin izin)
        {
            if (!Yetkili(izin)) throw new IsKuraliHatasi("Bu işlem için yetkiniz yok.");
        }

        internal void Logla(Oturum o, string islem, string detay) =>
            o.Calistir("INSERT INTO islem_log (tarih, personel_id, islem, detay) VALUES (@tarih, @kisi, @islem, @detay)",
                new { tarih = Saat(), kisi = Aktif?.Id, islem, detay });

        internal static string Zorunlu(string deger, string alan)
        {
            if (string.IsNullOrWhiteSpace(deger)) throw new IsKuraliHatasi(alan + " boş bırakılamaz.");
            return deger.Trim();
        }
    }
}
