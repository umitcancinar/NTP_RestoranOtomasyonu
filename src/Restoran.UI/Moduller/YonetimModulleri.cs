using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;

namespace Restoran.UI.Moduller
{
    internal class UrunModulu : Modul
    {
        private readonly GridView _tablo;
        private Urun Secili => _tablo.GetFocusedRow() as Urun;

        public UrunModulu()
        {
            _tablo = Arayuz.Tablo(this);
            var kategori = Arayuz.Kolon(_tablo, "KategoriAd", "Kategori");
            Arayuz.Kolon(_tablo, "Ad", "Ürün", null, 200);
            Arayuz.Kolon(_tablo, "Barkod", "Barkod");
            Arayuz.Kolon(_tablo, "Fiyat", "Fiyat", "n2");
            Arayuz.Kolon(_tablo, "Maliyet", "Reçete maliyeti", "n2");
            Arayuz.Kolon(_tablo, "Kar", "Brüt kâr", "n2");
            Arayuz.Kolon(_tablo, "Kdv", "KDV %", "0", 60);
            Arayuz.Kolon(_tablo, "MutfagaGider", "Mutfağa gider");
            Arayuz.Kolon(_tablo, "Aktif", "Satışta");
            kategori.GroupIndex = 0;
            _tablo.OptionsBehavior.AutoExpandAllGroups = true;
            _tablo.DoubleClick += (s, e) => Duzenle(Secili);
            Controls.Add(Arayuz.Serit(
                Arayuz.Dugme("Yeni ürün", "ekle", () => Duzenle(new Urun()), Arayuz.Mavi), Arayuz.Dugme("Düzenle", "duzenle", () => Duzenle(Secili)),
                Arayuz.Dugme("Satıştan kaldır", "sil", Sil), Arayuz.Dugme("Kategoriler", "urun", Kategoriler),
                Arayuz.Dugme("Excel'e aktar", "excel", () => Arayuz.ExcelAktar(_tablo, "Ürünler"))));
        }

        public override void Yenile() => _tablo.GridControl.DataSource = Uygulama.S.Urunler.Listele(true);

        private void Duzenle(Urun u)
        {
            if (u == null) return;
            using (var f = new KayitFormu(u.Id == 0 ? "Yeni ürün" : "Ürün düzenle", 560))
            {
                var ad = f.Metin("Ürün adı", u.Ad);
                var kat = f.Secim("Kategori", Uygulama.S.Urunler.Kategoriler(), u.KategoriId);
                var fiyat = f.Sayi("Fiyat (₺, KDV dahil)", u.Fiyat);
                var kdv = f.Sayi("KDV %", u.Kdv, "n0", 0, 100);
                var barkod = f.Metin("Barkod", u.Barkod);
                var mutfak = f.Onay("Mutfak ekranına düşsün", u.MutfagaGider);
                var aktif = f.Onay("Satışta", u.Aktif);

                // Reçete: satır eklenip düzenlenebilen GridControl, malzeme kolonu açılır liste.
                var recete = new BindingList<ReceteSatiri>(u.Id == 0 ? new List<ReceteSatiri>() : Uygulama.S.Urunler.Recete(u.Id));
                var malzemeler = Uygulama.S.Stok.Listele();
                var panel = f.Ekle("Reçete (1 porsiyon). Son satıra yazarak ekleyin, silmek için Delete.", new PanelControl(), 190);
                var v = Arayuz.Tablo(panel, false);
                var liste = new RepositoryItemLookUpEdit { DataSource = malzemeler, ValueMember = "Id", DisplayMember = "Ad", NullText = "" };
                liste.Columns.Add(new LookUpColumnInfo("Ad", "Malzeme"));
                liste.Columns.Add(new LookUpColumnInfo("Birim", "Birim"));
                v.GridControl.RepositoryItems.Add(liste);
                Arayuz.Kolon(v, "MalzemeId", "Malzeme", null, 230).ColumnEdit = liste;
                Arayuz.Kolon(v, "Miktar", "Miktar", "0.####", 90);
                var birimKol = Arayuz.Kolon(v, "Birim", "Birim", null, 70);
                birimKol.OptionsColumn.AllowEdit = false;
                birimKol.OptionsColumn.ReadOnly = true;
                v.CellValueChanged += (s, e) =>
                {
                    if (e.Column.FieldName != "MalzemeId") return;
                    var satir = v.GetRow(e.RowHandle) as ReceteSatiri;
                    if (satir != null) satir.Birim = malzemeler.FirstOrDefault(x => x.Id == satir.MalzemeId)?.Birim;
                    v.RefreshRow(e.RowHandle);
                };
                v.OptionsBehavior.Editable = true;
                v.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
                v.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) v.DeleteSelectedRows(); };
                v.GridControl.DataSource = recete;

