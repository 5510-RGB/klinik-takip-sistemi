using System.ComponentModel;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Base;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.UI.Forms;

namespace KlinikTakip.UI.Controls
{
    // [KALITIM] BaseListeControl<Doktor>'dan türer.
    // [ÇOK BİÇİMLİLİK] Doktor ekranına özel KPI kartları, kolonlar ve işlemler override edilir.
    [DesignerCategory("Code")]
    public class DoktorListeControl : BaseListeControl<Doktor>
    {
        public DoktorListeControl()
        {
            GridGorunumu.CustomDrawCell += HucreCiz;
        }

        protected override string Baslik => "Doktor Kadrosu";
        protected override string AltBaslik => "Poliklinik hekimleri, uzmanlık branşları ve standart muayene ücretleri.";

        protected override List<Doktor> VerileriGetir() => ServisFabrikasi.DoktorServisi.GetAll();

        protected override IEnumerable<OzetKartBilgisi> OzetKartlariniOlustur(List<Doktor> kayitlar)
        {
            int toplam = kayitlar.Count;
            int bransSayisi = kayitlar.Select(d => d.Brans).Distinct().Count();
            decimal ortUcret = toplam > 0 ? kayitlar.Average(d => d.MuayeneUcreti) : 0m;
            decimal enYuksek = toplam > 0 ? kayitlar.Max(d => d.MuayeneUcreti) : 0m;

            yield return new OzetKartBilgisi("Toplam Hekim", toplam.ToString(), "Aktif görevde", Color.FromArgb(22, 163, 74));
            yield return new OzetKartBilgisi("Aktif Branş", bransSayisi.ToString(), "Farklı poliklinik", Color.FromArgb(37, 99, 235));
            yield return new OzetKartBilgisi("Ortalama Ücret", $"{ortUcret:C0}", "Baz muayene ücreti", Color.FromArgb(139, 92, 246));
            yield return new OzetKartBilgisi("En Yüksek Ücret", $"{enYuksek:C0}", "Kıdemli uzman ücreti", Color.FromArgb(217, 119, 6));
        }

        protected override void KolonlariOlustur()
        {
            var noKolonu = KolonEkle(nameof(Doktor.Id), "No", 50);
            KolonEkle(nameof(Doktor.Unvan), "Ünvan", 85);
            KolonEkle(nameof(Doktor.Ad), "Ad", 105);
            KolonEkle(nameof(Doktor.Soyad), "Soyad", 105);
            var bransKolonu = KolonEkle(nameof(Doktor.BransAdi), "Branş", 145);
            KolonEkle(nameof(Doktor.TcKimlikNo), "TC Kimlik No", 115);
            KolonEkle(nameof(Doktor.Telefon), "Telefon", 115);
            KolonEkle(nameof(Doktor.Yas), "Yaş", 55);
            var ucretKolonu = KolonEkle(nameof(Doktor.MuayeneUcreti), "Muayene Ücreti", 120, FormatType.Numeric, "c2");

            ToplamEkle(noKolonu, SummaryItemType.Count, "Toplam: {0} doktor");
            ToplamEkle(ucretKolonu, SummaryItemType.Average, "Ort: {0:c2}");
            bransKolonu.SortIndex = 0;
        }

        protected override bool YeniKayitEkle()
        {
            using var form = new DoktorKayitForm();
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool KayitDuzenle(Doktor kayit)
        {
            using var form = new DoktorKayitForm(kayit);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void KayitSil(Doktor kayit) => ServisFabrikasi.DoktorServisi.Sil(kayit.Id);

        private void HucreCiz(object sender, RowCellCustomDrawEventArgs e)
        {
            if (e.RowHandle < 0 || e.Column.FieldName != nameof(Doktor.BransAdi)) return;
            if (GridGorunumu.GetRow(e.RowHandle) is not Doktor doktor) return;

            RozetCiz(e, doktor.BransAdi, Color.FromArgb(238, 242, 255), Color.FromArgb(67, 56, 202));
        }
    }
}
