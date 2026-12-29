namespace Restoran.UI.Formlar
{
    partial class OdemeFormu
    {
        private System.ComponentModel.IContainer components = null;

        private DevExpress.XtraEditors.LabelControl lblKalan;
        private DevExpress.XtraEditors.LabelControl lblTutar;
        private DevExpress.XtraEditors.LabelControl lblVerilen;
        private DevExpress.XtraEditors.LabelControl lblKisi;
        private DevExpress.XtraEditors.LabelControl lblParaUstu;
        private DevExpress.XtraEditors.SpinEdit spnTutar;
        private DevExpress.XtraEditors.SpinEdit spnVerilen;
        private DevExpress.XtraEditors.SpinEdit spnKisi;
        private DevExpress.XtraEditors.SimpleButton btnNakit;
        private DevExpress.XtraEditors.SimpleButton btnKart;
        private DevExpress.XtraEditors.SimpleButton btnYemekKarti;
        private DevExpress.XtraEditors.SimpleButton btnVeresiye;
        private DevExpress.XtraEditors.PanelControl pnlOdemeler;
        private DevExpress.XtraGrid.GridControl grdOdemeler;
        private DevExpress.XtraGrid.Views.Grid.GridView viewOdemeler;
        private DevExpress.XtraEditors.SimpleButton btnGeriAl;
        private DevExpress.XtraEditors.SimpleButton btnMusteri;
        private DevExpress.XtraEditors.SimpleButton btnYazdir;
        private DevExpress.XtraEditors.SimpleButton btnKapat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblKalan = new DevExpress.XtraEditors.LabelControl();
            this.lblTutar = new DevExpress.XtraEditors.LabelControl();
            this.lblVerilen = new DevExpress.XtraEditors.LabelControl();
            this.lblKisi = new DevExpress.XtraEditors.LabelControl();
            this.lblParaUstu = new DevExpress.XtraEditors.LabelControl();
            this.spnTutar = new DevExpress.XtraEditors.SpinEdit();
            this.spnVerilen = new DevExpress.XtraEditors.SpinEdit();
            this.spnKisi = new DevExpress.XtraEditors.SpinEdit();
            this.btnNakit = new DevExpress.XtraEditors.SimpleButton();
            this.btnKart = new DevExpress.XtraEditors.SimpleButton();
            this.btnYemekKarti = new DevExpress.XtraEditors.SimpleButton();
            this.btnVeresiye = new DevExpress.XtraEditors.SimpleButton();
            this.pnlOdemeler = new DevExpress.XtraEditors.PanelControl();
            this.grdOdemeler = new DevExpress.XtraGrid.GridControl();
            this.viewOdemeler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnGeriAl = new DevExpress.XtraEditors.SimpleButton();
            this.btnMusteri = new DevExpress.XtraEditors.SimpleButton();
            this.btnYazdir = new DevExpress.XtraEditors.SimpleButton();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.spnTutar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnVerilen.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnKisi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOdemeler)).BeginInit();
            this.pnlOdemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdOdemeler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewOdemeler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblKalan
            // 
            this.lblKalan.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKalan.Appearance.Options.UseFont = true;
            this.lblKalan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblKalan.Location = new System.Drawing.Point(24, 14);
            this.lblKalan.Name = "lblKalan";
            this.lblKalan.Size = new System.Drawing.Size(570, 44);
            this.lblKalan.TabIndex = 0;
            this.lblKalan.Text = "Kalan: 0,00 ₺";
            // 
            // lblTutar / spnTutar
            // 
            this.lblTutar.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTutar.Appearance.Options.UseFont = true;
            this.lblTutar.Location = new System.Drawing.Point(24, 70);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Text = "Alınacak tutar";
            this.spnTutar.Location = new System.Drawing.Point(24, 96);
            this.spnTutar.Name = "spnTutar";
            this.spnTutar.Properties.EditMask = "n2";
            this.spnTutar.Properties.IsFloatValue = true;
            this.spnTutar.Properties.MaxValue = 9999999;
            this.spnTutar.Size = new System.Drawing.Size(178, 36);
            this.spnTutar.TabIndex = 1;
            // 
            // lblVerilen / spnVerilen
            // 
            this.lblVerilen.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVerilen.Appearance.Options.UseFont = true;
            this.lblVerilen.Location = new System.Drawing.Point(220, 70);
            this.lblVerilen.Name = "lblVerilen";
            this.lblVerilen.Text = "Verilen nakit";
            this.spnVerilen.Location = new System.Drawing.Point(220, 96);
            this.spnVerilen.Name = "spnVerilen";
            this.spnVerilen.Properties.EditMask = "n2";
            this.spnVerilen.Properties.IsFloatValue = true;
            this.spnVerilen.Properties.MaxValue = 9999999;
            this.spnVerilen.Size = new System.Drawing.Size(178, 36);
            this.spnVerilen.TabIndex = 2;
            // 
            // lblKisi / spnKisi
            // 
            this.lblKisi.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKisi.Appearance.Options.UseFont = true;
            this.lblKisi.Location = new System.Drawing.Point(416, 70);
            this.lblKisi.Name = "lblKisi";
            this.lblKisi.Text = "Kişiye böl";
            this.spnKisi.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnKisi.Location = new System.Drawing.Point(416, 96);
            this.spnKisi.Name = "spnKisi";
            this.spnKisi.Properties.EditMask = "n0";
            this.spnKisi.Properties.IsFloatValue = false;
            this.spnKisi.Properties.MaxValue = 50;
            this.spnKisi.Properties.MinValue = 1;
            this.spnKisi.Size = new System.Drawing.Size(178, 36);
            this.spnKisi.TabIndex = 3;
            // 
            // lblParaUstu
            // 
            this.lblParaUstu.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblParaUstu.Appearance.Options.UseFont = true;
            this.lblParaUstu.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblParaUstu.Location = new System.Drawing.Point(24, 142);
            this.lblParaUstu.Name = "lblParaUstu";
            this.lblParaUstu.Size = new System.Drawing.Size(570, 30);
            this.lblParaUstu.TabIndex = 4;
            // 
            // Ödeme düğmeleri
            // 
            this.btnNakit.Appearance.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnNakit.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnNakit.Appearance.Options.UseBackColor = true;
            this.btnNakit.Appearance.Options.UseForeColor = true;
            this.btnNakit.Location = new System.Drawing.Point(24, 184);
            this.btnNakit.Name = "btnNakit";
            this.btnNakit.Size = new System.Drawing.Size(135, 70);
            this.btnNakit.TabIndex = 5;
            this.btnNakit.Text = "Nakit";

            this.btnKart.Appearance.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnKart.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnKart.Appearance.Options.UseBackColor = true;
            this.btnKart.Appearance.Options.UseForeColor = true;
            this.btnKart.Location = new System.Drawing.Point(169, 184);
            this.btnKart.Name = "btnKart";
            this.btnKart.Size = new System.Drawing.Size(135, 70);
            this.btnKart.TabIndex = 6;
            this.btnKart.Text = "Kart";

            this.btnYemekKarti.Appearance.BackColor = System.Drawing.Color.FromArgb(109, 40, 217);
            this.btnYemekKarti.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnYemekKarti.Appearance.Options.UseBackColor = true;
            this.btnYemekKarti.Appearance.Options.UseForeColor = true;
            this.btnYemekKarti.Location = new System.Drawing.Point(314, 184);
            this.btnYemekKarti.Name = "btnYemekKarti";
            this.btnYemekKarti.Size = new System.Drawing.Size(135, 70);
            this.btnYemekKarti.TabIndex = 7;
            this.btnYemekKarti.Text = "Yemek kartı";

            this.btnVeresiye.Appearance.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this.btnVeresiye.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnVeresiye.Appearance.Options.UseBackColor = true;
            this.btnVeresiye.Appearance.Options.UseForeColor = true;
            this.btnVeresiye.Location = new System.Drawing.Point(459, 184);
            this.btnVeresiye.Name = "btnVeresiye";
            this.btnVeresiye.Size = new System.Drawing.Size(135, 70);
            this.btnVeresiye.TabIndex = 8;
            this.btnVeresiye.Text = "Veresiye";
            // 
            // pnlOdemeler / grdOdemeler
            // 
            this.pnlOdemeler.Controls.Add(this.grdOdemeler);
            this.pnlOdemeler.Location = new System.Drawing.Point(24, 274);
            this.pnlOdemeler.Name = "pnlOdemeler";
            this.pnlOdemeler.Size = new System.Drawing.Size(570, 260);
            this.pnlOdemeler.TabIndex = 9;
            this.grdOdemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdOdemeler.MainView = this.viewOdemeler;
            this.grdOdemeler.Name = "grdOdemeler";
            this.grdOdemeler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewOdemeler });
            this.viewOdemeler.GridControl = this.grdOdemeler;
            this.viewOdemeler.Name = "viewOdemeler";
            this.viewOdemeler.OptionsBehavior.AutoPopulateColumns = false;
            this.viewOdemeler.OptionsBehavior.Editable = false;
            this.viewOdemeler.OptionsDetail.EnableMasterViewMode = false;
            this.viewOdemeler.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewOdemeler.OptionsView.EnableAppearanceEvenRow = true;
            this.viewOdemeler.OptionsView.ShowGroupPanel = false;
            this.viewOdemeler.OptionsView.ShowIndicator = false;
            this.viewOdemeler.RowHeight = 34;
            // 
            // Alt düğmeler
            // 
            this.btnGeriAl.Location = new System.Drawing.Point(24, 552);
            this.btnGeriAl.Name = "btnGeriAl";
            this.btnGeriAl.Size = new System.Drawing.Size(180, 44);
            this.btnGeriAl.TabIndex = 10;
            this.btnGeriAl.Text = "Ödemeyi geri al";

            this.btnMusteri.Location = new System.Drawing.Point(214, 552);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(120, 44);
            this.btnMusteri.TabIndex = 11;
            this.btnMusteri.Text = "Müşteri";

            this.btnYazdir.Location = new System.Drawing.Point(344, 552);
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.Size = new System.Drawing.Size(120, 44);
            this.btnYazdir.TabIndex = 12;
            this.btnYazdir.Text = "Yazdır";

            this.btnKapat.Location = new System.Drawing.Point(474, 552);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(120, 44);
            this.btnKapat.TabIndex = 13;
            this.btnKapat.Text = "Kapat";
            // 
            // OdemeFormu
            // 
            this.ClientSize = new System.Drawing.Size(620, 620);
            this.Controls.Add(this.lblKalan);
            this.Controls.Add(this.lblTutar);
            this.Controls.Add(this.spnTutar);
            this.Controls.Add(this.lblVerilen);
            this.Controls.Add(this.spnVerilen);
            this.Controls.Add(this.lblKisi);
            this.Controls.Add(this.spnKisi);
            this.Controls.Add(this.lblParaUstu);
            this.Controls.Add(this.btnNakit);
            this.Controls.Add(this.btnKart);
            this.Controls.Add(this.btnYemekKarti);
            this.Controls.Add(this.btnVeresiye);
            this.Controls.Add(this.pnlOdemeler);
            this.Controls.Add(this.btnGeriAl);
            this.Controls.Add(this.btnMusteri);
            this.Controls.Add(this.btnYazdir);
            this.Controls.Add(this.btnKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OdemeFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ödeme";
            ((System.ComponentModel.ISupportInitialize)(this.spnTutar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnVerilen.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnKisi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOdemeler)).EndInit();
            this.pnlOdemeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdOdemeler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewOdemeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
