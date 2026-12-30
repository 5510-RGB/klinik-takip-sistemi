using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Skins;

namespace KlinikTakip.UI.Controls
{
    public sealed record OzetKartBilgisi(string Baslik, string Deger, string AltBilgi, Color VurguRengi);

    // Liste ekranlarının üst kısmında özet KPI kartlarını modern, yuvarlatılmış
    // köşeli ve açık/koyu temaya uyumlu olarak çizen özel bileşen.
    [DesignerCategory("Code")]
    internal sealed class OzetKartPaneli : Control
    {
        private List<OzetKartBilgisi> _kartlar = new();

        public OzetKartPaneli()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);
            Height = 92;
            Dock = DockStyle.Top;
            UserLookAndFeel.Default.StyleChanged += (s, e) => Invalidate();
        }

        public void KartlariGuncelle(IEnumerable<OzetKartBilgisi> kartlar)
        {
            _kartlar = kartlar?.ToList() ?? new List<OzetKartBilgisi>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
            Color pencereArkaPlan = currentSkin.TranslateColor(SystemColors.Control);
            bool koyuTema = pencereArkaPlan.GetBrightness() < 0.35f;

            using (var arkaFirca = new SolidBrush(pencereArkaPlan))
                g.FillRectangle(arkaFirca, ClientRectangle);

            if (_kartlar.Count == 0) return;

            Color kartArkaPlan = koyuTema ? Color.FromArgb(38, 41, 48) : Color.White;
            Color kenarlikRengi = koyuTema ? Color.FromArgb(62, 68, 80) : Color.FromArgb(226, 232, 240);
            Color baslikRengi = koyuTema ? Color.FromArgb(165, 175, 190) : Color.FromArgb(100, 116, 139);
            Color degerRengi = koyuTema ? Color.FromArgb(245, 247, 250) : Color.FromArgb(15, 23, 42);
            Color altBilgiRengi = koyuTema ? Color.FromArgb(140, 150, 168) : Color.FromArgb(100, 116, 139);

            int disBosluk = 12;
            int aralik = 12;
            int toplamGenislik = Width - disBosluk * 2 - aralik * (_kartlar.Count - 1);
            int kartGenislik = Math.Max(140, toplamGenislik / _kartlar.Count);
            int kartYukseklik = Height - 14;

            using var baslikFont = new Font("Segoe UI Semibold", 8.75f);
            using var degerFont = new Font("Segoe UI", 16f, FontStyle.Bold);
            using var altFont = new Font("Segoe UI", 8.25f);
            using var kartFirca = new SolidBrush(kartArkaPlan);
            using var kenarlikKalem = new Pen(kenarlikRengi, 1f);
            using var baslikFirca = new SolidBrush(baslikRengi);
            using var degerFirca = new SolidBrush(degerRengi);
            using var altFirca = new SolidBrush(altBilgiRengi);

            for (int i = 0; i < _kartlar.Count; i++)
            {
                var kart = _kartlar[i];
                int x = disBosluk + i * (kartGenislik + aralik);
                var rect = new Rectangle(x, 6, kartGenislik, kartYukseklik);

                using GraphicsPath yol = YuvarlakDikdortgen(rect, 10);
                g.FillPath(kartFirca, yol);
                g.DrawPath(kenarlikKalem, yol);

                // Sol vurgu şeridi
                var vurguRect = new Rectangle(rect.X + 10, rect.Y + 14, 4, rect.Height - 28);
                using (var vurguYol = YuvarlakDikdortgen(vurguRect, 2))
                using (var vurguFirca = new SolidBrush(kart.VurguRengi))
                {
                    g.FillPath(vurguFirca, vurguYol);
                }

                // Sağ üst hafif renkli nokta rozeti
                using (var rozetFirca = new SolidBrush(Color.FromArgb(koyuTema ? 55 : 28, kart.VurguRengi)))
                {
                    g.FillEllipse(rozetFirca, rect.Right - 30, rect.Y + 12, 16, 16);
                }
                using (var noktaFirca = new SolidBrush(kart.VurguRengi))
                {
                    g.FillEllipse(noktaFirca, rect.Right - 25, rect.Y + 17, 6, 6);
                }

                g.DrawString(kart.Baslik.ToUpperInvariant(), baslikFont, baslikFirca, rect.X + 22, rect.Y + 10);
                g.DrawString(kart.Deger, degerFont, degerFirca, rect.X + 20, rect.Y + 26);
                g.DrawString(kart.AltBilgi, altFont, altFirca, rect.X + 22, rect.Bottom - 21);
            }
        }

        internal static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
        {
            var path = new GraphicsPath();
            int cap = yaricap * 2;
            if (cap > r.Width) cap = r.Width;
            if (cap > r.Height) cap = r.Height;

            path.AddArc(r.X, r.Y, cap, cap, 180, 90);
            path.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            path.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            path.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
