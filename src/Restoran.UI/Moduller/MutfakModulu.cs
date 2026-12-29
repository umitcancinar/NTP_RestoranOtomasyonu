using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Restoran.Core.Modeller;
using Restoran.UI.Araclar;

namespace Restoran.UI.Moduller
{
    /// <summary>Mutfak ekranı (KDS). Karoya dokununca sipariş bir sonraki aşamaya geçer, bekledikçe rengi değişir.</summary>
    internal class MutfakModulu : Modul
    {
        private readonly TileControl _karolar = Karo.Kontrol(140);
        private string _sonHal;
        public override bool Canli => true;

        public MutfakModulu()
        {
            _karolar.ItemClick += (s, e) =>
            {
                Arayuz.Dene(() => Uygulama.S.Mutfak.Ilerlet((int)e.Item.Tag));
                Yenile();
            };
            Controls.Add(_karolar);
            Controls.Add(Arayuz.Serit(
                Arayuz.Dugme("Ayrı pencerede aç", "mutfak", AyriPencere, null, 190),
                Arayuz.Etiket("Karoya dokunun: Bekliyor > Hazırlanıyor > Hazır > Servis edildi.   Yeşil 10 dk altı, turuncu 10-20 dk, kırmızı 20 dk üstü.")));
        }

        public override void Yenile()
        {
            var liste = Uygulama.S.Mutfak.Bekleyenler();
            var hal = string.Join("|", liste.Select(k => k.Id + "-" + (int)k.Durum + "-" + k.Yer + Dakika(k)));
            if (hal == _sonHal) return;
            _sonHal = hal;
            _karolar.BeginUpdate();
            _karolar.Groups.Clear();
            foreach (var d in new[] { KalemDurum.Bekliyor, KalemDurum.Hazirlaniyor, KalemDurum.Hazir })
            {
                var satirlar = liste.Where(k => k.Durum == d).ToList();
                var g = new TileGroup { Text = (d == KalemDurum.Bekliyor ? "Bekliyor" : Arayuz.Yazi(d)) + " (" + satirlar.Count + ")" };
                foreach (var k in satirlar)
                    g.Items.Add(Karo.Oge(k.Id, Renk(Dakika(k)), $"{k.Adet:0.##} x {k.UrunAd}", k.Notu,
                        $"{k.Yer}  #{k.AdisyonId}  {Dakika(k)} dk  {k.PersonelAd}", true));
                _karolar.Groups.Add(g);
            }
            _karolar.EndUpdate();
        }

        private static int Dakika(MutfakKalemi k) => Math.Max(0, (int)(DateTime.Now - k.Gonderme).TotalMinutes);
        private static Color Renk(int dk) => dk < 10 ? Arayuz.Yesil : dk < 20 ? Arayuz.Turuncu : Arayuz.Kirmizi;

        /// <summary>Mutfaktaki ikinci monitör için.</summary>
        private void AyriPencere()
        {
            var m = new MutfakModulu { Dock = DockStyle.Fill };
            var f = new XtraForm { Text = "Mutfak ekranı", Size = new Size(1100, 750) };
            var z = new Timer { Interval = 3000 };
            z.Tick += (s, e) => m.Yenile();
            f.Controls.Add(m);
            f.FormClosed += (s, e) => z.Dispose();
            m.Yenile();
            z.Start();
            f.Show(FindForm());
        }
    }
}
