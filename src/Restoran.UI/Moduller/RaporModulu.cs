using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using Restoran.Core.Modeller;
using Restoran.UI.Araclar;

namespace Restoran.UI.Moduller
{
    /// <summary>Yönetici paneli: özet kartlar, DevExpress ChartControl grafikleri ve satış tabloları.</summary>
    internal class RaporModulu : TarihliModul
    {
        private readonly TableLayoutPanel _kartlar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 104, ColumnCount = 5, RowCount = 1, Padding = new Padding(6) };
        private readonly LabelControl[] _degerler = new LabelControl[5];
        private readonly ChartControl _gunluk, _saatlik, _odeme, _kategori;
        private readonly GridView _urun, _personel;

        public RaporModulu()
        {
            var sekme = new XtraTabControl { Dock = DockStyle.Fill };
            var s1 = sekme.TabPages.Add("Grafikler");
            var s2 = sekme.TabPages.Add("Ürün satışları");
            var s3 = sekme.TabPages.Add("Personel satışları");
            Controls.Add(sekme);

            var izgara = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            for (var i = 0; i < 2; i++)
            {
                izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, i == 0 ? 62 : 38));
                izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            }
            _gunluk = Grafik("Günlük ciro (₺)", ViewType.Bar);
            _odeme = Grafik("Ödeme türleri", ViewType.Doughnut);
            _saatlik = Grafik("Saatlere göre ciro (₺)", ViewType.Bar);
            _kategori = Grafik("Kategoriler", ViewType.Doughnut);
            izgara.Controls.Add(_gunluk, 0, 0);
            izgara.Controls.Add(_odeme, 1, 0);
            izgara.Controls.Add(_saatlik, 0, 1);
            izgara.Controls.Add(_kategori, 1, 1);
            s1.Controls.Add(izgara);

            _urun = SatisTablosu(s2, "Ürün", "Adet");
            _personel = SatisTablosu(s3, "Personel", "Adisyon");

            var adlar = new[] { "Ciro", "Adisyon", "Ortalama hesap", "Malzeme + gider", "Tahmini kâr" };
            for (var i = 0; i < adlar.Length; i++)
            {
                _kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
                var k = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(6) };
                var ad = Arayuz.Etiket(adlar[i], 9.5f);
                ad.Location = new Point(14, 12);
                _degerler[i] = Arayuz.Etiket("", 17, true);
                _degerler[i].Location = new Point(14, 36);
                k.Controls.Add(ad);
                k.Controls.Add(_degerler[i]);
                _kartlar.Controls.Add(k, i, 0);
            }
            Controls.Add(_kartlar);
            Controls.Add(TarihSeridi(6,
                Arayuz.Dugme("Ürünleri aktar", "excel", () => Arayuz.ExcelAktar(_urun, "Ürün satışları"), null, 160),
                Arayuz.Dugme("Grafiği yazdır", "yazdir", () => _gunluk.ShowPrintPreview(), null, 160)));
        }

        private static GridView SatisTablosu(Control sahip, string ad, string adet)
        {
            var v = Arayuz.Tablo(sahip);
            Arayuz.Kolon(v, "Ad", ad, null, 260);
            Arayuz.Kolon(v, "Adet", adet, "#,0.##");
            Arayuz.Kolon(v, "Tutar", "Tutar", "n2", 120, true);
            return v;
        }

        private static ChartControl Grafik(string baslik, ViewType tip)
        {
            var c = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(6) };
            var seri = new Series(baslik, tip) { ArgumentScaleType = ScaleType.Qualitative, ArgumentDataMember = "Ad", LabelsVisibility = DefaultBoolean.True };
            seri.ValueDataMembers.AddRange(new[] { "Tutar" });
            if (tip == ViewType.Bar)
            {
                seri.Label.TextPattern = "{V:#,0}";
                seri.View.Color = Arayuz.Mavi;
                c.Legend.Visibility = DefaultBoolean.False;
            }
            else
            {
                seri.Label.TextPattern = "{VP:P0}";
                seri.LegendTextPattern = "{A}: {V:n2} ₺";
                c.Legend.Visibility = DefaultBoolean.True;
            }
            c.Series.Add(seri);
            var t = new ChartTitle { Text = baslik };
            t.DXFont = new DevExpress.Drawing.DXFont("Segoe UI", 11f);
            c.Titles.Add(t);
            return c;
        }

        public override void Yenile()
        {
            var r = Uygulama.S.Raporlar;
            var o = r.Ozet(Bas, Bit);
            _degerler[0].Text = $"{o.Ciro:n2} ₺";
            _degerler[1].Text = o.AdisyonSayisi.ToString();
            _degerler[2].Text = $"{o.Ortalama:n2} ₺";
            _degerler[3].Text = $"{o.MalzemeMaliyeti + o.Gider:n2} ₺";
            _degerler[4].Text = $"{o.TahminiKar:n2} ₺";

            _gunluk.Series[0].DataSource = r.GunlukCiro(Bas, Bit)
                .Select(x => new RaporSatiri { Ad = x.Ad.Substring(8, 2) + "." + x.Ad.Substring(5, 2), Tutar = x.Tutar }).ToList();
            _saatlik.Series[0].DataSource = r.SaatlikYogunluk(Bas, Bit);
            _odeme.Series[0].DataSource = r.OdemeDagilimi(Bas, Bit);
            _kategori.Series[0].DataSource = r.KategoriSatis(Bas, Bit);
            _urun.GridControl.DataSource = r.UrunSatis(Bas, Bit);
            _personel.GridControl.DataSource = r.PersonelSatis(Bas, Bit);
        }
    }
}
