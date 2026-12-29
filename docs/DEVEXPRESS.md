# DevExpress ile ne yaptık?

DevExpress, Windows Forms'un hazır kontrollerinin yerine geçen gelişmiş bir kontrol kütüphanesidir.
Projede yalnızca **görünümden** sorumludur. Hesap, stok ve yetki kuralları `Restoran.Core` içindedir ve DevExpress'i hiç bilmez.

| Kontrol | Nerede | Ne işe yarıyor | Kodda |
|---|---|---|---|
| `FluentDesignForm` | Ana pencere | Modern pencere çerçevesi | `Formlar/AnaForm.cs` |
| `AccordionControl` | Sol menü | Gruplu, daralabilen menü | `AnaForm.Oge()` |
| `TileControl` | Masalar, ürünler, mutfak | Dokunmatik karolar | `Araclar/Karo.cs` |
| `GridControl` + `GridView` | Bütün listeler | Arama, sıralama, gruplama, toplam, Excel | `Arayuz.Tablo()` |
| `RepositoryItemLookUpEdit` | Ürün reçetesi | Tablo hücresinde açılır liste | `UrunModulu.Duzenle()` |
| `LayoutControl` | Ekle/düzenle pencereleri | Etiket ve kutuları kendisi hizalar | `Araclar/KayitFormu.cs` |
| `LookUpEdit`, `SpinEdit`, `DateEdit` | Formlar | Listeden seçme, sayı, tarih | `KayitFormu.cs` |
| `ChartControl` | Raporlar | Çubuk ve halka grafik | `Moduller/RaporModulu.cs` |
| `XtraReport` | Fiş, mutfak fişi, gün sonu | 80 mm fiş tasarımı ve önizleme | `Fisler/Fis.cs` |
| `XtraTabControl`, `SplitContainerControl` | Stok, sipariş | Sekme ve ikiye bölme | ilgili modül |
| `AlertControl` | Ana pencere | "Sipariş hazır" bildirimi | `AnaForm.Tazele()` |
| `UserLookAndFeel` | Bütün program | WXI teması, açık/koyu | `Program.TemaUygula()` |

## Bilmen gereken 5 fikir

**1. Grid ile View ayrıdır.** `GridControl` veriyi tutar, `GridView` nasıl görüneceğini belirler.

```csharp
v.GridControl.DataSource = liste;          // veri
v.Columns.AddVisible("Fiyat", "Fiyat");    // Urun.Fiyat özelliğini gösteren kolon
```

**2. Veri bağlama.** Hücreler tek tek doldurulmaz. Liste verilir, kolon adı nesnenin özelliğiyle eşleşir.

**3. Olayla biçim verme.** Kritik stok satırını kırmızı yapan şey `RowStyle` olayıdır. Grid her satırı çizmeden önce bize sorar.

**4. Repository.** Hücrenin içindeki düzenleyiciyi tarif eder. Reçetedeki malzeme kolonu ekranda adı gösterir, arkada `Id` saklar (`DisplayMember` / `ValueMember`).

**5. Rapor bantları.** `ReportHeader` bir kez, `Detail` her ürün için bir kez, `ReportFooter` sonda bir kez basılır.

## Standart Windows Forms ile fark

`DataGridView` ile arama kutusu, gruplama, alt toplam ve Excel çıktısını elle yazmak gerekirdi. `GridView`'da bunlar birer ayar satırıdır.

## Form Designer yapısı

Ana formlar (`GirisFormu`, `OdemeFormu`, `SiparisFormu`, `AnaForm`) Visual Studio Form Designer uyumlu olarak `*.cs` ve `*.Designer.cs` parçalarına ayrılmıştır. Tasarım zamanında veritabanı çağrısı yapılmaması için `LicenseManager.UsageMode == LicenseUsageMode.Designtime` kontrolü kullanılır.
