using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Restoran.Core.Modeller;
using Restoran.UI.Araclar;
using Restoran.UI.Formlar;

namespace Restoran.UI.Moduller
{
    /// <summary>Masa planı: DevExpress TileControl. Her salon bir TileGroup, her masa bir TileItem.</summary>
    internal class MasalarModulu : Modul
    {
        private readonly TileControl _plan = Karo.Kontrol(150);
        private readonly LabelControl _ozet = Arayuz.Etiket("", 11, true);
        private string _sonHal;

        public override bool Canli => true;

        public MasalarModulu()
        {
            _plan.ItemClick += (s, e) => Ac((int)e.Item.Tag);
            Controls.Add(_plan);
            Controls.Add(Arayuz.Serit(_ozet, Rozet("Boş", Arayuz.Gri), Rozet("Dolu", Arayuz.Mavi),
                Rozet("Servis bekliyor", Arayuz.Turuncu), Rozet("Rezerve", Arayuz.Mor)));
        }

        private static LabelControl Rozet(string yazi, Color renk)
        {
            var l = Arayuz.Etiket("  " + yazi + "  ", 9);
            l.Appearance.BackColor = renk;
            l.Appearance.ForeColor = Color.White;
            l.Appearance.Options.UseBackColor = true;
            l.Appearance.Options.UseForeColor = true;
            return l;
        }

        private static Color Renk(MasaDurumu m) =>
            m.HazirSayisi > 0 ? Arayuz.Turuncu : m.Dolu ? Arayuz.Mavi : m.Rezervasyon.HasValue ? Arayuz.Mor : Arayuz.Gri;

        public override void Yenile()
        {
            var masalar = Uygulama.S.Masalar.Durumlar();
            // Değişiklik yoksa karolar yeniden çizilmez; ekran titremez, kaydırma yeri kaybolmaz.
            var hal = string.Join("|", masalar.Select(m => m.Id + m.Ad + m.AdisyonId + m.Toplam + m.Odenen + m.HazirSayisi + m.Rezervasyon + Sure(m)));
            if (hal == _sonHal) return;
            _sonHal = hal;

            _ozet.Text = $"{masalar.Count(m => m.Dolu)} / {masalar.Count} masa dolu    Açık hesap: {masalar.Sum(m => m.Toplam - m.Odenen):n2} ₺    ";
            _plan.BeginUpdate();
            _plan.Groups.Clear();
            foreach (var salon in masalar.GroupBy(m => m.SalonAd))
            {
                var g = new TileGroup { Text = salon.Key };
                foreach (var m in salon)
                    g.Items.Add(Karo.Oge(m.Id, Renk(m), m.Ad,
                        m.Dolu ? $"{m.Toplam - m.Odenen:n2} ₺" : "",
                        m.Dolu ? $"{Sure(m)}  {m.PersonelAd}" : m.Rezervasyon.HasValue ? $"Rezerve {m.Rezervasyon:HH:mm}" : $"{m.Kapasite} kişilik"));
                _plan.Groups.Add(g);
            }
            _plan.EndUpdate();
        }

        private static string Sure(MasaDurumu m)
        {
            if (!m.Dolu) return "";
            var t = DateTime.Now - m.Acilis.Value;
            return t.TotalHours >= 1 ? $"{(int)t.TotalHours} sa {t.Minutes} dk" : $"{Math.Max(0, t.Minutes)} dk";
        }

        private void Ac(int masaId)
        {
            var id = 0;
            if (!Arayuz.Dene(() => id = Uygulama.S.Adisyonlar.MasaAc(masaId))) return;
            SiparisFormu.Goster(FindForm(), id);
            Yenile();
        }
    }
}
