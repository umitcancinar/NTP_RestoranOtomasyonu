using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;

namespace Restoran.UI.Araclar
{
    /// <summary>
    /// Ekle/düzenle pencerelerinin ortak hali. Alanlar DevExpress LayoutControl'e dizilir;
    /// hizalama ve boşlukları o ayarlar, piksel hesabı yapılmaz.
    /// </summary>
    internal class KayitFormu : XtraForm
    {
        private readonly LayoutControl _yerlesim = new LayoutControl { Dock = DockStyle.Fill };
        private int _yukseklik = 90;

        public KayitFormu(string baslik, int genislik = 460)
        {
            Text = baslik;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            Width = genislik;
            _yerlesim.Root.GroupBordersVisible = false;
            Controls.Add(_yerlesim);
        }

        public T Ekle<T>(string etiket, T kontrol, int yukseklik = 32) where T : Control
        {
            var satir = _yerlesim.Root.AddItem(etiket ?? "", kontrol);
            satir.TextLocation = Locations.Top;
            satir.TextVisible = etiket != null;
            satir.SizeConstraintsType = SizeConstraintsType.Custom;
            var toplam = yukseklik + (etiket != null ? 28 : 8);
            satir.MinSize = new Size(100, toplam);
            satir.MaxSize = new Size(0, toplam);
            _yukseklik += toplam + 2;
            return kontrol;
        }

        public TextEdit Metin(string etiket, string deger) => Ekle(etiket, new TextEdit { Text = deger ?? "" });

        public TextEdit Pin(string etiket)
        {
            var t = Metin(etiket, "");
            t.Properties.UseSystemPasswordChar = true;
            t.Properties.MaxLength = 8;
            return t;
        }

        public MemoEdit UzunMetin(string etiket, string deger) => Ekle(etiket, new MemoEdit { Text = deger ?? "" }, 70);

        public SpinEdit Sayi(string etiket, decimal deger, string bicim = "n2", decimal enAz = 0, decimal enCok = 9999999)
        {
            var s = new SpinEdit();
            s.Properties.IsFloatValue = bicim != "n0";
            s.Properties.EditMask = bicim;
            s.Properties.MinValue = enAz;
            s.Properties.MaxValue = enCok;
            s.Value = deger;
            return Ekle(etiket, s);
        }

        public DateEdit Tarih(string etiket, DateTime deger)
        {
            var d = new DateEdit { DateTime = deger };
            d.Properties.CalendarTimeEditing = DefaultBoolean.True;
            d.Properties.EditMask = "dd.MM.yyyy HH:mm";
            d.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            d.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            return Ekle(etiket, d);
        }

        public CheckEdit Onay(string yazi, bool deger) => Ekle((string)null, new CheckEdit { Text = yazi, Checked = deger });

        /// <summary>Id ve Ad alanı olan bir listeden seçim.</summary>
        public LookUpEdit Secim(string etiket, IEnumerable liste, int? seciliId)
        {
            var l = new LookUpEdit();
            l.Properties.DataSource = liste;
            l.Properties.ValueMember = "Id";
            l.Properties.DisplayMember = "Ad";
            l.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Ad"));
            l.Properties.ShowHeader = false;
            l.Properties.ShowFooter = false;
            l.Properties.NullText = "Seçin";
            l.EditValue = seciliId.HasValue && seciliId.Value > 0 ? (object)seciliId.Value : null;
            return Ekle(etiket, l);
        }

        public static int Id(LookUpEdit l) => l.EditValue == null || l.EditValue is DBNull ? 0 : Convert.ToInt32(l.EditValue);

        /// <summary>Pencereyi açar. Kaydetme kuralı bozarsa uyarı gösterir ve pencere açık kalır.</summary>
        public bool Ac(Action kaydet, string dugme = "Kaydet")
        {
            var tamam = Arayuz.Dugme(dugme, "tamam", () => { if (Arayuz.Dene(kaydet)) DialogResult = DialogResult.OK; }, Arayuz.Mavi);
            var vazgec = Arayuz.Dugme("Vazgeç", null, () => DialogResult = DialogResult.Cancel, null, 110);
            var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 6, 8, 6) };
            alt.Controls.Add(tamam);
            alt.Controls.Add(vazgec);
            Controls.Add(alt);
            AcceptButton = tamam;
            CancelButton = vazgec;
            Height = _yukseklik + 70;
            return ShowDialog() == DialogResult.OK;
        }

        /// <summary>Tek satırlık metin sorar. Vazgeçilirse null döner.</summary>
        public static string MetinSor(string baslik, string etiket, string deger = "")
        {
            using (var f = new KayitFormu(baslik))
            {
                var m = f.Metin(etiket, deger);
                return f.Ac(() => { }, "Tamam") ? m.Text : null;
            }
        }
    }
}
