using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using KlinikTakip.UI.Forms;

namespace KlinikTakip.UI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Para birimi (₺) ve tarih formatlarının Türkçe görünmesi için
            CultureInfo tr = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = tr;
            CultureInfo.DefaultThreadCurrentUICulture = tr;
            Thread.CurrentThread.CurrentCulture = tr;
            Thread.CurrentThread.CurrentUICulture = tr;

            // DevExpress modern donanım hızlandırma, akıcı kaydırma ve tipografi ayarları
            WindowsFormsSettings.ForceDirectXPaint();
            WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent;
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5f);
            WindowsFormsSettings.DefaultMenuFont = new Font("Segoe UI", 9.5f);

            ApplicationConfiguration.Initialize();

            // DevExpress modern Windows 11 tarzı tema (WXI)
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            Application.Run(new AnaForm());
        }
    }
}
