using System.ComponentModel;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Base;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;
using KlinikTakip.UI.Forms;

namespace KlinikTakip.UI.Controls
{
    // [KALITIM] BaseListeControl<Hasta>'dan türer: Grid, KPI kartları, araç çubuğu,
    // düzenleme, silme onayı, PDF ve Excel'e aktarma özellikleri HAZIR gelir.
    // [ÇOK BİÇİMLİLİK] Sadece hastaya özel kısımlar override edilir.
    [DesignerCategory("Code")]
    public class HastaListeControl : BaseListeControl<Hasta>
    {
        public HastaListeControl()
        {
            GridGorunumu.CustomDrawCell += HucreCiz;
        }

        protected override string Baslik => "Hasta Yönetimi";
        protected override string AltBaslik => "Kayıtlı hastaların kimlik, kan grubu, sigorta indirim oranı ve alerji bilgileri.";

        protected override List<Hasta> VerileriGetir() => ServisFabrikasi.HastaServisi.GetAll();

        protected override IEnumerable<OzetKartBilgisi> OzetKartlariniOlustur(List<Hasta> kayitlar)
        {
            int toplam = kayitlar.Count;
            int sgk = kayitlar.Count(h => h.SigortaTuru == SigortaTuru.SGK);
            int ozel = kayitlar.Count(h => h.SigortaTuru == SigortaTuru.OzelSigorta);
            int alerjili = kayitlar.Count(h => !string.IsNullOrWhiteSpace(h.Alerjiler));

            yield return new OzetKartBilgisi("Toplam Hasta", toplam.ToString(), "Aktif hasta kaydı", Color.FromArgb(37, 99, 235));
            yield return new OzetKartBilgisi("SGK Kapsamında", sgk.ToString(), "%80 muayene indirimi", Color.FromArgb(22, 163, 74));
            yield return new OzetKartBilgisi("Özel Sigortalı", ozel.ToString(), "%50 muayene indirimi", Color.FromArgb(14, 165, 233));
            yield return new OzetKartBilgisi("Alerji Kaydı Olan", alerjili.ToString(), "Dikkat gerektiren hasta", Color.FromArgb(217, 119, 6));
        }

        protected override void KolonlariOlustur()
        {
            var noKolonu = KolonEkle(nameof(Hasta.Id), "No", 50);
            KolonEkle(nameof(Hasta.TcKimlikNo), "TC Kimlik No", 115);
            KolonEkle(nameof(Hasta.Ad), "Ad", 105);
            KolonEkle(nameof(Hasta.Soyad), "Soyad", 105);
            KolonEkle(nameof(Hasta.DogumTarihi), "Doğum Tarihi", 100, FormatType.DateTime, "dd.MM.yyyy");
            KolonEkle(nameof(Hasta.Yas), "Yaş", 55);
            KolonEkle(nameof(Hasta.Telefon), "Telefon", 115);
            KolonEkle(nameof(Hasta.KanGrubuMetni), "Kan Grubu", 85);
            KolonEkle(nameof(Hasta.SigortaTuru), "Sigorta", 110);
            KolonEkle(nameof(Hasta.IndirimOrani), "İndirim", 75, FormatType.Numeric, "P0");
            KolonEkle(nameof(Hasta.Alerjiler), "Alerjiler", 150);

            ToplamEkle(noKolonu, SummaryItemType.Count, "Toplam: {0} hasta");
        }

        protected override bool YeniKayitEkle()
        {
            using var form = new HastaKayitForm();
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool KayitDuzenle(Hasta kayit)
        {
            using var form = new HastaKayitForm(kayit);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void KayitSil(Hasta kayit) => ServisFabrikasi.HastaServisi.Sil(kayit.Id);

        private void HucreCiz(object sender, RowCellCustomDrawEventArgs e)
        {
            if (e.RowHandle < 0 || e.Column.FieldName != nameof(Hasta.SigortaTuru)) return;
            if (GridGorunumu.GetRow(e.RowHandle) is not Hasta hasta) return;

            switch (hasta.SigortaTuru)
            {
                case SigortaTuru.SGK:
                    RozetCiz(e, "SGK (%80)", Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61));
                    break;
                case SigortaTuru.OzelSigorta:
                    RozetCiz(e, "Özel Sigorta", Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161));
                    break;
                default:
                    RozetCiz(e, "Sigortasız", Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105));
                    break;
            }
        }
    }
}
