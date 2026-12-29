# Restoran Otomasyonu

C# (.NET 10, Windows Forms), DevExpress ve SQLite ile yazılmış, internetsiz çalışan restoran yönetim programı.

## Çalıştırma

1. `1-KUR.bat`: Git, .NET 10 SDK ve Visual Studio Community kurar.
2. DevExpress deneme anahtarını alın: [devexpress.com](https://www.devexpress.com/try) hesabıyla Download Manager'dan `DevExpress_License.txt` indirip `%AppData%\DevExpress\` klasörüne koyun. Deneme 30 gün sürer.
3. `2-DERLE-VE-CALISTIR.bat`: derler, testleri çalıştırır, programı açar.

İlk açılışta işletme adı ve yönetici PIN'i sorulur. "Örnek menü" işaretli kalırsa program dolu gelir.

`3-KURULUM-PAKETI.bat` başka bilgisayara kurulabilen tek bir `.exe` üretir.
**DevExpress deneme sürümüyle yapılan program müşteriye dağıtılamaz.** Satış ya da gerçek kullanım için DevExpress lisansı gerekir.

## Özellikler

| Bölüm | Neler var |
|---|---|
| Masalar | Salonlara göre renkli plan, süre, açık tutar, taşıma, birleştirme |
| Sipariş | Kategori ve ürün karoları, arama, barkod, yarım porsiyon, not, ikram, indirim, nedenli iptal |
| Mutfak | Canlı ekran, bekleme süresine göre renk, ikinci monitör penceresi, "hazır" bildirimi |
| Paket ve gel-al | Müşteri, adres, kurye, teslim takibi |
| Ödeme | Nakit, kart, yemek kartı, veresiye; parçalı ödeme, kişiye bölme, para üstü |
| Eski adisyonlar | Tarih, arama, gruplama, fişi yeniden gösterme, Excel |
| Stok | Reçeteden otomatik düşme, mal girişi, fire, sayım, kritik seviye, ortalama maliyet |
| Müşteri | Sipariş geçmişi, veresiye hesabı, tahsilat |
| Rezervasyon | Masa çakışma kontrolü |
| Kasa | Gider, gün sonu, kasa farkı |
| Raporlar | Ciro, saatlik yoğunluk, ürün, kategori, ödeme, personel, tahmini kâr |
| Yönetim | 4 rol, PIN, işlem kayıtları, otomatik yedek, yedekten dönme, koyu tema |

## Bilinen sınırlar

- Fişler bilgi amaçlıdır. Yazar kasa, e-adisyon, Yemeksepeti/Getir bağlantısı yoktur.
- Veritabanı tek bilgisayarda çalışır. Aynı bilgisayarda ikinci monitör olur, ağdaki ikinci bilgisayar olmaz.

## Yapı

```
src/Restoran.Core    Modeller, SQLite erişimi, iş kuralları (DevExpress bilmez)
src/Restoran.UI      DevExpress ekranları
tests/               Çekirdek katmanın 18 testi
docs/                DevExpress açıklaması ve sunum notları
```

Veriler: `%LocalAppData%\RestoranOtomasyonu\restoran.db`
