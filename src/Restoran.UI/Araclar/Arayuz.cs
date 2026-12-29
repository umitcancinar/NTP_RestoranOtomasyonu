using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;

namespace Restoran.UI.Araclar
{
    /// <summary>Bütün ekranlarda aynı görünümü sağlayan ortak yardımcılar.</summary>
    internal static class Arayuz
    {
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        public static readonly Color Yesil = Color.FromArgb(21, 128, 61);
        public static readonly Color Turuncu = Color.FromArgb(194, 65, 12);
        public static readonly Color Kirmizi = Color.FromArgb(185, 28, 28);
        public static readonly Color Mor = Color.FromArgb(109, 40, 217);
        public static readonly Color Gri = Color.FromArgb(100, 116, 139);

        /// <summary>İşi çalıştırır; iş kuralı ihlalini kullanıcıya düzgün bir uyarı olarak gösterir.</summary>
        public static bool Dene(Action is_)
        {
            try { is_(); return true; }
            catch (IsKuraliHatasi h)
            {
                XtraMessageBox.Show(h.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        public static bool Sor(string soru) =>
            XtraMessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static void Bilgi(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static SimpleButton Dugme(string yazi, string ikon, Action tikla, Color? renk = null, int genislik = 150, int yukseklik = 42)
        {
            var d = new SimpleButton { Text = yazi, Size = new Size(genislik, yukseklik), Margin = new Padding(4) };
            if (ikon != null)
            {
                d.ImageOptions.SvgImage = Ikonlar.Al(ikon, renk.HasValue ? "#FFFFFF" : "#64748B");
                d.ImageOptions.SvgImageSize = new Size(20, 20);
            }
            if (renk.HasValue)
            {
                d.Appearance.BackColor = renk.Value;
                d.Appearance.ForeColor = Color.White;
                d.Appearance.Options.UseBackColor = true;
                d.Appearance.Options.UseForeColor = true;
            }
            d.Click += (s, e) => tikla();
            return d;
        }

        public static LabelControl Etiket(string yazi, float punto = 10, bool kalin = false)
        {
            var l = new LabelControl { Text = yazi, Margin = new Padding(6, 12, 6, 4) };
            l.Appearance.Font = new Font("Segoe UI", punto, kalin ? FontStyle.Bold : FontStyle.Regular);
            l.Appearance.Options.UseFont = true;
            return l;
        }

        /// <summary>Sayfanın üstündeki düğme şeridi.</summary>
        public static FlowLayoutPanel Serit(params Control[] icerik)
        {
            var p = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6), WrapContents = true };
            p.Controls.AddRange(icerik);
            return p;
        }

        public static GridView Tablo(Control sahip, bool arama = true)
        {
            var g = new GridControl { Dock = DockStyle.Fill };
            var v = new GridView(g);
            g.MainView = v;
            v.OptionsBehavior.Editable = false;
            v.OptionsBehavior.AutoPopulateColumns = false;
            v.OptionsView.ShowGroupPanel = false;
            v.OptionsView.ShowIndicator = false;
            v.OptionsView.EnableAppearanceEvenRow = true;
            v.OptionsDetail.EnableMasterViewMode = false;
            v.OptionsSelection.EnableAppearanceFocusedCell = false;
            v.OptionsFind.AlwaysVisible = arama;
            v.OptionsFind.FindNullPrompt = "Ara...";
            v.RowHeight = 34;
            v.CustomColumnDisplayText += (s, e) =>
            {
                if (e.Value is Enum) e.DisplayText = Yazi((Enum)e.Value);
                else if (e.Value is bool) e.DisplayText = (bool)e.Value ? "Evet" : "Hayır";
            };
            sahip.Controls.Add(g);
            g.BringToFront();
            return v;
        }

        public static GridColumn Kolon(GridView v, string alan, string baslik, string bicim = null, int genislik = 0, bool topla = false)
        {
            var k = v.Columns.AddVisible(alan, baslik);
            if (bicim != null)
            {
                k.DisplayFormat.FormatType = bicim.Contains("MM") || bicim.Contains("HH") ? FormatType.DateTime : FormatType.Numeric;
                k.DisplayFormat.FormatString = bicim;
            }
            if (genislik > 0) k.Width = genislik;
            if (topla)
            {
                v.OptionsView.ShowFooter = true;
                k.Summary.Add(SummaryItemType.Sum, alan, "{0:n2}");
            }
            return k;
        }

        public static void ExcelAktar(GridView v, string ad)
        {
            using (var d = new SaveFileDialog { Filter = "Excel dosyası|*.xlsx", FileName = ad + " " + DateTime.Now.ToString("yyyy-MM-dd") + ".xlsx" })
                if (d.ShowDialog() == DialogResult.OK)
                {
                    v.GridControl.ExportToXlsx(d.FileName);
                    Bilgi("Excel dosyası kaydedildi.");
                }
        }

        private static readonly Dictionary<Enum, string> Yazilar = new Dictionary<Enum, string>
        {
            { Rol.Yonetici, "Yönetici" }, { Rol.Kasiyer, "Kasiyer" }, { Rol.Garson, "Garson" }, { Rol.Mutfak, "Mutfak" },
            { AdisyonTuru.Masa, "Masa" }, { AdisyonTuru.GelAl, "Gel-al" }, { AdisyonTuru.Paket, "Paket servis" },
            { AdisyonDurum.Acik, "Açık" }, { AdisyonDurum.Kapali, "Kapandı" }, { AdisyonDurum.Iptal, "İptal" },
            { PaketDurum.Hazirlaniyor, "Hazırlanıyor" }, { PaketDurum.Yolda, "Yolda" }, { PaketDurum.TeslimEdildi, "Teslim edildi" },
            { KalemDurum.Yeni, "Yeni" }, { KalemDurum.Bekliyor, "Mutfakta" }, { KalemDurum.Hazirlaniyor, "Hazırlanıyor" },
            { KalemDurum.Hazir, "Hazır" }, { KalemDurum.ServisEdildi, "Servis edildi" }, { KalemDurum.Iptal, "İptal" },
            { OdemeTuru.Nakit, "Nakit" }, { OdemeTuru.Kart, "Kart" }, { OdemeTuru.YemekKarti, "Yemek kartı" }, { OdemeTuru.Veresiye, "Veresiye" },
            { StokHareketTuru.Giris, "Giriş" }, { StokHareketTuru.Satis, "Satış" }, { StokHareketTuru.Fire, "Fire" },
            { StokHareketTuru.Sayim, "Sayım farkı" }, { StokHareketTuru.Iade, "İptal iadesi" },
            { RezervasyonDurum.Bekliyor, "Bekliyor" }, { RezervasyonDurum.Geldi, "Geldi" }, { RezervasyonDurum.Gelmedi, "Gelmedi" }, { RezervasyonDurum.Iptal, "İptal" }
        };

        public static string Yazi(Enum e) => Yazilar.TryGetValue(e, out var y) ? y : e.ToString();

        /// <summary>Enum değerlerini açılır listede Türkçe adlarıyla gösterir.</summary>
        public static List<Secenek> Secenekler<T>(Func<T, bool> filtre = null) where T : struct
        {
            var liste = new List<Secenek>();
            foreach (T d in Enum.GetValues(typeof(T)))
                if (filtre == null || filtre(d)) liste.Add(new Secenek { Id = Convert.ToInt32(d), Ad = Yazi((Enum)(object)d) });
            return liste;
        }
    }

    public class Secenek
    {
        public int Id { get; set; }
        public string Ad { get; set; }
    }
}
