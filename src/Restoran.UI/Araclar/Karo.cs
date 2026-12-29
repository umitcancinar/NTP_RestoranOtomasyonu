using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Restoran.UI.Araclar
{
    /// <summary>DevExpress TileControl karolarını tek biçimde üretir.</summary>
    internal static class Karo
    {
        public static TileControl Kontrol(int boyut)
        {
            var t = new TileControl
            {
                Dock = DockStyle.Fill,
                ItemSize = boyut,
                IndentBetweenItems = 10,
                AllowDrag = false,
                ShowGroupText = true,
                Orientation = Orientation.Vertical,
                ScrollMode = TileControlScrollMode.ScrollBar,
                VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top,
                HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Near,
                Padding = new Padding(14)
            };
            return t;
        }

        /// <summary>Üstte başlık, ortada büyük bilgi, altta küçük bilgi olan karo.</summary>
        public static TileItem Oge(object etiket, Color renk, string ust, string orta, string alt, bool genis = false)
        {
            var k = new TileItem { Tag = etiket, ItemSize = genis ? TileItemSize.Wide : TileItemSize.Medium };
            k.AppearanceItem.Normal.BackColor = renk;
            k.AppearanceItem.Normal.BorderColor = renk;
            k.AppearanceItem.Normal.ForeColor = Color.White;
            k.AppearanceItem.Normal.Options.UseBackColor = true;
            k.AppearanceItem.Normal.Options.UseBorderColor = true;
            k.AppearanceItem.Normal.Options.UseForeColor = true;
            Yazi(k, ust, TileItemContentAlignment.TopLeft, 12f, FontStyle.Bold);
            Yazi(k, orta, TileItemContentAlignment.MiddleLeft, 14f, FontStyle.Regular);
            Yazi(k, alt, TileItemContentAlignment.BottomLeft, 9f, FontStyle.Regular);
            return k;
        }

        private static void Yazi(TileItem k, string yazi, TileItemContentAlignment yer, float punto, FontStyle stil)
        {
            if (string.IsNullOrEmpty(yazi)) return;
            var e = new TileItemElement { Text = yazi, TextAlignment = yer };
            e.Appearance.Normal.Font = new Font("Segoe UI", punto, stil);
            e.Appearance.Normal.Options.UseFont = true;
            k.Elements.Add(e);
        }
    }
}
