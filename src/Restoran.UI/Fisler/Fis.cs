using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Restoran.Core.Modeller;
using Restoran.Core.Servisler;
using Restoran.UI.Araclar;

namespace Restoran.UI.Fisler
{
    public class FisSatiri
    {
        public string Sol { get; set; }
        public string Sag { get; set; }
    }

    /// <summary>
    /// 80 mm fiş yazıcısı için DevExpress XtraReport. Bantlar: ReportHeader (işletme bilgisi),
    /// Detail (her satır için bir kez basılır), ReportFooter (toplamlar).
    /// </summary>
    internal class Fis : XtraReport
    {
        private const float En = 295f;   // 1/100 inç; 80 mm kâğıdın basılabilir alanı

        private Fis(string baslik, IEnumerable<string> ust, List<FisSatiri> satirlar, IEnumerable<FisSatiri> alt, string sonNot)
        {
            PaperKind = DXPaperKind.Custom;
            PageWidth = 315;
            Margins = new DXMargins(10f, 10f, 10f, 10f);
            RollPaper = true;             // Kâğıt boyu içerik kadar uzar
            DataSource = satirlar;

            var bas = new ReportHeaderBand();
            var y = 0f;
            y = Satir(bas, y, baslik, TextAlignment.MiddleCenter, 13f, true);
            foreach (var u in ust) y = Satir(bas, y, u, TextAlignment.MiddleCenter, 9f, false);
            y = Cizgi(bas, y);
            bas.HeightF = y;

            var detay = new DetailBand { HeightF = 20f };
            var sol = Yazi(0, 0, En - 80f, 9.5f, false, TextAlignment.TopLeft);
            var sag = Yazi(En - 80f, 0, 80f, 9.5f, false, TextAlignment.TopRight);
            // Bağlama ifadesi: her satırda listedeki nesnenin alanı yazılır.
            sol.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Sol]"));
            sag.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Sag]"));
            sol.Multiline = true;
            detay.Controls.AddRange(new XRControl[] { sol, sag });

            var son = new ReportFooterBand();
            y = Cizgi(son, 0);
            foreach (var a in alt)
            {
                var kalin = a.Sol == "TOPLAM";
                var punto = kalin ? 12f : 9.5f;
                var l1 = Yazi(0, y, En - 120f, punto, kalin, TextAlignment.MiddleLeft);
                var l2 = Yazi(En - 120f, y, 120f, punto, kalin, TextAlignment.MiddleRight);
                l1.Text = a.Sol;
                l2.Text = a.Sag;
                son.Controls.AddRange(new XRControl[] { l1, l2 });
                y += 21f;
            }
            if (!string.IsNullOrWhiteSpace(sonNot)) y = Satir(son, y + 6f, sonNot, TextAlignment.MiddleCenter, 9f, false);
            son.HeightF = y;

            Bands.AddRange(new Band[] { new TopMarginBand { HeightF = 10f }, bas, detay, son, new BottomMarginBand { HeightF = 10f } });
        }

        private static XRLabel Yazi(float x, float y, float en, float punto, bool kalin, TextAlignment hiza) => new XRLabel
        {
            LocationF = new PointF(x, y),
            SizeF = new SizeF(en, 20f),
            Font = new DXFont("Segoe UI", punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            TextAlignment = hiza,
            CanGrow = true
        };

        private static float Satir(Band b, float y, string yazi, TextAlignment hiza, float punto, bool kalin)
        {
            if (string.IsNullOrWhiteSpace(yazi)) return y;
            var l = Yazi(0, y, En, punto, kalin, hiza);
            l.Text = yazi;
            b.Controls.Add(l);
            return y + punto * 2.1f;
        }

        private static float Cizgi(Band b, float y)
        {
            b.Controls.Add(new XRLine { LocationF = new PointF(0, y), SizeF = new SizeF(En, 8f) });
            return y + 10f;
        }

        private void Goster()
        {
            using (var arac = new ReportPrintTool(this)) arac.ShowPreviewDialog();
        }

        // ---- Hazır fişler ----

        private static FisSatiri S(string sol, string sag) => new FisSatiri { Sol = sol, Sag = sag };
        private static FisSatiri S(string sol, decimal tutar) => S(sol, tutar.ToString("n2"));

        public static void Adisyon(int adisyonId)
        {
            var s = Uygulama.S;
            var a = s.Adisyonlar.Getir(adisyonId);
            var satirlar = s.Adisyonlar.Kalemler(adisyonId).Where(k => k.Durum != KalemDurum.Iptal)
                .Select(k => S($"{k.Adet:0.##} x {k.UrunAd}", k.Ikram ? "İkram" : k.Tutar.ToString("n2"))).ToList();
            var alt = new List<FisSatiri>();
            if (a.Indirim > 0)
            {
                alt.Add(S("Ara toplam", a.AraToplam));
                alt.Add(S("İndirim", -a.Indirim));
            }
            alt.Add(S("TOPLAM", a.Toplam));
            alt.AddRange(s.Adisyonlar.Odemeler(adisyonId).Select(o => S(Arayuz.Yazi(o.Tur), o.Tutar)));
            if (a.Odenen > 0 && a.Kalan > 0) alt.Add(S("Kalan", a.Kalan));

            var ust = new List<string>
            {
                s.Ayarlar.Oku(AyarServisi.Adres), s.Ayarlar.Oku(AyarServisi.Telefon),
                $"Adisyon #{a.Id}  {a.Baslik}", $"{a.Acilis:dd.MM.yyyy HH:mm}  {a.PersonelAd}"
            };
            if (a.Tur != AdisyonTuru.Masa) ust.AddRange(new[] { a.MusteriAd, a.MusteriTelefon, a.MusteriAdres });
            new Fis(s.Ayarlar.Oku(AyarServisi.IsletmeAdi, "Restoran"), ust, satirlar, alt,
                (s.Ayarlar.Oku(AyarServisi.FisNotu) + Environment.NewLine + "Mali değeri yoktur").Trim()).Goster();
        }

        public static void Mutfak(Adisyon a, List<AdisyonKalem> yeniler)
        {
            var satirlar = yeniler.Select(k => S($"{k.Adet:0.##} x {k.UrunAd}" +
                (k.Notu == null ? "" : Environment.NewLine + "   >> " + k.Notu), "")).ToList();
            new Fis("MUTFAK", new[] { a.Baslik, $"#{a.Id}  {DateTime.Now:HH:mm}  {a.PersonelAd}" }, satirlar, new FisSatiri[0], a.Notu).Goster();
        }

        public static void GunSonu(GunSonu g)
        {
            var satirlar = new List<FisSatiri>
            {
                S("Nakit satış", g.Nakit), S("Kart satış", g.Kart), S("Yemek kartı", g.YemekKarti), S("Veresiye", g.Veresiye),
                S("Açılış nakdi", g.AcilisNakit), S("Veresiye tahsilatı (nakit)", g.TahsilatNakit), S("Nakit gider", -g.GiderNakit)
            };
            var alt = new[] { S("TOPLAM", g.ToplamSatis), S("Kasada olması gereken", g.BeklenenNakit), S("Sayılan nakit", g.SayilanNakit), S("Fark", g.Fark) };
            new Fis("GÜN SONU", new[] { Uygulama.S.Ayarlar.Oku(AyarServisi.IsletmeAdi), $"{g.Baslangic:dd.MM.yyyy HH:mm} - {g.Bitis:dd.MM.yyyy HH:mm}", g.PersonelAd },
                satirlar, alt, "Mali değeri yoktur").Goster();
        }
    }
}
