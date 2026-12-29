namespace Restoran.Core.Veri
{
    /// <summary>
    /// Tablo tanımları. Yeni sürümde tablo değişirse diziye yeni bir eleman eklenir;
    /// müşterideki eski veritabanı ilk açılışta kendiliğinden güncellenir.
    /// </summary>
    internal static class Sema
    {
        public static readonly string[] Surumler = { V1 };

        private const string V1 = @"
CREATE TABLE ayar (anahtar TEXT PRIMARY KEY, deger TEXT);

CREATE TABLE personel (
  id INTEGER PRIMARY KEY, ad TEXT NOT NULL UNIQUE, rol INTEGER NOT NULL,
  pin_ozet TEXT NOT NULL, pin_tuz TEXT NOT NULL, aktif INTEGER NOT NULL DEFAULT 1);

CREATE TABLE salon (id INTEGER PRIMARY KEY, ad TEXT NOT NULL UNIQUE, sira INTEGER NOT NULL DEFAULT 0);

CREATE TABLE masa (
  id INTEGER PRIMARY KEY, salon_id INTEGER NOT NULL REFERENCES salon(id),
  ad TEXT NOT NULL, kapasite INTEGER NOT NULL DEFAULT 4, aktif INTEGER NOT NULL DEFAULT 1);

CREATE TABLE kategori (
  id INTEGER PRIMARY KEY, ad TEXT NOT NULL, renk TEXT NOT NULL,
  sira INTEGER NOT NULL DEFAULT 0, aktif INTEGER NOT NULL DEFAULT 1);

CREATE TABLE urun (
  id INTEGER PRIMARY KEY, kategori_id INTEGER NOT NULL REFERENCES kategori(id),
  ad TEXT NOT NULL, barkod TEXT, fiyat INTEGER NOT NULL CHECK (fiyat >= 0),
  kdv INTEGER NOT NULL DEFAULT 10, mutfaga_gider INTEGER NOT NULL DEFAULT 1,
  aktif INTEGER NOT NULL DEFAULT 1);

CREATE TABLE malzeme (
  id INTEGER PRIMARY KEY, ad TEXT NOT NULL, birim TEXT NOT NULL,
  miktar REAL NOT NULL DEFAULT 0, kritik_miktar REAL NOT NULL DEFAULT 0,
  birim_maliyet INTEGER NOT NULL DEFAULT 0, aktif INTEGER NOT NULL DEFAULT 1);

CREATE TABLE recete (
  urun_id INTEGER NOT NULL REFERENCES urun(id), malzeme_id INTEGER NOT NULL REFERENCES malzeme(id),
  miktar REAL NOT NULL CHECK (miktar > 0), PRIMARY KEY (urun_id, malzeme_id));

CREATE TABLE musteri (
  id INTEGER PRIMARY KEY, ad TEXT NOT NULL, telefon TEXT, adres TEXT, notu TEXT,
  aktif INTEGER NOT NULL DEFAULT 1);

CREATE TABLE adisyon (
  id INTEGER PRIMARY KEY AUTOINCREMENT, tur INTEGER NOT NULL, durum INTEGER NOT NULL DEFAULT 1,
  masa_id INTEGER REFERENCES masa(id), musteri_id INTEGER REFERENCES musteri(id),
  kurye TEXT, paket_durum INTEGER, indirim_yuzde INTEGER NOT NULL DEFAULT 0,
  indirim_tutar INTEGER NOT NULL DEFAULT 0, notu TEXT, iptal_nedeni TEXT,
  acilis TEXT NOT NULL, kapanis TEXT, personel_id INTEGER NOT NULL REFERENCES personel(id));
-- Bir masada aynı anda tek açık adisyon olabilir; kuralı veritabanı da korur.
CREATE UNIQUE INDEX ix_adisyon_acik_masa ON adisyon(masa_id) WHERE durum = 1 AND masa_id IS NOT NULL;
CREATE INDEX ix_adisyon_kapanis ON adisyon(kapanis);

CREATE TABLE adisyon_kalem (
  id INTEGER PRIMARY KEY AUTOINCREMENT, adisyon_id INTEGER NOT NULL REFERENCES adisyon(id),
  urun_id INTEGER NOT NULL REFERENCES urun(id), urun_ad TEXT NOT NULL,
  birim_fiyat INTEGER NOT NULL, kdv INTEGER NOT NULL, adet REAL NOT NULL CHECK (adet > 0),
  notu TEXT, durum INTEGER NOT NULL DEFAULT 0, ikram INTEGER NOT NULL DEFAULT 0,
  iptal_nedeni TEXT, eklenme TEXT NOT NULL, gonderme TEXT, hazir TEXT,
  personel_id INTEGER NOT NULL REFERENCES personel(id));
CREATE INDEX ix_kalem_adisyon ON adisyon_kalem(adisyon_id);
CREATE INDEX ix_kalem_durum ON adisyon_kalem(durum);

CREATE TABLE odeme (
  id INTEGER PRIMARY KEY, adisyon_id INTEGER NOT NULL REFERENCES adisyon(id),
  tur INTEGER NOT NULL, tutar INTEGER NOT NULL CHECK (tutar > 0),
  tarih TEXT NOT NULL, personel_id INTEGER NOT NULL REFERENCES personel(id));
CREATE INDEX ix_odeme_tarih ON odeme(tarih);
CREATE INDEX ix_odeme_adisyon ON odeme(adisyon_id);

CREATE TABLE cari_hareket (
  id INTEGER PRIMARY KEY, musteri_id INTEGER NOT NULL REFERENCES musteri(id),
  tutar INTEGER NOT NULL, odeme_turu INTEGER, adisyon_id INTEGER REFERENCES adisyon(id),
  aciklama TEXT, tarih TEXT NOT NULL, personel_id INTEGER NOT NULL REFERENCES personel(id));
CREATE INDEX ix_cari_musteri ON cari_hareket(musteri_id);

CREATE TABLE stok_hareket (
  id INTEGER PRIMARY KEY, malzeme_id INTEGER NOT NULL REFERENCES malzeme(id),
  tur INTEGER NOT NULL, miktar REAL NOT NULL, birim_maliyet INTEGER NOT NULL DEFAULT 0,
  aciklama TEXT, kalem_id INTEGER REFERENCES adisyon_kalem(id),
  tarih TEXT NOT NULL, personel_id INTEGER NOT NULL REFERENCES personel(id));
CREATE INDEX ix_stok_tarih ON stok_hareket(tarih);
CREATE INDEX ix_stok_kalem ON stok_hareket(kalem_id);

CREATE TABLE gider (
  id INTEGER PRIMARY KEY, kategori TEXT NOT NULL, aciklama TEXT, tutar INTEGER NOT NULL CHECK (tutar > 0),
  odeme_turu INTEGER NOT NULL, tarih TEXT NOT NULL, personel_id INTEGER NOT NULL REFERENCES personel(id));

CREATE TABLE rezervasyon (
  id INTEGER PRIMARY KEY, musteri_ad TEXT NOT NULL, telefon TEXT,
  masa_id INTEGER NOT NULL REFERENCES masa(id), tarih TEXT NOT NULL,
  kisi INTEGER NOT NULL, notu TEXT, durum INTEGER NOT NULL DEFAULT 1);

CREATE TABLE gun_sonu (
  id INTEGER PRIMARY KEY, baslangic TEXT NOT NULL, bitis TEXT NOT NULL,
  acilis_nakit INTEGER NOT NULL, nakit INTEGER NOT NULL, kart INTEGER NOT NULL,
  yemek_karti INTEGER NOT NULL, veresiye INTEGER NOT NULL, tahsilat_nakit INTEGER NOT NULL,
  gider_nakit INTEGER NOT NULL, sayilan_nakit INTEGER NOT NULL,
  personel_id INTEGER NOT NULL REFERENCES personel(id));

CREATE TABLE islem_log (
  id INTEGER PRIMARY KEY, tarih TEXT NOT NULL, personel_id INTEGER, islem TEXT NOT NULL, detay TEXT);

-- Satır tutarı: iptal ve ikram para etmez.
CREATE VIEW v_kalem AS
SELECT k.*, CASE WHEN k.durum = 9 OR k.ikram = 1 THEN 0
       ELSE CAST(ROUND(k.adet * k.birim_fiyat) AS INTEGER) END AS tutar
FROM adisyon_kalem k;

-- Toplam hiçbir yerde ayrıca saklanmaz, her zaman satırlardan hesaplanır.
CREATE VIEW v_adisyon AS
SELECT h.*, h.ara_toplam - h.indirim AS toplam FROM (
  SELECT x.*, MIN(x.ara_toplam,
      CAST(ROUND(x.ara_toplam * x.indirim_yuzde / 100.0) AS INTEGER) + x.indirim_tutar) AS indirim
  FROM (
    SELECT a.*, m.ad AS masa_ad, mu.ad AS musteri_ad, mu.telefon AS musteri_telefon,
      mu.adres AS musteri_adres, p.ad AS personel_ad,
      COALESCE((SELECT SUM(tutar) FROM v_kalem k WHERE k.adisyon_id = a.id), 0) AS ara_toplam,
      COALESCE((SELECT SUM(tutar) FROM odeme o WHERE o.adisyon_id = a.id), 0) AS odenen
    FROM adisyon a
    LEFT JOIN masa m ON m.id = a.masa_id
    LEFT JOIN musteri mu ON mu.id = a.musteri_id
    JOIN personel p ON p.id = a.personel_id) x) h;
";
    }
}
