using DevExpress.XtraEditors;

namespace Restoran.UI.Moduller
{
    /// <summary>Ana pencerede açılan her sayfanın atası.</summary>
    internal class Modul : XtraUserControl
    {
        /// <summary>true ise ana pencere bu sayfayı düzenli aralıkla yeniler.</summary>
        public virtual bool Canli => false;

        /// <summary>Veriyi okuyup ekrana basar.</summary>
        public virtual void Yenile() { }
    }
}
