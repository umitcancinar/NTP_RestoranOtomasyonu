namespace Restoran.UI.Formlar
{
    partial class GirisFormu
    {
        private System.ComponentModel.IContainer components = null;

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LookUpEdit lueKisi;
        private DevExpress.XtraEditors.TextEdit txtPin;
        private DevExpress.XtraEditors.SimpleButton btn1;
        private DevExpress.XtraEditors.SimpleButton btn2;
        private DevExpress.XtraEditors.SimpleButton btn3;
        private DevExpress.XtraEditors.SimpleButton btn4;
        private DevExpress.XtraEditors.SimpleButton btn5;
        private DevExpress.XtraEditors.SimpleButton btn6;
        private DevExpress.XtraEditors.SimpleButton btn7;
        private DevExpress.XtraEditors.SimpleButton btn8;
        private DevExpress.XtraEditors.SimpleButton btn9;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btn0;
        private DevExpress.XtraEditors.SimpleButton btnGiris;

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
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lueKisi = new DevExpress.XtraEditors.LookUpEdit();
            this.txtPin = new DevExpress.XtraEditors.TextEdit();
            this.btn1 = new DevExpress.XtraEditors.SimpleButton();
            this.btn2 = new DevExpress.XtraEditors.SimpleButton();
            this.btn3 = new DevExpress.XtraEditors.SimpleButton();
            this.btn4 = new DevExpress.XtraEditors.SimpleButton();
            this.btn5 = new DevExpress.XtraEditors.SimpleButton();
            this.btn6 = new DevExpress.XtraEditors.SimpleButton();
            this.btn7 = new DevExpress.XtraEditors.SimpleButton();
            this.btn8 = new DevExpress.XtraEditors.SimpleButton();
            this.btn9 = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btn0 = new DevExpress.XtraEditors.SimpleButton();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.lueKisi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPin.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseTextOptions = true;
            this.lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBaslik.Location = new System.Drawing.Point(30, 24);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(320, 44);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Restoran Otomasyonu";
            // 
            // lueKisi
            // 
            this.lueKisi.Location = new System.Drawing.Point(30, 84);
            this.lueKisi.Name = "lueKisi";
            this.lueKisi.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Ad")
            });
            this.lueKisi.Properties.DisplayMember = "Ad";
            this.lueKisi.Properties.NullText = "Personel seçin";
            this.lueKisi.Properties.ShowFooter = false;
            this.lueKisi.Properties.ShowHeader = false;
            this.lueKisi.Properties.ValueMember = "Id";
            this.lueKisi.Size = new System.Drawing.Size(320, 36);
            this.lueKisi.TabIndex = 1;
            // 
            // txtPin
            // 
            this.txtPin.Location = new System.Drawing.Point(30, 130);
            this.txtPin.Name = "txtPin";
            this.txtPin.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtPin.Properties.Appearance.Options.UseFont = true;
            this.txtPin.Properties.MaxLength = 8;
            this.txtPin.Properties.NullValuePrompt = "PIN";
            this.txtPin.Properties.UseSystemPasswordChar = true;
            this.txtPin.Size = new System.Drawing.Size(320, 44);
            this.txtPin.TabIndex = 2;
            // 
            // Sayısal tuş takımı
            // 
            this.btn1.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn1.Appearance.Options.UseFont = true;
            this.btn1.Location = new System.Drawing.Point(30, 192);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(100, 84);
            this.btn1.TabIndex = 3;
            this.btn1.Text = "1";

            this.btn2.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn2.Appearance.Options.UseFont = true;
            this.btn2.Location = new System.Drawing.Point(140, 192);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(100, 84);
            this.btn2.TabIndex = 4;
            this.btn2.Text = "2";

            this.btn3.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn3.Appearance.Options.UseFont = true;
            this.btn3.Location = new System.Drawing.Point(250, 192);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(100, 84);
            this.btn3.TabIndex = 5;
            this.btn3.Text = "3";

            this.btn4.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn4.Appearance.Options.UseFont = true;
            this.btn4.Location = new System.Drawing.Point(30, 286);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(100, 84);
            this.btn4.TabIndex = 6;
            this.btn4.Text = "4";

            this.btn5.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn5.Appearance.Options.UseFont = true;
            this.btn5.Location = new System.Drawing.Point(140, 286);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(100, 84);
            this.btn5.TabIndex = 7;
            this.btn5.Text = "5";

            this.btn6.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn6.Appearance.Options.UseFont = true;
            this.btn6.Location = new System.Drawing.Point(250, 286);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(100, 84);
            this.btn6.TabIndex = 8;
            this.btn6.Text = "6";

            this.btn7.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn7.Appearance.Options.UseFont = true;
            this.btn7.Location = new System.Drawing.Point(30, 380);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(100, 84);
            this.btn7.TabIndex = 9;
            this.btn7.Text = "7";

            this.btn8.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn8.Appearance.Options.UseFont = true;
            this.btn8.Location = new System.Drawing.Point(140, 380);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(100, 84);
            this.btn8.TabIndex = 10;
            this.btn8.Text = "8";

            this.btn9.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn9.Appearance.Options.UseFont = true;
            this.btn9.Location = new System.Drawing.Point(250, 380);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(100, 84);
            this.btn9.TabIndex = 11;
            this.btn9.Text = "9";

            this.btnSil.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnSil.Appearance.Options.UseFont = true;
            this.btnSil.Location = new System.Drawing.Point(30, 474);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 84);
            this.btnSil.TabIndex = 12;
            this.btnSil.Text = "Sil";

            this.btn0.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btn0.Appearance.Options.UseFont = true;
            this.btn0.Location = new System.Drawing.Point(140, 474);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(100, 84);
            this.btn0.TabIndex = 13;
            this.btn0.Text = "0";

            this.btnGiris.Appearance.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGiris.Appearance.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnGiris.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Appearance.Options.UseBackColor = true;
            this.btnGiris.Appearance.Options.UseFont = true;
            this.btnGiris.Appearance.Options.UseForeColor = true;
            this.btnGiris.Location = new System.Drawing.Point(250, 474);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(100, 84);
            this.btnGiris.TabIndex = 14;
            this.btnGiris.Text = "Giriş";
            // 
            // GirisFormu
            // 
            this.ClientSize = new System.Drawing.Size(380, 590);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lueKisi);
            this.Controls.Add(this.txtPin);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btn0);
            this.Controls.Add(this.btnGiris);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "GirisFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş";
            ((System.ComponentModel.ISupportInitialize)(this.lueKisi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPin.Properties)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
