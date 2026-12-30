using System.ComponentModel;
using System.IO;
using System.Text;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Enums;
using KlinikTakip.UI.Controls;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Forms
{
    // =====================================================================
    // Ana form: Modern Office 365 tarzı DevExpress RibbonForm + Sol Accordion Menü.
    // [KALITIM] AnaForm : RibbonForm -> DevExpress form yeteneklerini miras alır.
    //
    // Özellikler:
    //   - Sol AccordionControl gezinti menüsü + üst Office365 Ribbon senkron çalışır
    //   - Canlı Tema ve Renk Paleti değiştirici (Açık / Koyu / WXI / Bezier...)
    //   - Mimari & UML Sınıf Diyagramı ekranı
    //   - Canlı Çok Biçimlilik (Polymorphism) Demosu
    //   - Kalıcı JSON verilerini tek tıkla Örnek Verilere Sıfırlama
    // =====================================================================
    [DesignerCategory("Code")]
    public class AnaForm : RibbonForm
    {
        private readonly RibbonControl _ribbon;
        private readonly AccordionControl _yanMenu;
        private readonly PanelControl _icerikPaneli;
        private readonly BarStaticItem _durumBilgisi;
        private readonly BarStaticItem _veriBilgisi;
        private readonly Dictionary<string, AccordionControlElement> _menuOgeleri = new();
        private string _aktifModulAnahtari = "dashboard";
        private bool _menuSenkronlaniyor;

        public AnaForm()
        {
            Text = "Klinik Takip ve Yönetim Sistemi";
            Size = new Size(1420, 840);
            MinimumSize = new Size(1080, 680);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            // --------------------------- Office 365 Ribbon ---------------------------
            _ribbon = new RibbonControl
            {
                RibbonStyle = RibbonControlStyle.Office365,
                ShowApplicationButton = DefaultBoolean.False,
                ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden,
                ShowToolbarCustomizeItem = false,
                ShowExpandCollapseButton = DefaultBoolean.True
            };

            var sayfa = new RibbonPage("Klinik Yönetimi");
            var modulGrubu = new RibbonPageGroup("Modüller") { AllowTextClipping = false };
            var sunumGrubu = new RibbonPageGroup("OOP & Sunum Araçları") { AllowTextClipping = false };
            var temaGrubu = new RibbonPageGroup("Görünüm & Tema") { AllowTextClipping = false };

            modulGrubu.ItemLinks.Add(RibbonButonu("Dashboard", SvgIkonlar.Dashboard, () => ModulAc("dashboard")));
            modulGrubu.ItemLinks.Add(RibbonButonu("Hastalar", SvgIkonlar.Hasta, () => ModulAc("hastalar")));
            modulGrubu.ItemLinks.Add(RibbonButonu("Doktorlar", SvgIkonlar.Doktor, () => ModulAc("doktorlar")));
            modulGrubu.ItemLinks.Add(RibbonButonu("Randevular", SvgIkonlar.Randevu, () => ModulAc("randevular")));

            sunumGrubu.ItemLinks.Add(RibbonButonu("Mimari & UML", SvgIkonlar.Mimari, () => ModulAc("mimari")));
            sunumGrubu.ItemLinks.Add(RibbonButonu("Çok Biçimlilik Demosu", SvgIkonlar.CokBicimlilik, CokBicimlilikDemosu));
            sunumGrubu.ItemLinks.Add(RibbonButonu("Örnek Verilere Sıfırla", SvgIkonlar.Sifirla, OrnekVerilereSifirla));

            // DevExpress yerleşik Canlı Tema ve Renk Paleti seçicileri
            var temaGalerisi = new SkinRibbonGalleryBarItem { Caption = "Tema" };
            var paletGalerisi = new SkinPaletteRibbonGalleryBarItem { Caption = "Renk Paleti" };
            _ribbon.Items.Add(temaGalerisi);
            _ribbon.Items.Add(paletGalerisi);
            SkinHelper.InitSkinGallery(temaGalerisi);
            SkinHelper.InitSkinPaletteGallery(paletGalerisi);
            temaGrubu.ItemLinks.Add(temaGalerisi);
            temaGrubu.ItemLinks.Add(paletGalerisi);

            sayfa.Groups.Add(modulGrubu);
            sayfa.Groups.Add(sunumGrubu);
            sayfa.Groups.Add(temaGrubu);
            _ribbon.Pages.Add(sayfa);

            // --------------------------- Sol Modern Accordion Menü ---------------------------
            _yanMenu = new AccordionControl
            {
                Dock = DockStyle.Left,
                Width = 225,
                ViewType = AccordionControlViewType.HamburgerMenu,
                ScrollBarMode = ScrollBarMode.Auto,
                AllowItemSelection = true,
                ShowFilterControl = ShowFilterControl.Never
            };

            var klinikGrup = new AccordionControlElement { Text = "KLİNİK MODÜLLERİ", Style = ElementStyle.Group, Expanded = true };
            klinikGrup.Elements.Add(YanMenuOgesi("dashboard", "Dashboard Paneli", SvgIkonlar.Dashboard));
            klinikGrup.Elements.Add(YanMenuOgesi("hastalar", "Hasta Yönetimi", SvgIkonlar.Hasta));
            klinikGrup.Elements.Add(YanMenuOgesi("doktorlar", "Doktor Kadrosu", SvgIkonlar.Doktor));
            klinikGrup.Elements.Add(YanMenuOgesi("randevular", "Randevu Planlama", SvgIkonlar.Randevu));

            var oopGrup = new AccordionControlElement { Text = "SUNUM & MİMARİ", Style = ElementStyle.Group, Expanded = true };
            oopGrup.Elements.Add(YanMenuOgesi("mimari", "Mimari & UML Diyagramı", SvgIkonlar.Mimari));

            var demoOgesi = new AccordionControlElement { Text = "Çok Biçimlilik Demosu", Style = ElementStyle.Item };
            demoOgesi.ImageOptions.SvgImage = SvgIkonlar.CokBicimlilik;
            demoOgesi.ImageOptions.SvgImageSize = new Size(18, 18);
            demoOgesi.Click += (s, e) => CokBicimlilikDemosu();
            oopGrup.Elements.Add(demoOgesi);

            _yanMenu.Elements.Add(klinikGrup);
            _yanMenu.Elements.Add(oopGrup);

            // --------------------------- Durum Çubuğu ---------------------------
            var durumCubugu = new RibbonStatusBar { Ribbon = _ribbon };
            _durumBilgisi = new BarStaticItem();
            _veriBilgisi = new BarStaticItem { Alignment = BarItemLinkAlignment.Right };
            _ribbon.Items.Add(_durumBilgisi);
            _ribbon.Items.Add(_veriBilgisi);
            durumCubugu.ItemLinks.Add(_durumBilgisi);
            durumCubugu.ItemLinks.Add(_veriBilgisi);

            // --------------------------- İçerik Paneli ---------------------------
            _icerikPaneli = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };

            // Dock sırası: Fill -> Left -> Bottom -> Top
            Controls.Add(_icerikPaneli);
            Controls.Add(_yanMenu);
            Controls.Add(durumCubugu);
            Controls.Add(_ribbon);
            Ribbon = _ribbon;
            StatusBar = durumCubugu;

            Load += (s, e) => ModulAc("dashboard");
        }

        private BarButtonItem RibbonButonu(string baslik, SvgImage ikon, Action tiklama)
        {
            var buton = new BarButtonItem { Caption = baslik, RibbonStyle = RibbonItemStyles.Large };
            buton.ImageOptions.SvgImage = ikon;
            buton.ImageOptions.SvgImageSize = new Size(28, 28);
            buton.ItemClick += (s, e) => tiklama();
            _ribbon.Items.Add(buton);
            return buton;
        }

        private AccordionControlElement YanMenuOgesi(string anahtar, string metin, SvgImage ikon)
        {
            var oge = new AccordionControlElement { Text = metin, Style = ElementStyle.Item };
            oge.ImageOptions.SvgImage = ikon;
            oge.ImageOptions.SvgImageSize = new Size(18, 18);
            oge.Click += (s, e) =>
            {
                if (!_menuSenkronlaniyor) ModulAc(anahtar);
            };
            _menuOgeleri[anahtar] = oge;
            return oge;
        }

        // [ÇOK BİÇİMLİLİK] Üretilen modüllerin tamamı Control taban sınıfı üzerinden panele yüklenir.
        private void ModulAc(string anahtar)
        {
            _aktifModulAnahtari = anahtar;

            Control yeniModul = anahtar switch
            {
                "hastalar" =>Bagla(new HastaListeControl()),
                "doktorlar" => Bagla(new DoktorListeControl()),
                "randevular" => Bagla(new RandevuListeControl()),
                "mimari" => new MimariVeUmlControl(),
                _ => new DashboardControl()
            };

            if (_menuOgeleri.TryGetValue(anahtar, out var oge))
            {
                _menuSenkronlaniyor = true;
                _yanMenu.SelectedElement = oge;
                _menuSenkronlaniyor = false;
            }

            foreach (Control eski in _icerikPaneli.Controls.Cast<Control>().ToList())
            {
                _icerikPaneli.Controls.Remove(eski);
                eski.Dispose();
            }

            yeniModul.Dock = DockStyle.Fill;
            _icerikPaneli.Controls.Add(yeniModul);
            DurumBilgisiniGuncelle();
        }

        private Control Bagla<T>(BaseListeControl<T> listeKontrol) where T : BaseEntity, IBilgiGosterilebilir
        {
            listeKontrol.VeriDegisti += DurumBilgisiniGuncelle;
            return listeKontrol;
        }

        private void DurumBilgisiniGuncelle()
        {
            int hastaSayisi = ServisFabrikasi.HastaServisi.GetAll().Count;
            int doktorSayisi = ServisFabrikasi.DoktorServisi.GetAll().Count;
            int bugunku = ServisFabrikasi.RandevuServisi.BugunkuRandevular().Count;
            int bekleyen = ServisFabrikasi.RandevuServisi.GetAll().Count(r => r.Durum == RandevuDurumu.Bekliyor);

            _durumBilgisi.Caption = $"Hasta: {hastaSayisi}   |   Doktor: {doktorSayisi}   |   " +
                                    $"Bugünkü Randevu: {bugunku}   |   Bekleyen Randevu: {bekleyen}";
            _veriBilgisi.Caption = $"Kalıcı Veri (JSON): {Path.GetFileName(ServisFabrikasi.RandevuServisi.VeriDosyasiYolu)}   |   {DateTime.Now:dd.MM.yyyy}";
        }

        private void OrnekVerilereSifirla()
        {
            if (XtraMessageBox.Show(this,
                    "Tüm kayıtlar varsayılan örnek verilere (5 doktor, 8 hasta, 36 randevu) sıfırlanacak ve JSON dosyası yenilenecek.\n\nDevam etmek istiyor musunuz?",
                    "Örnek Verilere Sıfırla",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ServisFabrikasi.RandevuServisi.OrnekVerilereSifirla();
            ModulAc(_aktifModulAnahtari);
            XtraMessageBox.Show(this, "Veriler başarıyla başlangıç örnek verilerine sıfırlandı.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================================================
        // [ÇOK BİÇİMLİLİK — CANLI DEMO]
        // Hasta, Doktor ve farklı türdeki Randevu nesneleri TEK bir
        // List<IBilgiGosterilebilir> içine konur. Döngüde HER nesne için AYNI
        // metot (BilgiGetir) çağrılır; ancak her biri kendi sınıfındaki
        // override edilmiş versiyonu çalıştırır ve farklı çıktı üretir.
        // =====================================================================
        private void CokBicimlilikDemosu()
        {
            var nesneler = new List<IBilgiGosterilebilir>();
            var ilkHasta = ServisFabrikasi.HastaServisi.GetAll().FirstOrDefault();
            var ilkDoktor = ServisFabrikasi.DoktorServisi.GetAll().FirstOrDefault();
            if (ilkHasta != null) nesneler.Add(ilkHasta);
            if (ilkDoktor != null) nesneler.Add(ilkDoktor);

            nesneler.AddRange(ServisFabrikasi.RandevuServisi.GetAll()
                                             .GroupBy(r => r.GetType())
                                             .Select(g => g.First()));

            var sb = new StringBuilder();
            sb.AppendLine("List<IBilgiGosterilebilir> içindeki farklı sınıflara AYNI metot çağrısı: nesne.BilgiGetir()\n");
            foreach (IBilgiGosterilebilir nesne in nesneler)
            {
                sb.AppendLine($"▶ Çalışma Zamanı Tipi: {nesne.GetType().Name}");
                sb.AppendLine("   " + nesne.BilgiGetir());
                sb.AppendLine();
            }

            XtraMessageBox.Show(this, sb.ToString(), "Çok Biçimlilik (Polymorphism) Canlı Demosu",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
