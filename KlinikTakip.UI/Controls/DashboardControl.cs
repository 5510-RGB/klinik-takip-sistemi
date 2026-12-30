using System.ComponentModel;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Controls
{
    // =====================================================================
    // DevExpress DASHBOARD bileşeni.
    // Dashboard tamamen KOD ile oluşturulur:
    //   - Kart (Card)      : Toplam gelir, randevu sayısı, farklı hasta
    //   - Grafik (Chart)   : Aylara ve randevu türüne göre gelir
    //   - Pasta (Pie)      : Branş dağılımı ve durum dağılımı
    //   - Tablo (Grid)     : Doktor performansı
    //   - Filtre (ComboBox): Branşa göre tüm paneli canlı filtreleme
    // =====================================================================
    [DesignerCategory("Code")]
    public class DashboardControl : XtraUserControl
    {
        private readonly DashboardViewer _viewer;

        public DashboardControl()
        {
            Dock = DockStyle.Fill;
            Padding = new Padding(8, 4, 8, 8);

            _viewer = new DashboardViewer { Dock = DockStyle.Fill };

            var ustPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 56,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                Padding = new Padding(12, 6, 12, 6)
            };

            var baslik = new LabelControl
            {
                Text = "Klinik Performans ve Analitik Paneli",
                Location = new Point(12, 6)
            };
            baslik.Appearance.Font = new Font("Segoe UI", 15f, FontStyle.Bold);

            var altBaslik = new LabelControl
            {
                Text = "Branş filtresini kullanarak tüm grafikleri eşzamanlı filtreleyebilirsiniz (veriler çok biçimli UcretHesapla() üzerinden beslenir).",
                Location = new Point(13, 32)
            };
            altBaslik.Appearance.Font = new Font("Segoe UI", 9f);
            altBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);

            var yenileButonu = new SimpleButton
            {
                Text = "Verileri Yenile",
                Width = 145,
                Height = 34,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(ustPanel.Width - 160, 11),
                Cursor = Cursors.Hand
            };
            yenileButonu.ImageOptions.SvgImage = SvgIkonlar.Yenile;
            yenileButonu.ImageOptions.SvgImageSize = new Size(16, 16);
            yenileButonu.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
            yenileButonu.Appearance.Font = new Font("Segoe UI Semibold", 9f);
            yenileButonu.Click += (s, e) => DashboardOlustur();

            ustPanel.Controls.Add(baslik);
            ustPanel.Controls.Add(altBaslik);
            ustPanel.Controls.Add(yenileButonu);

            Controls.Add(_viewer);
            Controls.Add(ustPanel);

            Load += (s, e) => DashboardOlustur();
        }

        public void DashboardOlustur()
        {
            var veri = ServisFabrikasi.RandevuServisi.RaporVerisiGetir();

            var dashboard = new Dashboard();
            dashboard.Title.Text = "Klinik Performans Özeti";
            dashboard.Title.Visible = false;

            var veriKaynagi = new DashboardObjectDataSource("Randevu Verileri") { DataSource = veri };
            dashboard.DataSources.Add(veriKaynagi);

            var bransFiltresi = new ComboBoxDashboardItem { Name = "Branş Filtresi", DataSource = veriKaynagi };
            bransFiltresi.FilterDimensions.Add(new Dimension("Brans"));

            var kartlar = new CardDashboardItem { Name = "Genel Özet", DataSource = veriKaynagi };
            kartlar.Cards.Add(new Card(ParaOlcusu("Toplam Gelir")));
            kartlar.Cards.Add(new Card(new Measure("Id", SummaryType.Count) { Name = "Randevu Sayısı" }));
            kartlar.Cards.Add(new Card(new Measure("HastaAdSoyad", SummaryType.CountDistinct) { Name = "Farklı Hasta" }));

            var grafik = new ChartDashboardItem { Name = "Aylara ve Randevu Türüne Göre Gelir", DataSource = veriKaynagi };
            var ayBoyutu = new Dimension("Tarih") { DateTimeGroupInterval = DateTimeGroupInterval.MonthYear };
            grafik.Arguments.Add(ayBoyutu);
            grafik.SeriesDimensions.Add(new Dimension("RandevuTuru"));
            grafik.Panes.Add(new ChartPane());
            grafik.Panes[0].Series.Add(new SimpleSeries(SimpleSeriesType.StackedBar) { Value = ParaOlcusu("Gelir") });

            var bransPasta = new PieDashboardItem { Name = "Branşlara Göre Randevu Dağılımı", DataSource = veriKaynagi };
            bransPasta.Arguments.Add(new Dimension("Brans"));
            bransPasta.Values.Add(new Measure("Id", SummaryType.Count) { Name = "Randevu" });

            var durumPasta = new PieDashboardItem { Name = "Randevu Durumları", DataSource = veriKaynagi };
            durumPasta.Arguments.Add(new Dimension("Durum"));
            durumPasta.Values.Add(new Measure("Id", SummaryType.Count) { Name = "Adet" });
            durumPasta.PieType = PieType.Donut;

            var doktorTablosu = new GridDashboardItem { Name = "Doktor Performansı", DataSource = veriKaynagi };
            doktorTablosu.Columns.Add(new GridDimensionColumn(new Dimension("DoktorAdSoyad") { Name = "Doktor" }));
            doktorTablosu.Columns.Add(new GridDimensionColumn(new Dimension("Brans") { Name = "Branş" }));
            doktorTablosu.Columns.Add(new GridMeasureColumn(new Measure("Id", SummaryType.Count) { Name = "Randevu Sayısı" }));
            doktorTablosu.Columns.Add(new GridMeasureColumn(ParaOlcusu("Toplam Gelir")));

            dashboard.Items.AddRange(bransFiltresi, kartlar, grafik, bransPasta, durumPasta, doktorTablosu);
            dashboard.RebuildLayout();

            _viewer.Dashboard = dashboard;
        }

        private static Measure ParaOlcusu(string ad)
        {
            var olcu = new Measure("Ucret", SummaryType.Sum) { Name = ad };
            olcu.NumericFormat.FormatType = DataItemNumericFormatType.Currency;
            olcu.NumericFormat.CurrencyCultureName = "tr-TR";
            return olcu;
        }
    }
}
