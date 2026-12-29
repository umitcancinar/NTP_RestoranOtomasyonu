# Sunum notları

## Kısa tanıtım

"Bir restoranın masa açılışından gün sonuna kadar bütün işini yöneten, internetsiz çalışan bir masaüstü programı. C# ile yazıldı, arayüzü DevExpress, veritabanı SQLite."

## 7 adımlık gösteri

1. **Giriş.** Yönetici PIN'i ile gir, sol menüyü göster. Önceden Personel ekranından bir garson ekle; onunla girince menünün kısaldığını göster.
2. **Masa aç.** Salon 1'e dokun, 2 Izgara köfte ve 1 Kola ekle. Köfteye "az pişmiş" notu yaz.
3. **Mutfağa gönder (F5).** Mutfak ekranında yalnızca köfte görünür, kola görünmez. Nedenini açıkla.
4. **Stok.** Dana kıyma 25 kg'dan 24,64 kg'a düştü: 2 porsiyon x 0,18 kg.
5. **Mutfakta ilerlet.** Karoya iki kez dokun, "Sipariş hazır" bildirimi gelir ve masa turuncu olur.
6. **Ödeme (F8).** %10 indirim yap: 860 TL, 774 TL olur. Kişiye böl 2, biri nakit biri kart ödesin.
7. **Rapor ve gün sonu.** Grafiği göster, gün sonunda kasa farkını göster.

## Kodda göstermeye değer 5 yer

| Yer | Ne anlatılır |
|---|---|
| `AdisyonServisi.OdemeAl` | Kalan sıfırlanınca hesap kendiliğinden kapanır |
| `Veritabani.Islem` | Transaction: hata olursa sipariş de stok da geri alınır |
| `AdisyonServisi.Iptal` | Mutfak başlamadıysa malzeme stoğa döner, başladıysa dönmez |
| `Sema.cs`, `v_adisyon` | Toplam saklanmaz, satırlardan hesaplanır |
| `Arayuz.Tablo` | DevExpress ayarları tek yerde, bütün ekranlar aynı |

## Gelebilecek sorular

**Neden SQLite?** Tek dosya, ayrı sunucu kurulumu istemez. Ağdan çok bilgisayar bağlanacaksa SQL Server gerekir.

**Para neden kuruş olarak tam sayı saklanıyor?** Ondalıklı sayı 0,1'i tam gösteremez, toplamlarda kuruş kayar.

**SQL injection'a karşı ne var?** Kullanıcının yazdığı hiçbir değer SQL metnine eklenmez, parametre olarak gider.

**PIN nerede saklanıyor?** Kendisi saklanmaz. Rastgele tuzla PBKDF2 özeti saklanır. 5 hatalı denemede 30 saniye kilitlenir.

**Fiyat değişirse eski adisyonlar bozulur mu?** Hayır. Satışta ürünün adı ve fiyatı adisyona kopyalanır.

**Neden iki katman?** Kurallar ekrandan bağımsız test edilebilsin diye. DevExpress bırakılsa bile `Restoran.Core` değişmez.

**Ürünü silince ne oluyor?** Silinmez, pasife alınır. Yoksa eski satışlar sahipsiz kalırdı.

**Aynı masaya iki adisyon açılabilir mi?** Hayır. Hem kod kontrol eder hem veritabanındaki benzersiz indeks engeller.

**DevExpress lisansı?** 30 günlük resmi deneme sürümü kullanıldı.
