using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;

namespace KlinikTakip.UI.Controls
{
    // =====================================================================
    // Sunum ekranı:
    //   Sekme 1 -> Etkileşimli OOP UML Sınıf Diyagramı (kutulara tıklayınca
    //              hangi sınıfın hangi OOP ilkesini gösterdiğini sağ panelde anlatır)
    //   Sekme 2 -> 4 Katmanlı Mimari ve Arayüz (Bağımlılık) Diyagramı
    // =====================================================================
    [DesignerCategory("Code")]
    public class MimariVeUmlControl : XtraUserControl
    {
        public MimariVeUmlControl()
        {
            Dock = DockStyle.Fill;
            Padding = new Padding(8, 4, 8, 8);

            var baslikPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 56,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Padding = new Padding(12, 6, 12, 2)
            };

            var baslik = new LabelControl { Text = "Mimari ve OOP UML Sınıf Diyagramı", Location = new Point(12, 6) };
            baslik.Appearance.Font = new Font("Segoe UI", 15f, FontStyle.Bold);

            var altBaslik = new LabelControl
            {
                Text = "Sunumda anlatmak istediğiniz sınıf kutusuna tıklayarak Kalıtım, Kapsülleme ve Çok Biçimlilik detaylarını inceleyebilirsiniz.",
                Location = new Point(13, 32)
            };
            altBaslik.Appearance.Font = new Font("Segoe UI", 9f);
            altBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);

            baslikPanel.Controls.Add(baslik);
            baslikPanel.Controls.Add(altBaslik);

            var sekmeler = new XtraTabControl { Dock = DockStyle.Fill };

            var umlSekme = new XtraTabPage { Text = "  1. OOP UML Sınıf Diyagramı (Etkileşimli)  " };
            umlSekme.Controls.Add(new UmlTuvali { Dock = DockStyle.Fill });

            var katmanSekme = new XtraTabPage { Text = "  2. 4 Katmanlı Mimari Diyagramı  " };
            katmanSekme.Controls.Add(new KatmanTuvali { Dock = DockStyle.Fill });

            sekmeler.TabPages.Add(umlSekme);
            sekmeler.TabPages.Add(katmanSekme);

