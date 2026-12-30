using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace KlinikTakip.UI.Helpers
{
    // DevExpress SVG ikon üreticisi.
    // DevExpress'in yerleşik tema sınıfları (.Blue, .Green, .Red, .Yellow, .Black)
    // kullanıldığı için açık/koyu tema değiştiğinde ikon renkleri otomatik uyum sağlar.
    internal static class SvgIkonlar
    {
        private static SvgImage Olustur(string icerik)
        {
            string svg =
                "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24'>" +
                "<style>" +
                ".Black{fill:none;stroke:#374151;stroke-width:2;stroke-linecap:round;stroke-linejoin:round;}" +
                ".Blue{fill:none;stroke:#2563EB;stroke-width:2;stroke-linecap:round;stroke-linejoin:round;}" +
                ".Green{fill:none;stroke:#16A34A;stroke-width:2;stroke-linecap:round;stroke-linejoin:round;}" +
                ".Red{fill:none;stroke:#DC2626;stroke-width:2;stroke-linecap:round;stroke-linejoin:round;}" +
                ".Yellow{fill:none;stroke:#D97706;stroke-width:2;stroke-linecap:round;stroke-linejoin:round;}" +
                "</style>" +
                icerik +
                "</svg>";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(svg));
            return SvgImage.FromStream(ms);
        }

        public static SvgImage Dashboard { get; } = Olustur(
            "<rect x='3' y='3' width='7' height='9' rx='1.5' class='Blue'/>" +
            "<rect x='14' y='3' width='7' height='5' rx='1.5' class='Green'/>" +
            "<rect x='14' y='12' width='7' height='9' rx='1.5' class='Blue'/>" +
            "<rect x='3' y='16' width='7' height='5' rx='1.5' class='Yellow'/>");

        public static SvgImage Hasta { get; } = Olustur(
            "<circle cx='12' cy='8' r='4' class='Blue'/>" +
            "<path d='M4 20c0-4 3.6-7 8-7s8 3 8 7' class='Blue'/>");

        public static SvgImage Doktor { get; } = Olustur(
            "<path d='M4.8 2.3A.3.3 0 1 0 5 2H4a2 2 0 0 0-2 2v5a6 6 0 0 0 6 6v0a6 6 0 0 0 6-6V4a2 2 0 0 0-2-2h-1a.2.2 0 1 0 .3.3' class='Green'/>" +
            "<path d='M8 15v1a6 6 0 0 0 6 6v0a6 6 0 0 0 6-6v-4' class='Green'/>" +
            "<circle cx='20' cy='10' r='2' class='Blue'/>");

        public static SvgImage Randevu { get; } = Olustur(
            "<rect x='3' y='4' width='18' height='18' rx='2' class='Blue'/>" +
            "<line x1='16' y1='2' x2='16' y2='6' class='Blue'/>" +
            "<line x1='8' y1='2' x2='8' y2='6' class='Blue'/>" +
            "<line x1='3' y1='10' x2='21' y2='10' class='Blue'/>" +
            "<path d='M9 16l2 2 4-4' class='Green'/>");

        public static SvgImage Mimari { get; } = Olustur(
            "<rect x='8' y='2' width='8' height='5' rx='1' class='Blue'/>" +
            "<rect x='2' y='17' width='8' height='5' rx='1' class='Green'/>" +
            "<rect x='14' y='17' width='8' height='5' rx='1' class='Yellow'/>" +
            "<path d='M12 7v5M6 17v-5h12v5' class='Black'/>");

        public static SvgImage CokBicimlilik { get; } = Olustur(
            "<polyline points='16 3 21 3 21 8' class='Blue'/>" +
            "<line x1='4' y1='20' x2='21' y2='3' class='Blue'/>" +
            "<polyline points='21 16 21 21 16 21' class='Green'/>" +
            "<line x1='15' y1='15' x2='21' y2='21' class='Green'/>" +
            "<line x1='4' y1='4' x2='9' y2='9' class='Black'/>");

        public static SvgImage Ekle { get; } = Olustur(
            "<circle cx='12' cy='12' r='9' class='Green'/>" +
            "<line x1='12' y1='8' x2='12' y2='16' class='Green'/>" +
            "<line x1='8' y1='12' x2='16' y2='12' class='Green'/>");

        public static SvgImage Duzenle { get; } = Olustur(
            "<path d='M12 20h9' class='Blue'/>" +
            "<path d='M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z' class='Blue'/>");

        public static SvgImage Sil { get; } = Olustur(
            "<polyline points='3 6 5 6 21 6' class='Red'/>" +
            "<path d='M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2' class='Red'/>");

        public static SvgImage Yenile { get; } = Olustur(
            "<polyline points='23 4 23 10 17 10' class='Blue'/>" +
            "<polyline points='1 20 1 14 7 14' class='Blue'/>" +
            "<path d='M3.5 9a9 9 0 0 1 14.8-3.3L23 10M1 14l4.7 4.3A9 9 0 0 0 20.5 15' class='Blue'/>");

        public static SvgImage Bilgi { get; } = Olustur(
            "<circle cx='12' cy='12' r='9' class='Blue'/>" +
            "<line x1='12' y1='16' x2='12' y2='12' class='Blue'/>" +
            "<line x1='12' y1='8' x2='12.01' y2='8' class='Blue'/>");

        public static SvgImage YazdirPdf { get; } = Olustur(
            "<polyline points='6 9 6 2 18 2 18 9' class='Black'/>" +
            "<path d='M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2' class='Black'/>" +
            "<rect x='6' y='14' width='12' height='8' class='Blue'/>");

        public static SvgImage Excel { get; } = Olustur(
            "<path d='M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z' class='Green'/>" +
            "<polyline points='14 2 14 8 20 8' class='Green'/>" +
            "<line x1='9' y1='13' x2='15' y2='18' class='Green'/>" +
            "<line x1='15' y1='13' x2='9' y2='18' class='Green'/>");

        public static SvgImage Tamamla { get; } = Olustur(
            "<path d='M22 11.08V12a10 10 0 1 1-5.93-9.14' class='Green'/>" +
            "<polyline points='22 4 12 14.01 9 11.01' class='Green'/>");

        public static SvgImage Iptal { get; } = Olustur(
            "<circle cx='12' cy='12' r='9' class='Red'/>" +
            "<line x1='15' y1='9' x2='9' y2='15' class='Red'/>" +
            "<line x1='9' y1='9' x2='15' y2='15' class='Red'/>");

        public static SvgImage Sifirla { get; } = Olustur(
            "<path d='M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8' class='Yellow'/>" +
            "<polyline points='3 3 3 8 8 8' class='Yellow'/>");
    }
}
