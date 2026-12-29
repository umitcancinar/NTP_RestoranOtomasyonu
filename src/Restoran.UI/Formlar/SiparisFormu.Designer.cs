namespace Restoran.UI.Formlar
{
    partial class SiparisFormu
    {
        private System.ComponentModel.IContainer components = null;

        private DevExpress.XtraEditors.SplitContainerControl bol;
        private DevExpress.XtraEditors.TileControl _urunler;
        private System.Windows.Forms.FlowLayoutPanel _kategoriler;
        private System.Windows.Forms.FlowLayoutPanel pnlUstSol;
        private DevExpress.XtraEditors.TextEdit _ara;
        private DevExpress.XtraEditors.LabelControl lblAdet;
        private DevExpress.XtraEditors.SpinEdit _adet;
        private DevExpress.XtraGrid.GridControl grdSatirlar;
        private DevExpress.XtraGrid.Views.Grid.GridView _satirlar;
        private System.Windows.Forms.FlowLayoutPanel pnlBaslik;
        private DevExpress.XtraEditors.LabelControl _baslik;
        private System.Windows.Forms.FlowLayoutPanel pnlAlt;
        private DevExpress.XtraEditors.LabelControl _toplam;
        private DevExpress.XtraEditors.LabelControl _detay;
        private DevExpress.XtraEditors.SimpleButton btnAdet;
        private DevExpress.XtraEditors.SimpleButton btnNot;
        private DevExpress.XtraEditors.SimpleButton btnSatirIptal;
        private DevExpress.XtraEditors.SimpleButton btnIkram;
        private DevExpress.XtraEditors.SimpleButton btnIndirim;
        private DevExpress.XtraEditors.SimpleButton btnMusteri;
        private DevExpress.XtraEditors.SimpleButton btnTasi;
        private DevExpress.XtraEditors.SimpleButton btnBirlestir;
        private DevExpress.XtraEditors.SimpleButton btnYazdir;
        private DevExpress.XtraEditors.SimpleButton btnAdisyonIptal;
        private DevExpress.XtraEditors.SimpleButton btnServis;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
        private DevExpress.XtraEditors.SimpleButton btnOdeme;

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
            this.bol = new DevExpress.XtraEditors.SplitContainerControl();
            this._urunler = new DevExpress.XtraEditors.TileControl();
            this._kategoriler = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlUstSol = new System.Windows.Forms.FlowLayoutPanel();
            this._ara = new DevExpress.XtraEditors.TextEdit();
            this.lblAdet = new DevExpress.XtraEditors.LabelControl();
            this._adet = new DevExpress.XtraEditors.SpinEdit();
            this.grdSatirlar = new DevExpress.XtraGrid.GridControl();
            this._satirlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlBaslik = new System.Windows.Forms.FlowLayoutPanel();
            this._baslik = new DevExpress.XtraEditors.LabelControl();
            this.pnlAlt = new System.Windows.Forms.FlowLayoutPanel();
            this._toplam = new DevExpress.XtraEditors.LabelControl();
            this._detay = new DevExpress.XtraEditors.LabelControl();
            this.btnAdet = new DevExpress.XtraEditors.SimpleButton();
            this.btnNot = new DevExpress.XtraEditors.SimpleButton();
            this.btnSatirIptal = new DevExpress.XtraEditors.SimpleButton();
            this.btnIkram = new DevExpress.XtraEditors.SimpleButton();
            this.btnIndirim = new DevExpress.XtraEditors.SimpleButton();
            this.btnMusteri = new DevExpress.XtraEditors.SimpleButton();
            this.btnTasi = new DevExpress.XtraEditors.SimpleButton();
            this.btnBirlestir = new DevExpress.XtraEditors.SimpleButton();
            this.btnYazdir = new DevExpress.XtraEditors.SimpleButton();
            this.btnAdisyonIptal = new DevExpress.XtraEditors.SimpleButton();
            this.btnServis = new DevExpress.XtraEditors.SimpleButton();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            this.btnOdeme = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.bol)).BeginInit();
            this.bol.SuspendLayout();
            this.pnlUstSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._ara.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._adet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdSatirlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._satirlar)).BeginInit();
            this.pnlBaslik.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // bol
            // 
            this.bol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bol.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
            this.bol.Location = new System.Drawing.Point(0, 0);
            this.bol.Name = "bol";
            this.bol.Panel1.Controls.Add(this._urunler);
            this.bol.Panel1.Controls.Add(this._kategoriler);
            this.bol.Panel1.Controls.Add(this.pnlUstSol);
            this.bol.Panel2.Controls.Add(this.grdSatirlar);
            this.bol.Panel2.Controls.Add(this.pnlBaslik);
            this.bol.Panel2.Controls.Add(this.pnlAlt);
            this.bol.Size = new System.Drawing.Size(1280, 760);
            this.bol.SplitterPosition = 740;
            this.bol.TabIndex = 0;
            // 
            // _urunler
            // 
            this._urunler.AllowDrag = false;
            this._urunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this._urunler.HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Near;
            this._urunler.IndentBetweenItems = 10;
            this._urunler.ItemSize = 120;
            this._urunler.Name = "_urunler";
            this._urunler.Orientation = System.Windows.Forms.Orientation.Vertical;
            this._urunler.Padding = new System.Windows.Forms.Padding(14);
            this._urunler.ScrollMode = DevExpress.XtraEditors.TileControlScrollMode.ScrollBar;
            this._urunler.ShowGroupText = false;
            this._urunler.TabIndex = 2;
            this._urunler.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top;
            // 
            // _kategoriler
            // 
            this._kategoriler.AutoSize = true;
            this._kategoriler.Dock = System.Windows.Forms.DockStyle.Top;
            this._kategoriler.Name = "_kategoriler";
            this._kategoriler.Padding = new System.Windows.Forms.Padding(8);
            this._kategoriler.TabIndex = 1;
            // 
            // pnlUstSol
            // 
            this.pnlUstSol.AutoSize = true;
            this.pnlUstSol.Controls.Add(this._ara);
            this.pnlUstSol.Controls.Add(this.lblAdet);
            this.pnlUstSol.Controls.Add(this._adet);
            this.pnlUstSol.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstSol.Name = "pnlUstSol";
            this.pnlUstSol.Padding = new System.Windows.Forms.Padding(6);
            this.pnlUstSol.TabIndex = 0;
            // 
            // _ara
            // 
            this._ara.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this._ara.Name = "_ara";
            this._ara.Properties.NullValuePrompt = "Ürün ara veya barkod okut";
            this._ara.Size = new System.Drawing.Size(260, 26);
            this._ara.TabIndex = 0;
            // 
            // lblAdet
            // 
            this.lblAdet.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAdet.Appearance.Options.UseFont = true;
            this.lblAdet.Margin = new System.Windows.Forms.Padding(6, 12, 6, 4);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Text = "Adet";
            // 
            // _adet
            // 
            this._adet.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this._adet.Margin = new System.Windows.Forms.Padding(4, 8, 4, 4);
            this._adet.Name = "_adet";
            this._adet.Properties.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            this._adet.Properties.MaxValue = new decimal(new int[] { 999, 0, 0, 0 });
            this._adet.Properties.MinValue = new decimal(new int[] { 5, 0, 0, 65536 });
            this._adet.Size = new System.Drawing.Size(90, 26);
            this._adet.TabIndex = 2;
            // 
            // grdSatirlar / _satirlar
            // 
            this.grdSatirlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSatirlar.MainView = this._satirlar;
            this.grdSatirlar.Name = "grdSatirlar";
            this.grdSatirlar.TabIndex = 1;
            this.grdSatirlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this._satirlar });
            this._satirlar.GridControl = this.grdSatirlar;
            this._satirlar.Name = "_satirlar";
            this._satirlar.OptionsBehavior.AutoPopulateColumns = false;
            this._satirlar.OptionsBehavior.Editable = false;
            this._satirlar.OptionsDetail.EnableMasterViewMode = false;
            this._satirlar.OptionsSelection.EnableAppearanceFocusedCell = false;
            this._satirlar.OptionsView.EnableAppearanceEvenRow = true;
            this._satirlar.OptionsView.ShowGroupPanel = false;
            this._satirlar.OptionsView.ShowIndicator = false;
            this._satirlar.RowHeight = 34;
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.AutoSize = true;
            this.pnlBaslik.Controls.Add(this._baslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Padding = new System.Windows.Forms.Padding(6);
            this.pnlBaslik.TabIndex = 0;
            this._baslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._baslik.Appearance.Options.UseFont = true;
            this._baslik.Margin = new System.Windows.Forms.Padding(6, 12, 6, 4);
            this._baslik.Name = "_baslik";
            this._baslik.Text = "Adisyon";
            // 
            // pnlAlt
            // 
            this.pnlAlt.AutoSize = true;
            this.pnlAlt.Controls.Add(this._toplam);
            this.pnlAlt.Controls.Add(this._detay);
            this.pnlAlt.Controls.Add(this.btnAdet);
            this.pnlAlt.Controls.Add(this.btnNot);
            this.pnlAlt.Controls.Add(this.btnSatirIptal);
            this.pnlAlt.Controls.Add(this.btnIkram);
            this.pnlAlt.Controls.Add(this.btnIndirim);
            this.pnlAlt.Controls.Add(this.btnMusteri);
            this.pnlAlt.Controls.Add(this.btnTasi);
            this.pnlAlt.Controls.Add(this.btnBirlestir);
            this.pnlAlt.Controls.Add(this.btnYazdir);
            this.pnlAlt.Controls.Add(this.btnAdisyonIptal);
            this.pnlAlt.Controls.Add(this.btnServis);
            this.pnlAlt.Controls.Add(this.btnGonder);
            this.pnlAlt.Controls.Add(this.btnOdeme);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Padding = new System.Windows.Forms.Padding(6);
            this.pnlAlt.SetFlowBreak(this._toplam, true);
            this.pnlAlt.SetFlowBreak(this._detay, true);
            this.pnlAlt.SetFlowBreak(this.btnServis, true);
            this.pnlAlt.TabIndex = 2;
            // 
            // _toplam / _detay
            // 
            this._toplam.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._toplam.Appearance.Options.UseFont = true;
            this._toplam.Margin = new System.Windows.Forms.Padding(6, 12, 6, 4);
            this._toplam.Name = "_toplam";
            this._toplam.Text = "0,00 ₺";
            this._detay.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._detay.Appearance.Options.UseFont = true;
            this._detay.Margin = new System.Windows.Forms.Padding(6, 4, 6, 8);
            this._detay.Name = "_detay";
            this._detay.Text = "Ara toplam 0,00";
            // 
            // İşlem düğmeleri
            // 
            this.btnAdet.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdet.Name = "btnAdet";
            this.btnAdet.Size = new System.Drawing.Size(122, 40);
            this.btnAdet.Text = "Adet";
            this.btnNot.Margin = new System.Windows.Forms.Padding(4);
            this.btnNot.Name = "btnNot";
            this.btnNot.Size = new System.Drawing.Size(122, 40);
            this.btnNot.Text = "Not";
            this.btnSatirIptal.Margin = new System.Windows.Forms.Padding(4);
            this.btnSatirIptal.Name = "btnSatirIptal";
            this.btnSatirIptal.Size = new System.Drawing.Size(122, 40);
            this.btnSatirIptal.Text = "Satır iptal";
            this.btnIkram.Margin = new System.Windows.Forms.Padding(4);
            this.btnIkram.Name = "btnIkram";
            this.btnIkram.Size = new System.Drawing.Size(122, 40);
            this.btnIkram.Text = "İkram";
            this.btnIndirim.Margin = new System.Windows.Forms.Padding(4);
            this.btnIndirim.Name = "btnIndirim";
            this.btnIndirim.Size = new System.Drawing.Size(122, 40);
            this.btnIndirim.Text = "İndirim";
            this.btnMusteri.Margin = new System.Windows.Forms.Padding(4);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(122, 40);
            this.btnMusteri.Text = "Müşteri";
            this.btnTasi.Margin = new System.Windows.Forms.Padding(4);
            this.btnTasi.Name = "btnTasi";
            this.btnTasi.Size = new System.Drawing.Size(122, 40);
            this.btnTasi.Text = "Masa taşı";
            this.btnBirlestir.Margin = new System.Windows.Forms.Padding(4);
            this.btnBirlestir.Name = "btnBirlestir";
            this.btnBirlestir.Size = new System.Drawing.Size(122, 40);
            this.btnBirlestir.Text = "Birleştir";
            this.btnYazdir.Margin = new System.Windows.Forms.Padding(4);
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.Size = new System.Drawing.Size(122, 40);
            this.btnYazdir.Text = "Yazdır";
            this.btnAdisyonIptal.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdisyonIptal.Name = "btnAdisyonIptal";
            this.btnAdisyonIptal.Size = new System.Drawing.Size(122, 40);
            this.btnAdisyonIptal.Text = "Adisyon iptal";
            this.btnServis.Margin = new System.Windows.Forms.Padding(4);
            this.btnServis.Name = "btnServis";
            this.btnServis.Size = new System.Drawing.Size(122, 40);
            this.btnServis.Text = "Servis edildi";
            // 
            // Ana eylem düğmeleri
            // 
            this.btnGonder.Appearance.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this.btnGonder.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnGonder.Appearance.Options.UseBackColor = true;
            this.btnGonder.Appearance.Options.UseForeColor = true;
            this.btnGonder.Margin = new System.Windows.Forms.Padding(4);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(238, 56);
            this.btnGonder.Text = "Mutfağa gönder (F5)";
            this.btnOdeme.Appearance.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnOdeme.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnOdeme.Appearance.Options.UseBackColor = true;
            this.btnOdeme.Appearance.Options.UseForeColor = true;
            this.btnOdeme.Margin = new System.Windows.Forms.Padding(4);
            this.btnOdeme.Name = "btnOdeme";
            this.btnOdeme.Size = new System.Drawing.Size(238, 56);
            this.btnOdeme.Text = "Ödeme al (F8)";
            // 
            // SiparisFormu
            // 
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.bol);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "SiparisFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sipariş";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.bol)).EndInit();
            this.bol.ResumeLayout(false);
            this.pnlUstSol.ResumeLayout(false);
            this.pnlUstSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._ara.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._adet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdSatirlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._satirlar)).EndInit();
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
