using System.Collections.Generic;
using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace Restoran.UI.Araclar
{
    /// <summary>Kod içinde çizilmiş, her çözünürlükte net kalan SVG ikonlar.</summary>
    internal static class Ikonlar
    {
        private static readonly Dictionary<string, string> Cizimler = new Dictionary<string, string>
        {
            { "masa", "<path d='M3 8h18M5 8v11M19 8v11M8 8V5h8v3'/>" },
            { "paket", "<path d='M3 7l9-4 9 4v10l-9 4-9-4zM3 7l9 4 9-4M12 11v10'/>" },
            { "mutfak", "<path d='M6 14v6h12v-6M6 14a4 4 0 0 1 0-8 6 6 0 0 1 12 0 4 4 0 0 1 0 8z'/>" },
            { "takvim", "<path d='M4 6h16v14H4zM4 10h16M8 3v5M16 3v5'/>" },
            { "fis", "<path d='M6 3h12v18l-3-2-3 2-3-2-3 2zM9 8h6M9 12h6'/>" },
            { "urun", "<path d='M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM13 13h7v7h-7z'/>" },
            { "stok", "<path d='M3 9l9-5 9 5v11H3zM8 20v-7h8v7'/>" },
            { "musteri", "<path d='M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM4 21a8 8 0 0 1 16 0'/>" },
            { "gider", "<path d='M3 7h18v11H3zM3 11h18M7 15h4'/>" },
            { "rapor", "<path d='M4 20V4M4 20h16M8 16v-4M12 16V8M16 16v-6'/>" },
            { "kasa", "<path d='M4 10h16v10H4zM7 10V4h10v6M10 15h4'/>" },
            { "personel", "<path d='M9 11a3 3 0 1 0 0-6 3 3 0 0 0 0 6zM3 20a6 6 0 0 1 12 0M16 5a3 3 0 0 1 0 6M18 14a6 6 0 0 1 3 6'/>" },
            { "ayar", "<path d='M4 7h10M18 7h2M4 17h2M10 17h10M16 5v4M8 15v4'/>" },
            { "ekle", "<path d='M12 5v14M5 12h14'/>" },
            { "duzenle", "<path d='M4 20l1-5L16 4l4 4L9 19z'/>" },
            { "sil", "<path d='M5 7h14M9 7V4h6v3M7 7l1 13h8l1-13'/>" },
            { "gonder", "<path d='M4 12l16-8-6 16-3-7z'/>" },
            { "yazdir", "<path d='M7 9V3h10v6M4 9h16v8H4zM7 14h10v7H7z'/>" },
            { "excel", "<path d='M5 3h14v18H5zM9 9l6 6M15 9l-6 6'/>" },
            { "yenile", "<path d='M20 12a8 8 0 1 1-2-5M20 3v5h-5'/>" },
            { "tamam", "<path d='M5 13l5 5L20 6'/>" },
            { "cikis", "<path d='M10 4H4v16h6M9 12h12M17 8l4 4-4 4'/>" },
            { "tasi", "<path d='M4 8h14M14 4l4 4-4 4M20 16H6M10 12l-4 4 4 4'/>" },
            { "indirim", "<path d='M19 5L5 19M7 9a2 2 0 1 0 0-4 2 2 0 0 0 0 4zM17 19a2 2 0 1 0 0-4 2 2 0 0 0 0 4z'/>" },
            { "hediye", "<path d='M4 10h16v10H4zM3 7h18v3H3zM12 7v13M12 7c-5 0-5-4-2-4 2 0 2 4 2 4s0-4 2-4c3 0 3 4-2 4'/>" },
            { "not", "<path d='M5 4h14v12l-4 4H5zM9 9h6M9 13h4'/>" }
        };

        private static readonly Dictionary<string, SvgImage> Onbellek = new Dictionary<string, SvgImage>();

        public static SvgImage Al(string ad, string renk = "#64748B")
        {
            SvgImage r;
            if (Onbellek.TryGetValue(ad + renk, out r)) return r;
            var svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24'><g fill='none' stroke='" + renk +
                      "' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>" + Cizimler[ad] + "</g></svg>";
            using (var m = new MemoryStream(Encoding.UTF8.GetBytes(svg)))
                r = SvgImage.FromStream(m);
            return Onbellek[ad + renk] = r;
        }
    }
}
