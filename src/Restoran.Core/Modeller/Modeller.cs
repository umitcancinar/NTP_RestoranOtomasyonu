using System;

namespace Restoran.Core.Modeller
{
    /// <summary>
    /// Veritabanında kuruş (tam sayı) olarak saklanan, kodda TL (decimal) olarak kullanılan alanlar.
    /// Para ondalıklı (REAL) saklanırsa 0,1 + 0,2 gibi toplamlarda kuruş kayar.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ParaAttribute : Attribute { }

    public class Personel
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public Rol Rol { get; set; }
        public bool Aktif { get; set; } = true;
        public override string ToString() => Ad;
    }

    public class Salon
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public int Sira { get; set; }
    }

    public class Masa
    {
        public int Id { get; set; }
        public int SalonId { get; set; }
        public string SalonAd { get; set; }
        public string Ad { get; set; }
        public int Kapasite { get; set; } = 4;
    }

    /// <summary>Masa planındaki bir kutucuk: masa + varsa açık adisyonun özeti.</summary>
    public class MasaDurumu
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public int Kapasite { get; set; }
        public int SalonId { get; set; }
        public string SalonAd { get; set; }
        public int? AdisyonId { get; set; }
        public DateTime? Acilis { get; set; }
        public string PersonelAd { get; set; }
        [Para] public decimal Toplam { get; set; }
        [Para] public decimal Odenen { get; set; }
        public int HazirSayisi { get; set; }
        public DateTime? Rezervasyon { get; set; }
        public bool Dolu => AdisyonId.HasValue;
    }

    public class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Renk { get; set; } = "#2F6FED";
        public int Sira { get; set; }
    }

    public class Urun
    {
        public int Id { get; set; }
        public int KategoriId { get; set; }
        public string KategoriAd { get; set; }
        public string Ad { get; set; }
        public string Barkod { get; set; }
        [Para] public decimal Fiyat { get; set; }
        public int Kdv { get; set; } = 10;
        public bool MutfagaGider { get; set; } = true;
        public bool Aktif { get; set; } = true;
        /// <summary>Reçetedeki malzemelerin güncel maliyeti.</summary>
        [Para] public decimal Maliyet { get; set; }
        public decimal Kar => Fiyat - Maliyet;
    }

    public class Malzeme
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Birim { get; set; } = "kg";
        public decimal Miktar { get; set; }
        public decimal KritikMiktar { get; set; }
        [Para] public decimal BirimMaliyet { get; set; }
        public bool Kritik => Miktar <= KritikMiktar;
        public decimal StokDegeri => Math.Round(Miktar * BirimMaliyet, 2);
    }

    public class ReceteSatiri
    {
        public int MalzemeId { get; set; }
        public string MalzemeAd { get; set; }
        public string Birim { get; set; }
        public decimal Miktar { get; set; }
    }

    public class StokHareketi
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string MalzemeAd { get; set; }
        public StokHareketTuru Tur { get; set; }
        public decimal Miktar { get; set; }
        public string Birim { get; set; }
        public string Aciklama { get; set; }
        public string PersonelAd { get; set; }
    }

    public class Musteri
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }
        public string Notu { get; set; }
        /// <summary>Pozitif: müşterinin borcu var.</summary>
        [Para] public decimal Bakiye { get; set; }
        public int SiparisSayisi { get; set; }
        [Para] public decimal ToplamHarcama { get; set; }
        public DateTime? SonSiparis { get; set; }
    }

    public class CariHareket
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }
        [Para] public decimal Tutar { get; set; }
        public int? AdisyonId { get; set; }
        public string PersonelAd { get; set; }
    }

    public class Adisyon
    {
        public int Id { get; set; }
        public AdisyonTuru Tur { get; set; }
        public AdisyonDurum Durum { get; set; }
        public int? MasaId { get; set; }
        public string MasaAd { get; set; }
        public int? MusteriId { get; set; }
        public string MusteriAd { get; set; }
        public string MusteriTelefon { get; set; }
        public string MusteriAdres { get; set; }
        public string Kurye { get; set; }
        public PaketDurum? PaketDurum { get; set; }
        public int IndirimYuzde { get; set; }
        [Para] public decimal IndirimTutar { get; set; }
        public string Notu { get; set; }
        public string IptalNedeni { get; set; }
        public DateTime Acilis { get; set; }
        public DateTime? Kapanis { get; set; }
        public string PersonelAd { get; set; }
        [Para] public decimal AraToplam { get; set; }
        [Para] public decimal Indirim { get; set; }
        [Para] public decimal Toplam { get; set; }
        [Para] public decimal Odenen { get; set; }
        public decimal Kalan => Toplam - Odenen;
        public string Baslik => Tur == AdisyonTuru.Masa ? MasaAd : Tur == AdisyonTuru.Paket ? "Paket servis" : "Gel-al";
    }

    public class AdisyonKalem
    {
        public int Id { get; set; }
        public int AdisyonId { get; set; }
        public int UrunId { get; set; }
        public string UrunAd { get; set; }
        [Para] public decimal BirimFiyat { get; set; }
        public int Kdv { get; set; }
        public decimal Adet { get; set; }
        public string Notu { get; set; }
        public KalemDurum Durum { get; set; }
        public bool Ikram { get; set; }
        public string IptalNedeni { get; set; }
        public DateTime Eklenme { get; set; }
        [Para] public decimal Tutar { get; set; }
    }

    public class Odeme
    {
        public int Id { get; set; }
        public OdemeTuru Tur { get; set; }
        [Para] public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }
        public string PersonelAd { get; set; }
    }

    /// <summary>Mutfak ekranındaki tek satır.</summary>
    public class MutfakKalemi
    {
        public int Id { get; set; }
        public int AdisyonId { get; set; }
        public string Yer { get; set; }
        public string UrunAd { get; set; }
        public decimal Adet { get; set; }
        public string Notu { get; set; }
        public KalemDurum Durum { get; set; }
        public DateTime Gonderme { get; set; }
        public string PersonelAd { get; set; }
    }

    public class Gider
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Kategori { get; set; }
        public string Aciklama { get; set; }
        [Para] public decimal Tutar { get; set; }
        public OdemeTuru OdemeTuru { get; set; } = OdemeTuru.Nakit;
        public string PersonelAd { get; set; }
    }

    public class Rezervasyon
    {
        public int Id { get; set; }
        public string MusteriAd { get; set; }
        public string Telefon { get; set; }
        public int MasaId { get; set; }
        public string MasaAd { get; set; }
        public DateTime Tarih { get; set; }
        public int Kisi { get; set; } = 2;
        public string Notu { get; set; }
        public RezervasyonDurum Durum { get; set; } = RezervasyonDurum.Bekliyor;
    }

    public class LogKaydi
    {
        public DateTime Tarih { get; set; }
        public string PersonelAd { get; set; }
        public string Islem { get; set; }
        public string Detay { get; set; }
    }

    // ---- Raporlar ----

    public class RaporSatiri
    {
        public string Ad { get; set; }
        public decimal Adet { get; set; }
        [Para] public decimal Tutar { get; set; }
    }

    public class GunlukOzet
    {
        [Para] public decimal Ciro { get; set; }
        public int AdisyonSayisi { get; set; }
        [Para] public decimal Indirim { get; set; }
        [Para] public decimal Ikram { get; set; }
        [Para] public decimal Gider { get; set; }
        [Para] public decimal MalzemeMaliyeti { get; set; }
        public decimal Ortalama => AdisyonSayisi == 0 ? 0 : Math.Round(Ciro / AdisyonSayisi, 2);
        public decimal TahminiKar => Ciro - MalzemeMaliyeti - Gider;
    }

    public class GunSonu
    {
        public int Id { get; set; }
        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }
        [Para] public decimal AcilisNakit { get; set; }
        [Para] public decimal Nakit { get; set; }
        [Para] public decimal Kart { get; set; }
        [Para] public decimal YemekKarti { get; set; }
        [Para] public decimal Veresiye { get; set; }
        [Para] public decimal TahsilatNakit { get; set; }
        [Para] public decimal GiderNakit { get; set; }
        [Para] public decimal SayilanNakit { get; set; }
        public string PersonelAd { get; set; }
        public decimal ToplamSatis => Nakit + Kart + YemekKarti + Veresiye;
        public decimal BeklenenNakit => AcilisNakit + Nakit + TahsilatNakit - GiderNakit;
        public decimal Fark => SayilanNakit - BeklenenNakit;
    }
}