                f.Ac(() =>
                {
                    v.CloseEditor();
                    v.UpdateCurrentRow();
                    u.Ad = ad.Text; u.KategoriId = KayitFormu.Id(kat); u.Fiyat = fiyat.Value; u.Kdv = (int)kdv.Value;
                    u.Barkod = barkod.Text; u.MutfagaGider = mutfak.Checked; u.Aktif = aktif.Checked;
                    Uygulama.S.Urunler.Kaydet(u, recete);
                });
            }
            Yenile();
        }

        private void Sil()
        {
            var u = Secili;
            if (u == null || !Arayuz.Sor(u.Ad + " satıştan kaldırılsın mı?")) return;
            Arayuz.Dene(() => Uygulama.S.Urunler.Sil(u.Id));
            Yenile();
        }

        private void Kategoriler()
        {
            using (var f = new XtraForm { Text = "Kategoriler", Size = new Size(620, 520), StartPosition = FormStartPosition.CenterParent })
            {
                var v = Arayuz.Tablo(f, false);
                Arayuz.Kolon(v, "Ad", "Kategori");
                Arayuz.Kolon(v, "Sira", "Sıra", "0", 60);
                Action yenile = () => v.GridControl.DataSource = Uygulama.S.Urunler.Kategoriler();
                v.RowCellStyle += (s, e) =>
                {
                    var k = v.GetRow(e.RowHandle) as Kategori;
                    if (k != null && e.Column.FieldName == "Ad") e.Appearance.ForeColor = ColorTranslator.FromHtml(k.Renk);
                };
                Action<Kategori> duzenle = k =>
                {
                    if (k == null) return;
                    using (var d = new KayitFormu("Kategori"))
                    {
                        var ad = d.Metin("Kategori adı", k.Ad);
                        var renk = d.Ekle("Renk", new ColorEdit { Color = ColorTranslator.FromHtml(k.Renk) });
                        var sira = d.Sayi("Sıra", k.Sira, "n0");
                        d.Ac(() =>
                        {
                            k.Ad = ad.Text; k.Sira = (int)sira.Value;
                            k.Renk = $"#{renk.Color.R:X2}{renk.Color.G:X2}{renk.Color.B:X2}";
                            Uygulama.S.Urunler.KategoriKaydet(k);
                        });
                    }
                    yenile();
                };
                v.DoubleClick += (s, e) => duzenle(v.GetFocusedRow() as Kategori);
                f.Controls.Add(Arayuz.Serit(Arayuz.Dugme("Yeni", "ekle", () => duzenle(new Kategori()), Arayuz.Mavi, 110),
                    Arayuz.Dugme("Düzenle", "duzenle", () => duzenle(v.GetFocusedRow() as Kategori), null, 120),
                    Arayuz.Dugme("Sil", "sil", () =>
                    {
                        var k = v.GetFocusedRow() as Kategori;
                        if (k != null && Arayuz.Sor(k.Ad + " silinsin mi?")) Arayuz.Dene(() => Uygulama.S.Urunler.KategoriSil(k.Id));
                        yenile();
                    }, null, 100)));
                yenile();
                f.ShowDialog(FindForm());
            }
            Yenile();
        }
    }

    internal class StokModulu : TarihliModul
    {
        private readonly GridView _malzeme, _hareket;
        private Malzeme Secili => _malzeme.GetFocusedRow() as Malzeme;

        public StokModulu()
        {
            var sekme = new XtraTabControl { Dock = DockStyle.Fill };
            var s1 = sekme.TabPages.Add("Malzemeler");
            var s2 = sekme.TabPages.Add("Stok hareketleri");
            Controls.Add(sekme);

            _malzeme = Arayuz.Tablo(s1);
            Arayuz.Kolon(_malzeme, "Ad", "Malzeme", null, 200);
            Arayuz.Kolon(_malzeme, "Miktar", "Stok", "#,0.###");
            Arayuz.Kolon(_malzeme, "Birim", "Birim", null, 60);
            Arayuz.Kolon(_malzeme, "KritikMiktar", "Kritik seviye", "#,0.###");
            Arayuz.Kolon(_malzeme, "BirimMaliyet", "Birim maliyet", "n2");
            Arayuz.Kolon(_malzeme, "StokDegeri", "Stok değeri", "n2", 100, true);
            // Kritik seviyeye inen satır kırmızı ve kalın yazılır.
            _malzeme.RowStyle += (s, e) =>
            {
                var m = _malzeme.GetRow(e.RowHandle) as Malzeme;
                if (m == null || !m.Kritik) return;
                e.Appearance.ForeColor = Arayuz.Kirmizi;
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            };
            _malzeme.DoubleClick += (s, e) => Duzenle(Secili);
            s1.Controls.Add(Arayuz.Serit(
                Arayuz.Dugme("Yeni malzeme", "ekle", () => Duzenle(new Malzeme()), Arayuz.Mavi), Arayuz.Dugme("Düzenle", "duzenle", () => Duzenle(Secili), null, 120),
                Arayuz.Dugme("Mal girişi", "stok", Giris, Arayuz.Yesil), Arayuz.Dugme("Fire", "sil", Fire, null, 100), Arayuz.Dugme("Sayım", "tamam", Sayim, null, 110),
                Arayuz.Dugme("Kaldır", "sil", Sil, null, 110), Arayuz.Dugme("Excel'e aktar", "excel", () => Arayuz.ExcelAktar(_malzeme, "Stok"))));

            _hareket = Arayuz.Tablo(s2);
            Arayuz.Kolon(_hareket, "Tarih", "Tarih", "dd.MM.yyyy HH:mm");
            Arayuz.Kolon(_hareket, "MalzemeAd", "Malzeme");
            Arayuz.Kolon(_hareket, "Tur", "Hareket");
            Arayuz.Kolon(_hareket, "Miktar", "Miktar", "#,0.####");
            Arayuz.Kolon(_hareket, "Birim", "Birim", null, 60);
            Arayuz.Kolon(_hareket, "Aciklama", "Açıklama");
            Arayuz.Kolon(_hareket, "PersonelAd", "Personel");
            s2.Controls.Add(TarihSeridi(7, Arayuz.Dugme("Excel'e aktar", "excel", () => Arayuz.ExcelAktar(_hareket, "Stok hareketleri"))));
        }

        public override void Yenile()
        {
            _malzeme.GridControl.DataSource = Uygulama.S.Stok.Listele();
            _hareket.GridControl.DataSource = Uygulama.S.Stok.Hareketler(Bas, Bit);
        }

        private void Duzenle(Malzeme m)
        {
            if (m == null) return;
            using (var f = new KayitFormu(m.Id == 0 ? "Yeni malzeme" : "Malzeme düzenle"))
            {
                var ad = f.Metin("Malzeme adı", m.Ad);
                var birim = new ComboBoxEdit { Text = m.Birim };
                birim.Properties.Items.AddRange(new object[] { "kg", "lt", "adet", "paket" });
                f.Ekle("Birim", birim);
                var kritik = f.Sayi("Kritik seviye", m.KritikMiktar, "n3");
                var maliyet = f.Sayi("Birim maliyet (₺)", m.BirimMaliyet);
                f.Ac(() =>
                {
                    m.Ad = ad.Text; m.Birim = birim.Text; m.KritikMiktar = kritik.Value; m.BirimMaliyet = maliyet.Value;
                    Uygulama.S.Stok.Kaydet(m);
                });
            }
            Yenile();
        }

        private void Giris()
        {
            var m = Secili;
            if (m == null) return;
            using (var f = new KayitFormu("Mal girişi - " + m.Ad))
            {
                var miktar = f.Sayi("Miktar (" + m.Birim + ")", 0, "n3");
                var fiyat = f.Sayi("Birim alış fiyatı (₺)", m.BirimMaliyet);
                var ac = f.Metin("Tedarikçi / fatura no", "");
                f.Ac(() => Uygulama.S.Stok.Giris(m.Id, miktar.Value, fiyat.Value, ac.Text));
            }
            Yenile();
        }

        private void Fire()
        {
            var m = Secili;
            if (m == null) return;
            using (var f = new KayitFormu("Fire - " + m.Ad))
            {
                var miktar = f.Sayi("Miktar (" + m.Birim + ")", 0, "n3");
                var ac = f.Metin("Neden", "");
                f.Ac(() => Uygulama.S.Stok.Fire(m.Id, miktar.Value, ac.Text));
            }
            Yenile();
        }

        private void Sayim()
        {
            var m = Secili;
            if (m == null) return;
            using (var f = new KayitFormu("Sayım - " + m.Ad))
            {
                var miktar = f.Sayi($"Rafta sayılan ({m.Birim}). Sistemde {m.Miktar:0.###}", Math.Max(0, m.Miktar), "n3");
                f.Ac(() => Uygulama.S.Stok.Sayim(m.Id, miktar.Value));
            }
            Yenile();
        }

        private void Sil()
        {
            var m = Secili;
            if (m == null || !Arayuz.Sor(m.Ad + " kaldırılsın mı?")) return;
            Arayuz.Dene(() => Uygulama.S.Stok.Sil(m.Id));
            Yenile();
        }
    }

    internal class PersonelModulu : TarihliModul
    {
        private readonly GridView _tablo, _log;

        public PersonelModulu()
        {
            var sekme = new XtraTabControl { Dock = DockStyle.Fill };
            var s1 = sekme.TabPages.Add("Personel");
            var s2 = sekme.TabPages.Add("İşlem kayıtları");
            Controls.Add(sekme);
            _tablo = Arayuz.Tablo(s1);
            Arayuz.Kolon(_tablo, "Ad", "Ad");
            Arayuz.Kolon(_tablo, "Rol", "Görev");
            Arayuz.Kolon(_tablo, "Aktif", "Çalışıyor");
            _tablo.DoubleClick += (s, e) => Duzenle(_tablo.GetFocusedRow() as Personel);
            s1.Controls.Add(Arayuz.Serit(Arayuz.Dugme("Yeni personel", "ekle", () => Duzenle(new Personel { Rol = Rol.Garson }), Arayuz.Mavi),
                Arayuz.Dugme("Düzenle", "duzenle", () => Duzenle(_tablo.GetFocusedRow() as Personel))));
            _log = Arayuz.Tablo(s2);
            Arayuz.Kolon(_log, "Tarih", "Tarih", "dd.MM.yyyy HH:mm");
            Arayuz.Kolon(_log, "PersonelAd", "Personel");
            Arayuz.Kolon(_log, "Islem", "İşlem");
            Arayuz.Kolon(_log, "Detay", "Ayrıntı", null, 300);
            s2.Controls.Add(TarihSeridi(7));
        }

        public override void Yenile()
        {
            _tablo.GridControl.DataSource = Uygulama.S.Personeller.Listele(true);
            _log.GridControl.DataSource = Uygulama.S.Raporlar.Loglar(Bas, Bit);
        }

        private void Duzenle(Personel p)
        {
            if (p == null) return;
            using (var f = new KayitFormu(p.Id == 0 ? "Yeni personel" : "Personel düzenle"))
            {
                var ad = f.Metin("Ad soyad", p.Ad);
                var rol = f.Secim("Görev", Arayuz.Secenekler<Rol>(), (int)p.Rol);
                var pin = f.Pin(p.Id == 0 ? "PIN (4-8 rakam)" : "Yeni PIN (değişmeyecekse boş bırakın)");
                var aktif = f.Onay("Çalışıyor", p.Aktif);
                f.Ac(() =>
                {
                    p.Ad = ad.Text; p.Rol = (Rol)KayitFormu.Id(rol); p.Aktif = aktif.Checked;
                    Uygulama.S.Personeller.Kaydet(p, pin.Text);
                });
            }
            Yenile();
        }
    }

    internal class AyarlarModulu : Modul
    {
        private readonly GridView _masalar;
        private readonly TextEdit _ad = new TextEdit { Width = 320 }, _adres = new TextEdit { Width = 320 }, _telefon = new TextEdit { Width = 320 }, _not = new TextEdit { Width = 320 };
        private readonly CheckEdit _koyu = new CheckEdit { Text = "Koyu tema", Width = 320 }, _mutfakFisi = new CheckEdit { Text = "Siparişte mutfak fişi de aç", Width = 320 };

        public AyarlarModulu()
        {
            var sekme = new XtraTabControl { Dock = DockStyle.Fill };
            var s1 = sekme.TabPages.Add("İşletme");
            var s2 = sekme.TabPages.Add("Salon ve masalar");
            var s3 = sekme.TabPages.Add("Yedekleme");
            Controls.Add(sekme);

            var p = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(20) };
            p.Controls.AddRange(new Control[] { Arayuz.Etiket("İşletme adı"), _ad, Arayuz.Etiket("Adres"), _adres, Arayuz.Etiket("Telefon"), _telefon,
                Arayuz.Etiket("Fişin altındaki not"), _not, _koyu, _mutfakFisi, Arayuz.Dugme("Kaydet", "tamam", Kaydet, Arayuz.Mavi) });
            s1.Controls.Add(p);

            _masalar = Arayuz.Tablo(s2);
            Arayuz.Kolon(_masalar, "SalonAd", "Salon").GroupIndex = 0;
            Arayuz.Kolon(_masalar, "Ad", "Masa");
            Arayuz.Kolon(_masalar, "Kapasite", "Kişi", "0", 60);
            _masalar.OptionsBehavior.AutoExpandAllGroups = true;
            _masalar.DoubleClick += (s, e) => MasaDuzenle(_masalar.GetFocusedRow() as Masa);
            s2.Controls.Add(Arayuz.Serit(Arayuz.Dugme("Yeni salon", "ekle", YeniSalon), Arayuz.Dugme("Yeni masa", "ekle", () => MasaDuzenle(new Masa()), Arayuz.Mavi),
                Arayuz.Dugme("Düzenle", "duzenle", () => MasaDuzenle(_masalar.GetFocusedRow() as Masa)), Arayuz.Dugme("Masayı kaldır", "sil", MasaSil)));

            var y = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(20) };
            y.Controls.AddRange(new Control[]
            {
                Arayuz.Etiket("Program her gün ilk açılışta otomatik yedek alır, son 14 günü saklar."), Arayuz.Etiket(Uygulama.YedekKlasoru, 9),
                Arayuz.Dugme("Şimdi yedekle", "stok", Yedekle, Arayuz.Mavi, 220), Arayuz.Dugme("Yedekten geri dön", "yenile", GeriDon, null, 220)
            });
            s3.Controls.Add(y);
        }

        public override void Yenile()
        {
            var a = Uygulama.S.Ayarlar;
            _ad.Text = a.Oku(AyarServisi.IsletmeAdi);
            _adres.Text = a.Oku(AyarServisi.Adres);
            _telefon.Text = a.Oku(AyarServisi.Telefon);
            _not.Text = a.Oku(AyarServisi.FisNotu);
            _koyu.Checked = a.Oku(AyarServisi.KoyuTema) == "1";
            _mutfakFisi.Checked = a.Oku(AyarServisi.MutfakFisi) == "1";
            MasalariYenile();
        }

        private void MasalariYenile() => _masalar.GridControl.DataSource = Uygulama.S.Masalar.Listele();

        private void Kaydet()
        {
            if (!Arayuz.Dene(() =>
            {
                var a = Uygulama.S.Ayarlar;
                a.Yaz(AyarServisi.IsletmeAdi, _ad.Text.Trim());
                a.Yaz(AyarServisi.Adres, _adres.Text.Trim());
                a.Yaz(AyarServisi.Telefon, _telefon.Text.Trim());
                a.Yaz(AyarServisi.FisNotu, _not.Text.Trim());
                a.Yaz(AyarServisi.KoyuTema, _koyu.Checked ? "1" : "0");
                a.Yaz(AyarServisi.MutfakFisi, _mutfakFisi.Checked ? "1" : "0");
            })) return;
            Program.TemaUygula(_koyu.Checked);
            Arayuz.Bilgi("Ayarlar kaydedildi.");
        }

        private void YeniSalon()
        {
            var ad = KayitFormu.MetinSor("Yeni salon", "Salon adı");
            if (ad != null && Arayuz.Dene(() => Uygulama.S.Masalar.SalonKaydet(new Salon { Ad = ad, Sira = Uygulama.S.Masalar.Salonlar().Count })))
                MasalariYenile();
        }

        private void MasaDuzenle(Masa m)
        {
            if (m == null) return;
            using (var f = new KayitFormu("Masa"))
            {
                var salon = f.Secim("Salon", Uygulama.S.Masalar.Salonlar(), m.SalonId);
                var ad = f.Metin("Masa adı", m.Ad);
                var k = f.Sayi("Kaç kişilik", m.Kapasite, "n0", 1, 50);
                f.Ac(() => { m.SalonId = KayitFormu.Id(salon); m.Ad = ad.Text; m.Kapasite = (int)k.Value; Uygulama.S.Masalar.Kaydet(m); });
            }
            MasalariYenile();
        }

        private void MasaSil()
        {
            var m = _masalar.GetFocusedRow() as Masa;
            if (m == null || !Arayuz.Sor(m.Ad + " kaldırılsın mı?")) return;
            Arayuz.Dene(() => Uygulama.S.Masalar.Sil(m.Id));
            MasalariYenile();
        }

        private void Yedekle()
        {
            using (var d = new SaveFileDialog { Filter = "Restoran yedeği|*.db", FileName = "restoran-yedek-" + DateTime.Now.ToString("yyyy-MM-dd-HHmm") + ".db" })
                if (d.ShowDialog() == DialogResult.OK)
                {
                    if (string.Equals(Path.GetFullPath(d.FileName), Uygulama.VeriDosyasi, StringComparison.OrdinalIgnoreCase))
                    { Arayuz.Bilgi("Çalışan veritabanının üstüne yedek alınamaz."); return; }
                    try
                    {
                        Uygulama.S.Ayarlar.Yedekle(d.FileName);
                        Arayuz.Bilgi("Yedek alındı.");
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                    {
                        XtraMessageBox.Show("Yedek alınamadı: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
        }

        private void GeriDon()
        {
            using (var d = new OpenFileDialog { Filter = "Restoran yedeği|*.db", InitialDirectory = Uygulama.YedekKlasoru })
            {
                if (d.ShowDialog() != DialogResult.OK) return;
                if (!Arayuz.Sor("Şu anki veriler seçilen yedekle değiştirilecek. Mevcut hali de ayrıca yedeklenir. Devam edilsin mi?")) return;
                var ana = FindForm() as Restoran.UI.Formlar.AnaForm;
                ana?.ZamanlayiciDurdur();
                if (Arayuz.Dene(() => Uygulama.YedektenDon(d.FileName))) Application.Restart();
                else ana?.ZamanlayiciBaslat();
            }
        }
    }
}
