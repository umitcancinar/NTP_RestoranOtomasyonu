namespace Restoran.UI.Formlar
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer _icerik;
        private DevExpress.XtraBars.Navigation.AccordionControl _menu;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl _baslik;
        private System.Windows.Forms.Timer _zamanlayici;
        private DevExpress.XtraBars.Alerter.AlertControl _bildirim;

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
            this.components = new System.ComponentModel.Container();
            this._icerik = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this._menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            this._baslik = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this._zamanlayici = new System.Windows.Forms.Timer(this.components);
            this._bildirim = new DevExpress.XtraBars.Alerter.AlertControl(this.components);
            ((System.ComponentModel.ISupportInitialize)(this._menu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._baslik)).BeginInit();
            this.SuspendLayout();
            // 
            // _icerik
            // 
            this._icerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this._icerik.Location = new System.Drawing.Point(250, 32);
            this._icerik.Name = "_icerik";
            this._icerik.Size = new System.Drawing.Size(1100, 750);
            this._icerik.TabIndex = 0;
            // 
            // _menu
            // 
            this._menu.AllowItemSelection = true;
            this._menu.Dock = System.Windows.Forms.DockStyle.Left;
            this._menu.Location = new System.Drawing.Point(0, 32);
            this._menu.Name = "_menu";
            this._menu.Size = new System.Drawing.Size(250, 750);
            this._menu.TabIndex = 1;
            this._menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            // 
            // _baslik
            // 
            this._baslik.Dock = System.Windows.Forms.DockStyle.Top;
            this._baslik.FluentDesignForm = this;
            this._baslik.Location = new System.Drawing.Point(0, 0);
            this._baslik.Name = "_baslik";
            this._baslik.Size = new System.Drawing.Size(1350, 32);
            this._baslik.TabIndex = 2;
            // 
            // _zamanlayici
            // 
            this._zamanlayici.Interval = 5000;
            // 
            // AnaForm
            // 
            this.ClientSize = new System.Drawing.Size(1350, 782);
            this.ControlContainer = this._icerik;
            this.Controls.Add(this._icerik);
            this.Controls.Add(this._menu);
            this.Controls.Add(this._baslik);
            this.FluentDesignFormControl = this._baslik;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "AnaForm";
            this.NavigationControl = this._menu;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Restoran Otomasyonu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this._menu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._baslik)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
