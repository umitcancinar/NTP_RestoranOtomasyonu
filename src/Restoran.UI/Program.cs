using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Restoran.UI.Araclar;
using Restoran.UI.Formlar;

namespace Restoran.UI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var tr = new System.Globalization.CultureInfo("tr-TR");
            Thread.CurrentThread.CurrentCulture = tr;
            Thread.CurrentThread.CurrentUICulture = tr;
            WindowsFormsSettings.DefaultFont = new System.Drawing.Font("Segoe UI", 10f);

            // Beklenmeyen hatalar program kapanmadan dosyaya yazılır.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => BeklenmeyenHata(e.Exception);

            try
            {
                Uygulama.Baslat();
                TemaUygula(Uygulama.S.Ayarlar.Oku(Core.Servisler.AyarServisi.KoyuTema) == "1");

                if (Uygulama.S.Personeller.HicYok())
                    using (var f = new IlkKurulumFormu())
                        if (f.ShowDialog() != DialogResult.OK) return;

                Uygulama.GunlukYedek();

                while (true)
                {
                    using (var giris = new GirisFormu())
                        if (giris.ShowDialog() != DialogResult.OK) return;
                    using (var ana = new AnaForm())
                    {
                        Application.Run(ana);
                        if (!ana.OturumKapatildi) return;
                    }
                    Uygulama.S.Personeller.Cikis();
                }
            }
            catch (Exception h) { BeklenmeyenHata(h); }
        }

        public static void TemaUygula(bool koyu) =>
            UserLookAndFeel.Default.SetSkinStyle("WXI", koyu ? "Darkness" : "Default");

        private static void BeklenmeyenHata(Exception h)
        {
            try { File.AppendAllText(Path.Combine(Uygulama.Klasor, "hata.log"), DateTime.Now + Environment.NewLine + h + Environment.NewLine + Environment.NewLine); }
            catch (IOException) { }
            XtraMessageBox.Show("Beklenmeyen bir hata oluştu. Ayrıntılar hata.log dosyasına yazıldı." + Environment.NewLine + Environment.NewLine + h.Message,
                "Restoran Otomasyonu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
