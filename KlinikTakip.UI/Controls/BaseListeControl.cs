using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KlinikTakip.Business.Exceptions;
using KlinikTakip.Entities.Abstract;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Controls
{
    // =====================================================================
    // [SOYUTLAMA + KALITIM + ÇOK BİÇİMLİLİK]  — Arayüz katmanında OOP
    //
    // BaseListeControl<T>: Hasta, Doktor ve Randevu listeleme ekranlarının
    // ORTAK atasıdır. DevExpress GridControl, KPI özet kartları, araç çubuğu,
    // ekleme, düzenleme (güncelleme), silme, PDF/baskı önizleme ve Excel'e
    // aktarma işlemleri TEK BİR YERDE yazılır.
    //
    //              BaseListeControl<T> (abstract)
    //        ┌───────────────┼────────────────┐
    // HastaListeControl  DoktorListeControl  RandevuListeControl
    //
    // [KAPSÜLLEME] Grid ve GridGorunumu "protected": alt sınıflar kullanabilir,
    // AnaForm gibi dış sınıflar ise grid'e doğrudan erişemez.
    // =====================================================================
    [DesignerCategory("Code")]
    public abstract class BaseListeControl<T> : XtraUserControl where T : BaseEntity, IBilgiGosterilebilir
    {
        protected readonly GridControl Grid;
        protected readonly GridView GridGorunumu;
        private readonly OzetKartPaneli _ozetPaneli;
        private readonly FlowLayoutPanel _aracCubugu;
        private readonly LabelControl _baslikEtiketi;
        private readonly LabelControl _altBaslikEtiketi;

        // Üst formun durum çubuğunu güncellemek için olay
        public event Action VeriDegisti;

        protected BaseListeControl()
        {
            Dock = DockStyle.Fill;
            Padding = new Padding(8, 4, 8, 8);

            // ----------------------- DevExpress GridControl -----------------------
            Grid = new GridControl { Dock = DockStyle.Fill };
            GridGorunumu = new GridView(Grid);
            Grid.MainView = GridGorunumu;
            Grid.ViewCollection.Add(GridGorunumu);

            GridGorunumu.OptionsBehavior.Editable = false;
            GridGorunumu.OptionsView.ShowAutoFilterRow = true;
            GridGorunumu.OptionsView.ShowGroupPanel = true;
            GridGorunumu.OptionsView.EnableAppearanceEvenRow = true;
            GridGorunumu.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            GridGorunumu.OptionsView.ShowIndicator = false;
            GridGorunumu.OptionsFind.AlwaysVisible = true;
            GridGorunumu.OptionsFind.FindNullPrompt = "Tabloda hızlı ara (Ad, TC, Branş, Durum...)";
            GridGorunumu.OptionsSelection.EnableAppearanceFocusedCell = false;
            GridGorunumu.OptionsPrint.AutoWidth = true;

            GridGorunumu.RowHeight = 34;
            GridGorunumu.ColumnPanelRowHeight = 38;
            GridGorunumu.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.5f);
            GridGorunumu.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
            GridGorunumu.Appearance.FooterPanel.Font = new Font("Segoe UI Semibold", 9.5f);
            GridGorunumu.GroupPanelText = "Gruplamak istediğiniz kolon başlığını buraya sürükleyin";

            // Satıra çift tıklayınca doğrudan Düzenleme ekranı açılır
            GridGorunumu.DoubleClick += (s, e) =>
            {
                if (GridGorunumu.FocusedRowHandle >= 0) DuzenlemeAkisi();
            };

            // ----------------------- Üst Başlık Alanı -----------------------
            var baslikPaneli = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 56,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Padding = new Padding(12, 6, 12, 2)
            };

            _baslikEtiketi = new LabelControl
            {
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 28
            };
            _baslikEtiketi.Appearance.Font = new Font("Segoe UI", 15f, FontStyle.Bold);

            _altBaslikEtiketi = new LabelControl
            {
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 20
            };
            _altBaslikEtiketi.Appearance.Font = new Font("Segoe UI", 9f);
            _altBaslikEtiketi.Appearance.ForeColor = Color.FromArgb(100, 116, 139);

            baslikPaneli.Controls.Add(_altBaslikEtiketi);
            baslikPaneli.Controls.Add(_baslikEtiketi);

            // ----------------------- Özet KPI Kartları -----------------------
            _ozetPaneli = new OzetKartPaneli();

            // ----------------------- Araç Çubuğu -----------------------
            _aracCubugu = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(8, 4, 8, 4),
                BackColor = Color.Transparent,
                WrapContents = false
            };

            ButonEkle("Yeni Kayıt", SvgIkonlar.Ekle, (s, e) => YeniKayitAkisi(), 120);
            ButonEkle("Düzenle", SvgIkonlar.Duzenle, (s, e) => DuzenlemeAkisi(), 108);
            ButonEkle("Sil", SvgIkonlar.Sil, (s, e) => SilmeAkisi(), 88);
            ButonEkle("Bilgi Göster", SvgIkonlar.Bilgi, (s, e) => SeciliKaydinBilgisiniGoster(), 125);
            ButonEkle("Yazdır / PDF", SvgIkonlar.YazdirPdf, (s, e) => BaskiOnizlemeAc(), 128);
            ButonEkle("Excel'e Aktar", SvgIkonlar.Excel, (s, e) => ExceleAktar(), 130);
            ButonEkle("Yenile", SvgIkonlar.Yenile, (s, e) => Yenile(), 96);

            // Dock sırası: Fill önce, Top olanlar alttan üste doğru eklenir.
            Controls.Add(Grid);
            Controls.Add(_aracCubugu);
            Controls.Add(_ozetPaneli);
            Controls.Add(baslikPaneli);

            Load += (s, e) =>
            {
                _baslikEtiketi.Text = Baslik;
                _altBaslikEtiketi.Text = AltBaslik;
                KolonlariOlustur();
                Yenile();
            };
        }

        // ====================== ALT SINIFLARIN DOLDURACAĞI ÜYELER ======================
        protected abstract string Baslik { get; }
        protected virtual string AltBaslik => "Kayıtları filtreleyebilir, çift tıklayarak düzenleyebilir veya PDF/Excel çıktısı alabilirsiniz.";
        protected abstract List<T> VerileriGetir();
        protected abstract void KolonlariOlustur();
        protected abstract bool YeniKayitEkle();
        protected abstract bool KayitDuzenle(T kayit);
        protected abstract void KayitSil(T kayit);

        // [ÇOK BİÇİMLİLİK] Alt sınıflar kendi özet kartlarını üretir.
        protected virtual IEnumerable<OzetKartBilgisi> OzetKartlariniOlustur(List<T> kayitlar)
            => Array.Empty<OzetKartBilgisi>();

        // ============================ ORTAK DAVRANIŞLAR ============================
        protected T SeciliKayit => GridGorunumu.GetFocusedRow() as T;

        public void Yenile()
        {
            int odakSatir = GridGorunumu.FocusedRowHandle;
            List<T> liste = VerileriGetir();
            Grid.DataSource = liste;
            GridGorunumu.RefreshData();
            GridGorunumu.FocusedRowHandle = odakSatir;

            var kartlar = OzetKartlariniOlustur(liste).ToList();
            _ozetPaneli.Visible = kartlar.Count > 0;
            _ozetPaneli.KartlariGuncelle(kartlar);

            VeriDegisti?.Invoke();
        }

        protected SimpleButton ButonEkle(string metin, SvgImage ikon, EventHandler tiklama, int genislik = 120)
        {
            var buton = new SimpleButton
            {
                Text = metin,
                Width = genislik,
                Height = 34,
                Margin = new Padding(0, 2, 8, 2),
                Cursor = Cursors.Hand
            };
            buton.ImageOptions.SvgImage = ikon;
            buton.ImageOptions.SvgImageSize = new Size(16, 16);
            buton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
            buton.Appearance.Font = new Font("Segoe UI Semibold", 9f);
            buton.Click += tiklama;
            _aracCubugu.Controls.Add(buton);
            return buton;
        }

        protected GridColumn KolonEkle(string alanAdi, string baslik, int genislik = 100,
                                       FormatType formatTipi = FormatType.None, string format = null)
        {
            GridColumn kolon = GridGorunumu.Columns.AddVisible(alanAdi, baslik);
            kolon.Width = genislik;
            if (formatTipi != FormatType.None)
            {
                kolon.DisplayFormat.FormatType = formatTipi;
                kolon.DisplayFormat.FormatString = format;
            }
            return kolon;
        }

        protected void ToplamEkle(GridColumn kolon, SummaryItemType tip, string format)
        {
            GridGorunumu.OptionsView.ShowFooter = true;
            kolon.Summary.Add(tip, kolon.FieldName, format);
        }

        // Grid hücrelerinde modern renkli yuvarlak rozet (pill badge) çizen yardımcı metot
        protected static void RozetCiz(RowCellCustomDrawEventArgs e, string metin, Color arkaPlan, Color yaziRengi)
        {
            e.Appearance.DrawBackground(e.Cache, e.Bounds);

            Graphics g = e.Graphics;
            SmoothingMode eskiMod = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var font = new Font("Segoe UI Semibold", 8.5f);
            SizeF metinBoyut = g.MeasureString(metin, font);
            int rozetGenislik = Math.Min(e.Bounds.Width - 8, (int)metinBoyut.Width + 20);
            int rozetYukseklik = 22;
            int x = e.Bounds.X + 6;
            int y = e.Bounds.Y + (e.Bounds.Height - rozetYukseklik) / 2;

            var rect = new Rectangle(x, y, Math.Max(40, rozetGenislik), rozetYukseklik);
            using (GraphicsPath yol = OzetKartPaneli.YuvarlakDikdortgen(rect, 11))
            using (var firca = new SolidBrush(arkaPlan))
            using (var kalem = new Pen(Color.FromArgb(60, yaziRengi), 1f))
            {
                g.FillPath(firca, yol);
                g.DrawPath(kalem, yol);
            }

            using (var yaziFirca = new SolidBrush(yaziRengi))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(metin, font, yaziFirca, rect, sf);
            }

            g.SmoothingMode = eskiMod;
            e.Handled = true;
        }

        protected void GuvenliCalistir(Action islem)
        {
            try
            {
                islem();
            }
            catch (Exception ex) when (ex is IsKuraliException || ex is ArgumentException || ex is InvalidOperationException)
            {
                XtraMessageBox.Show(this, ex.Message, "İş Kuralı / Doğrulama Uyarısı",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected bool KayitSeciliMi()
        {
            if (SeciliKayit != null) return true;
            XtraMessageBox.Show(this, "Lütfen önce listeden bir kayıt seçiniz.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void YeniKayitAkisi()
        {
            GuvenliCalistir(() =>
            {
                if (YeniKayitEkle()) Yenile();
            });
        }

        private void DuzenlemeAkisi()
        {
            if (!KayitSeciliMi()) return;
            GuvenliCalistir(() =>
            {
                if (KayitDuzenle(SeciliKayit)) Yenile();
            });
        }

        private void SilmeAkisi()
        {
            if (!KayitSeciliMi()) return;
            T kayit = SeciliKayit;

            if (XtraMessageBox.Show(this, $"Seçili kaydı silmek istediğinize emin misiniz?\n\n{kayit.BilgiGetir()}",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            GuvenliCalistir(() =>
            {
                KayitSil(kayit);
                Yenile();
            });
        }

        // [ÇOK BİÇİMLİLİK] T; Hasta, Doktor veya Randevu olabilir -> BilgiGetir() farklı çıktı üretir.
        private void SeciliKaydinBilgisiniGoster()
        {
            if (!KayitSeciliMi()) return;
            IBilgiGosterilebilir kayit = SeciliKayit;
            XtraMessageBox.Show(this, kayit.BilgiGetir(), $"{kayit.GetType().Name} Özeti (Çok Biçimlilik)",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // DevExpress yerleşik Ribbon Baskı Önizleme ve PDF Dışa Aktarma penceresi
        private void BaskiOnizlemeAc()
        {
            GuvenliCalistir(() => Grid.ShowRibbonPrintPreview());
        }

        private void ExceleAktar()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"{Baslik} {DateTime.Now:yyyy-MM-dd}.xlsx"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            GuvenliCalistir(() =>
            {
                Grid.ExportToXlsx(dialog.FileName);
                XtraMessageBox.Show(this, "Liste Excel dosyasına başarıyla aktarıldı.", "Bilgi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }
    }
}