            Controls.Add(sekmeler);
            Controls.Add(baslikPanel);
        }

        // -------------------- SEKME 1: ETKİLEŞİMLİ UML SINIF DİYAGRAMI --------------------
        [DesignerCategory("Code")]
        private sealed class UmlTuvali : Control
        {
            private sealed record SinifDugumu(
                string Ad,
                string Stereotip,
                Color Renk,
                PointF MerkezOran,
                string[] Uyeler,
                string DosyaAdi,
                string SunumNotu);

            private readonly List<SinifDugumu> _dugumler;
            private readonly List<(int Kaynak, int Hedef, bool Kesikli)> _baglantilar;
            private readonly Dictionary<int, Rectangle> _sonKutular = new();
            private int _seciliIndeks = 2; // Varsayılan: Kisi

            public UmlTuvali()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw |
                         ControlStyles.UserPaint, true);
                Cursor = Cursors.Hand;
                UserLookAndFeel.Default.StyleChanged += (s, e) => Invalidate();

                _dugumler = new List<SinifDugumu>
                {
                    new("BaseEntity", "«abstract»", Color.FromArgb(71, 85, 105), new PointF(0.42f, 0.13f),
                        new[] { "+ Id : int {internal set}", "+ OlusturmaTarihi : DateTime {get}" },
                        "Entities/Abstract/BaseEntity.cs",
                        "[SOYUTLAMA + KALITIM] Tüm varlıkların ortak atasıdır.\n\n[KAPSÜLLEME] Id alanı 'internal set' ile korunur; UI katmanı Id'yi değiştiremez, sadece DataAccess/Business atayabilir."),

                    new("IBilgiGosterilebilir", "«interface»", Color.FromArgb(139, 92, 246), new PointF(0.80f, 0.13f),
                        new[] { "+ BilgiGetir() : string" },
                        "Entities/Abstract/IBilgiGosterilebilir.cs",
                        "[SOYUTLAMA + ÇOK BİÇİMLİLİK] Ortak sözleşme arayüzü.\n\nHasta, Doktor ve Randevu sınıflarının tamamı tek bir List<IBilgiGosterilebilir> içinde tutulup aynı BilgiGetir() çağrısıyla farklı çıktı üretir."),

                    new("Kisi", "«abstract»", Color.FromArgb(37, 99, 235), new PointF(0.24f, 0.46f),
                        new[] { "- _tcKimlikNo, _telefon : string", "+ Yas : int (hesaplanan)", "+ abstract Rol : string", "+ virtual BilgiGetir() : string" },
                        "Entities/Abstract/Kisi.cs",
                        "[KALITIM] BaseEntity'den türer; Hasta ve Doktor'un ortak atasıdır.\n\n[KAPSÜLLEME] TC Kimlik (11 hane), Telefon, Ad/Soyad ve Doğum Tarihi private alan + doğrulamalı set ile korunur.\n\n[ÇOK BİÇİMLİLİK] Rol abstract, BilgiGetir() virtual olarak tanımlanmıştır."),

                    new("Randevu", "«abstract»", Color.FromArgb(217, 119, 6), new PointF(0.66f, 0.46f),
                        new[] { "+ Hasta, Doktor, Durum {private set}", "+ virtual Sure : TimeSpan (20 dk)", "+ abstract UcretHesapla() : decimal", "+ Tamamla() / IptalEt()" },
                        "Entities/Abstract/Randevu.cs",
                        "[KAPSÜLLEME] Durum 'private set'tir; dışarıdan doğrudan değiştirilemez, sadece kuralları denetleyen Tamamla() ve IptalEt() metotlarıyla güncellenir.\n\n[ÇOK BİÇİMLİLİK] UcretHesapla() abstract, Sure virtual tanımlanmıştır."),

                    new("Hasta", "somut sınıf", Color.FromArgb(14, 165, 233), new PointF(0.13f, 0.82f),
                        new[] { "+ KanGrubu, SigortaTuru", "+ IndirimOrani : decimal (%80/%50/%0)", "+ override Rol => \"Hasta\"", "+ override BilgiGetir()" },
                        "Entities/Concrete/Hasta.cs",
                        "[KALITIM] Kisi sınıfından tüm kimlik özelliklerini miras alır.\n\n[KAPSÜLLEME] IndirimOrani sadece okunabilir; sigorta türüne göre sınıf içinde hesaplanır.\n\n[ÇOK BİÇİMLİLİK] base.BilgiGetir() çıktısını kan grubu ve sigorta bilgisiyle genişletir."),

                    new("Doktor", "somut sınıf", Color.FromArgb(22, 163, 74), new PointF(0.35f, 0.82f),
                        new[] { "- _muayeneUcreti : decimal (> 0)", "+ Unvan, Brans", "+ override Rol => \"Doktor\"", "+ override BilgiGetir()" },
                        "Entities/Concrete/Doktor.cs",
                        "[KALITIM] Kisi sınıfından türer.\n\n[KAPSÜLLEME] MuayeneUcreti 0 veya negatif girildiğinde set bloğunda ArgumentException fırlatır.\n\n[ÇOK BİÇİMLİLİK] BilgiGetir() metodunu doktora özgü ünvan, branş ve ücretle yeniden yazar."),

                    new("MuayeneRandevusu", "somut sınıf", Color.FromArgb(79, 70, 229), new PointF(0.55f, 0.82f),
                        new[] { "+ Sure : 20 dk (atadan miras)", "+ override UcretHesapla()", "  => TemelUcret x (1 - İndirim)" },
                        "Entities/Concrete/MuayeneRandevusu.cs",
                        "[KALITIM + ÇOK BİÇİMLİLİK] Randevu sınıfından türer.\n\nSure özelliğini override etmeyip atadaki 20 dk varsayılanını kullanır; UcretHesapla() metodunda doktor ücretine hastanın sigorta indirimini uygular."),

                    new("KontrolRandevusu", "somut sınıf", Color.FromArgb(2, 132, 199), new PointF(0.73f, 0.82f),
                        new[] { "+ override Sure => 10 dk", "+ override UcretHesapla()", "  => (TemelUcret x %50) x (1 - İndirim)" },
                        "Entities/Concrete/KontrolRandevusu.cs",
                        "[KALITIM + ÇOK BİÇİMLİLİK] Randevu sınıfından türer.\n\nHem virtual Sure özelliğini (10 dk) hem de abstract UcretHesapla() metodunu (%50 indirimli baz ücret + sigorta indirimi) override eder."),

                    new("AcilRandevu", "somut sınıf", Color.FromArgb(220, 38, 38), new PointF(0.91f, 0.82f),
                        new[] { "+ AciliyetSeviyesi (1..5) {private set}", "+ override Sure => 30 dk", "+ override UcretHesapla() (%150 + ek)" },
                        "Entities/Concrete/AcilRandevu.cs",
                        "[KAPSÜLLEME] AciliyetSeviyesi 1-5 aralığı dışında girilemez.\n\n[ÇOK BİÇİMLİLİK] Mesai saati ve Pazar günü kısıtından muaftır; sigorta indirimi uygulanmaz (%150 ücret + seviye x 100 TL). BilgiGetir() de 'ACİL' uyarısıyla override edilir.")
                };

                _baglantilar = new List<(int, int, bool)>
                {
                    (2, 0, false), // Kisi -> BaseEntity
                    (3, 0, false), // Randevu -> BaseEntity
                    (2, 1, true),  // Kisi ..> IBilgiGosterilebilir
                    (3, 1, true),  // Randevu ..> IBilgiGosterilebilir
                    (4, 2, false), // Hasta -> Kisi
                    (5, 2, false), // Doktor -> Kisi
                    (6, 3, false), // Muayene -> Randevu
                    (7, 3, false), // Kontrol -> Randevu
                    (8, 3, false)  // Acil -> Randevu
                };
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                foreach (var kv in _sonKutular)
                {
                    if (kv.Value.Contains(e.Location))
                    {
                        _seciliIndeks = kv.Key;
                        Invalidate();
                        break;
                    }
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Skin skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
                Color zemin = skin.TranslateColor(SystemColors.Control);
                bool koyu = zemin.GetBrightness() < 0.35f;

                using (var zeminFirca = new SolidBrush(zemin))
                    g.FillRectangle(zeminFirca, ClientRectangle);

                int sagPanelGenislik = Math.Min(340, Math.Max(270, Width / 4));
                var diyagramAlani = new Rectangle(12, 12, Math.Max(400, Width - sagPanelGenislik - 30), Height - 24);
                var detayAlani = new Rectangle(diyagramAlani.Right + 12, 12, sagPanelGenislik, Height - 24);

                Color kartZemin = koyu ? Color.FromArgb(36, 39, 46) : Color.White;
                Color kenarlik = koyu ? Color.FromArgb(64, 70, 82) : Color.FromArgb(226, 232, 240);
                Color metinRengi = koyu ? Color.FromArgb(235, 240, 245) : Color.FromArgb(30, 41, 59);
                Color ikincilMetin = koyu ? Color.FromArgb(165, 175, 190) : Color.FromArgb(100, 116, 139);

                // Kutuların koordinatlarını hesapla
                _sonKutular.Clear();
                int kutuG = Math.Clamp(diyagramAlani.Width / 6, 135, 195);
                int kutuY = Math.Clamp(diyagramAlani.Height / 4, 102, 126);

                for (int i = 0; i < _dugumler.Count; i++)
                {
                    var d = _dugumler[i];
                    int cx = diyagramAlani.X + (int)(diyagramAlani.Width * d.MerkezOran.X);
                    int cy = diyagramAlani.Y + (int)(diyagramAlani.Height * d.MerkezOran.Y);
                    _sonKutular[i] = new Rectangle(cx - kutuG / 2, cy - kutuY / 2, kutuG, kutuY);
                }

                // Kalıtım ve arayüz oklarını çiz
                foreach (var (kaynak, hedef, kesikli) in _baglantilar)
                {
                    Rectangle rAlt = _sonKutular[kaynak];
                    Rectangle rUst = _sonKutular[hedef];
                    var baslangic = new Point(rAlt.X + rAlt.Width / 2, rAlt.Top);
                    var bitis = new Point(rUst.X + rUst.Width / 2, rUst.Bottom);

                    using var okKalem = new Pen(kesikli ? Color.FromArgb(139, 92, 246) : (koyu ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139)), 1.8f);
                    if (kesikli) okKalem.DashStyle = DashStyle.Dash;

                    int ortaY = (baslangic.Y + bitis.Y) / 2;
                    g.DrawLines(okKalem, new[]
                    {
                        baslangic,
                        new Point(baslangic.X, ortaY),
                        new Point(bitis.X, ortaY),
                        new Point(bitis.X, bitis.Y + 9)
                    });

                    // UML içi boş üçgen ok ucu (kalıtım / gerçekleme)
                    Point[] ucgen =
                    {
                        bitis,
                        new Point(bitis.X - 6, bitis.Y + 10),
                        new Point(bitis.X + 6, bitis.Y + 10)
                    };
                    using var ucgenFirca = new SolidBrush(kartZemin);
                    using var duzKalem = new Pen(okKalem.Color, 1.8f);
                    g.FillPolygon(ucgenFirca, ucgen);
                    g.DrawPolygon(duzKalem, ucgen);
                }

                // UML sınıf kutularını çiz
                using var sinifFont = new Font("Segoe UI", 9.25f, FontStyle.Bold);
                using var stereoFont = new Font("Segoe UI", 7.5f, FontStyle.Italic);
                using var uyeFont = new Font("Consolas", 7.5f);
                using var metinFirca = new SolidBrush(metinRengi);

                for (int i = 0; i < _dugumler.Count; i++)
                {
                    var d = _dugumler[i];
                    Rectangle r = _sonKutular[i];
                    bool secili = i == _seciliIndeks;

                    using GraphicsPath yol = OzetKartPaneli.YuvarlakDikdortgen(r, 8);
                    using (var firca = new SolidBrush(kartZemin))
                        g.FillPath(firca, yol);

                    var baslikRect = new Rectangle(r.X, r.Y, r.Width, 36);
                    using (var baslikFirca = new SolidBrush(d.Renk))
                    using (GraphicsPath ustYol = OzetKartPaneli.YuvarlakDikdortgen(baslikRect, 8))
                    {
                        g.FillPath(baslikFirca, ustYol);
                        g.FillRectangle(baslikFirca, r.X, r.Y + 20, r.Width, 16);
                    }

                    using (var beyaz = new SolidBrush(Color.White))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center };
                        g.DrawString(d.Stereotip, stereoFont, beyaz, new RectangleF(r.X, r.Y + 2, r.Width, 14), sf);
                        g.DrawString(d.Ad, sinifFont, beyaz, new RectangleF(r.X, r.Y + 15, r.Width, 20), sf);
                    }

                    int satirY = r.Y + 41;
                    foreach (string uye in d.Uyeler)
                    {
                        if (satirY + 14 > r.Bottom - 2) break;
                        g.DrawString(uye, uyeFont, metinFirca, new RectangleF(r.X + 6, satirY, r.Width - 10, 15));
                        satirY += 15;
                    }

                    using var cerceveKalem = new Pen(secili ? d.Renk : kenarlik, secili ? 2.6f : 1.1f);
                    g.DrawPath(cerceveKalem, yol);
                }

                // Sağdaki Sunum Açıklama Kartı
                var seciliDugum = _dugumler[_seciliIndeks];
                using (GraphicsPath detayYol = OzetKartPaneli.YuvarlakDikdortgen(detayAlani, 12))
                using (var firca = new SolidBrush(kartZemin))
                using (var kalem = new Pen(seciliDugum.Renk, 1.8f))
                {
                    g.FillPath(firca, detayYol);
                    g.DrawPath(kalem, detayYol);
                }

                using var detayBaslikFont = new Font("Segoe UI", 13f, FontStyle.Bold);
                using var dosyaFont = new Font("Consolas", 8.5f);
                using var notFont = new Font("Segoe UI", 9.5f);
                using var vurguFirca = new SolidBrush(seciliDugum.Renk);
                using var ikincilFirca = new SolidBrush(ikincilMetin);

                g.DrawString(seciliDugum.Ad, detayBaslikFont, vurguFirca, detayAlani.X + 16, detayAlani.Y + 16);
                g.DrawString($"Dosya: {seciliDugum.DosyaAdi}", dosyaFont, ikincilFirca, detayAlani.X + 16, detayAlani.Y + 44);

                using (var cizgi = new Pen(kenarlik, 1f))
                    g.DrawLine(cizgi, detayAlani.X + 16, detayAlani.Y + 68, detayAlani.Right - 16, detayAlani.Y + 68);

                var notKutusu = new RectangleF(detayAlani.X + 16, detayAlani.Y + 80, detayAlani.Width - 32, detayAlani.Height - 135);
                g.DrawString(seciliDugum.SunumNotu, notFont, metinFirca, notKutusu);

                g.DrawString("💡 Ok Gösterimi:  ───▷ Kalıtım (Inheritance)   |   - - -▷ Arayüz (Interface)",
                             new Font("Segoe UI", 8.25f), ikincilFirca,
                             new RectangleF(detayAlani.X + 16, detayAlani.Bottom - 44, detayAlani.Width - 32, 36));
            }
        }

        // -------------------- SEKME 2: 4 KATMANLI MİMARİ DİYAGRAMI --------------------
        [DesignerCategory("Code")]
        private sealed class KatmanTuvali : Control
        {
            public KatmanTuvali()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw |
                         ControlStyles.UserPaint, true);
                UserLookAndFeel.Default.StyleChanged += (s, e) => Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Skin skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
                Color zemin = skin.TranslateColor(SystemColors.Control);
                bool koyu = zemin.GetBrightness() < 0.35f;

                using (var zeminFirca = new SolidBrush(zemin))
                    g.FillRectangle(zeminFirca, ClientRectangle);

                var katmanlar = new[]
                {
                    ("1. Sunum / Arayüz Katmanı — KlinikTakip.UI",
                     "DevExpress RibbonForm, AccordionControl, GridControl, DashboardViewer, BaseListeControl<T>, BaseKayitForm -> KisiKayitForm",
                     "Kullanıcı etkileşimini yönetir. Somut Manager/Repository sınıflarını bilmez; yalnızca IService<T> arayüzleriyle konuşur.",
                     Color.FromArgb(37, 99, 235)),

                    ("2. İş Mantığı Katmanı — KlinikTakip.Business",
                     "IService<T>, ManagerBase<T> (Template Method), HastaManager, DoktorManager, RandevuManager, RandevuFabrikasi",
                     "TC tekilliği, doktor yaş sınırı, mesai saati, Pazar günü acil kuralı ve randevu çakışma denetimlerini yürütür.",
                     Color.FromArgb(22, 163, 74)),

                    ("3. Veri Erişim Katmanı — KlinikTakip.DataAccess",
                     "IRepository<T>, InMemoryRepository<T>, HastaRepository, DoktorRepository, RandevuRepository, KlinikVeriKaynagi (Singleton + JSON)",
                     "CRUD işlemlerini ve Veri/klinik_verileri.json kalıcı kaydını yönetir. Yarın SQL Server'a geçilse üst katmanlar değişmez.",
                     Color.FromArgb(217, 119, 6)),

                    ("4. Varlık (Model) Katmanı — KlinikTakip.Entities",
                     "BaseEntity -> Kisi -> (Hasta, Doktor)  |  Randevu -> (Muayene, Kontrol, Acil)  |  IBilgiGosterilebilir  |  RandevuRaporDto",
                     "Kalıtım, Kapsülleme ve Çok Biçimlilik ilkelerinin çekirdeğidir. Hiçbir katmana bağımlılığı yoktur.",
                     Color.FromArgb(139, 92, 246))
                };

                Color kartZemin = koyu ? Color.FromArgb(36, 39, 46) : Color.White;
                Color metinRengi = koyu ? Color.FromArgb(240, 244, 248) : Color.FromArgb(15, 23, 42);
                Color altMetin = koyu ? Color.FromArgb(165, 175, 190) : Color.FromArgb(71, 85, 105);

                int gKart = Math.Min(920, Width - 60);
                int x = (Width - gKart) / 2;
                int aralik = 22;
                int yKart = Math.Clamp((Height - 40 - aralik * 3) / 4, 80, 115);
                int baslangicY = Math.Max(16, (Height - (yKart * 4 + aralik * 3)) / 2);

                using var baslikFont = new Font("Segoe UI", 11f, FontStyle.Bold);
                using var sinifFont = new Font("Consolas", 8.5f);
                using var aciklamaFont = new Font("Segoe UI", 9f);
                using var metinFirca = new SolidBrush(metinRengi);
                using var altFirca = new SolidBrush(altMetin);

                for (int i = 0; i < katmanlar.Length; i++)
                {
                    var (baslik, siniflar, aciklama, renk) = katmanlar[i];
                    int y = baslangicY + i * (yKart + aralik);
                    var rect = new Rectangle(x, y, gKart, yKart);

                    using GraphicsPath yol = OzetKartPaneli.YuvarlakDikdortgen(rect, 10);
                    using (var firca = new SolidBrush(kartZemin))
                    using (var kalem = new Pen(renk, 1.8f))
                    {
                        g.FillPath(firca, yol);
                        g.DrawPath(kalem, yol);
                    }

                    using (var serit = new SolidBrush(renk))
                        g.FillRectangle(serit, rect.X, rect.Y + 10, 6, rect.Height - 20);

                    using (var vurgu = new SolidBrush(renk))
                        g.DrawString(baslik, baslikFont, vurgu, rect.X + 20, rect.Y + 10);

                    g.DrawString("Sınıflar: " + siniflar, sinifFont, metinFirca, rect.X + 20, rect.Y + 36);
                    g.DrawString(aciklama, aciklamaFont, altFirca, new RectangleF(rect.X + 20, rect.Y + 58, rect.Width - 36, 40));

                    if (i < katmanlar.Length - 1)
                    {
                        int okX = rect.X + rect.Width / 2;
                        using var okKalem = new Pen(renk, 2.2f);
                        g.DrawLine(okKalem, okX, rect.Bottom + 2, okX, rect.Bottom + aralik - 4);
                        g.FillPolygon(new SolidBrush(renk), new[]
                        {
                            new Point(okX, rect.Bottom + aralik - 1),
                            new Point(okX - 6, rect.Bottom + aralik - 9),
                            new Point(okX + 6, rect.Bottom + aralik - 9)
                        });
                    }
                }
            }
        }
    }
}
