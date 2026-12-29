namespace Restoran.Core.Modeller
{
    public enum Rol { Yonetici = 1, Kasiyer = 2, Garson = 3, Mutfak = 4 }

    public enum AdisyonTuru { Masa = 1, GelAl = 2, Paket = 3 }

    public enum AdisyonDurum { Acik = 1, Kapali = 2, Iptal = 3 }

    public enum PaketDurum { Hazirlaniyor = 1, Yolda = 2, TeslimEdildi = 3 }

    /// <summary>Bir sipariş satırının mutfaktaki yolculuğu.</summary>
    public enum KalemDurum
    {
        Yeni = 0,          // Ekrana eklendi, mutfağa henüz gönderilmedi
        Bekliyor = 1,      // Mutfak ekranına düştü
        Hazirlaniyor = 2,
        Hazir = 3,
        ServisEdildi = 4,
        Iptal = 9
    }

    public enum OdemeTuru { Nakit = 1, Kart = 2, YemekKarti = 3, Veresiye = 4 }

    public enum StokHareketTuru { Giris = 1, Satis = 2, Fire = 3, Sayim = 4, Iade = 5 }

    public enum RezervasyonDurum { Bekliyor = 1, Geldi = 2, Gelmedi = 3, Iptal = 4 }
}
