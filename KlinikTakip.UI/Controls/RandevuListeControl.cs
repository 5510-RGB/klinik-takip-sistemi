using System.ComponentModel;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;
using KlinikTakip.UI.Forms;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Controls
{
    // =====================================================================
    // [KALITIM] BaseListeControl<Randevu>'dan türer.
    //
    // [ÇOK BİÇİMLİLİK — Sunumda gösterilecek en önemli nokta!]
    // Grid'in veri kaynağı List<Randevu> (soyut tip). İçinde Muayene, Kontrol
    // ve Acil randevular bir arada bulunur. "Ücret", "Tür" ve "Süre" kolonları
    // her satırda o satırdaki nesnenin KENDİ override edilmiş metodunu çalıştırır.
    // =====================================================================
    [DesignerCategory("Code")]
    public class RandevuListeControl : BaseListeControl<Randevu>
    {
        public RandevuListeControl()
        {
            ButonEkle("Tamamla", SvgIkonlar.Tamamla, (s, e) => DurumDegistir(id => ServisFabrikasi.RandevuServisi.Tamamla(id)), 112);
            ButonEkle("İptal Et", SvgIkonlar.Iptal, (s, e) => DurumDegistir(id => ServisFabrikasi.RandevuServisi.IptalEt(id)), 108);

            GridGorunumu.RowStyle += SatirRenklendir;
            GridGorunumu.CustomDrawCell += HucreCiz;
        }

        protected override string Baslik => "Randevu Planlama ve Takip";
        protected override string AltBaslik => "Muayene, Kontrol ve Acil randevular — ücret ve süreler çok biçimlilik (override) ile türe göre hesaplanır.";

        protected override List<Randevu> VerileriGetir() => ServisFabrikasi.RandevuServisi.GetAll();

        protected override IEnumerable<OzetKartBilgisi> OzetKartlariniOlustur(List<Randevu> kayitlar)
        {
            int toplam = kayitlar.Count;
            int bekleyen = kayitlar.Count(r => r.Durum == RandevuDurumu.Bekliyor);
            int acil = kayitlar.OfType<AcilRandevu>().Count();
            decimal gelir = kayitlar.Where(r => r.Durum != RandevuDurumu.IptalEdildi).Sum(r => r.UcretHesapla());

            yield return new OzetKartBilgisi("Toplam Randevu", toplam.ToString(), "Tüm kayıtlar", Color.FromArgb(37, 99, 235));
            yield return new OzetKartBilgisi("Bekleyen", bekleyen.ToString(), "Aktif randevular", Color.FromArgb(217, 119, 6));
            yield return new OzetKartBilgisi("Acil Başvuru", acil.ToString(), "30 dk / öncelikli", Color.FromArgb(220, 38, 38));
            yield return new OzetKartBilgisi("Toplam Gelir", $"{gelir:C0}", "İptaller hariç net tutar", Color.FromArgb(22, 163, 74));
        }

        protected override void KolonlariOlustur()
        {
            var noKolonu = KolonEkle(nameof(Randevu.Id), "No", 50);
            var tarihKolonu = KolonEkle(nameof(Randevu.Tarih), "Tarih / Saat", 125, FormatType.DateTime, "dd.MM.yyyy HH:mm");
            KolonEkle(nameof(Randevu.RandevuTuru), "Tür", 95);           // [ÇOK BİÇİMLİLİK] abstract property
            KolonEkle(nameof(Randevu.SureMetni), "Süre", 65);            // [ÇOK BİÇİMLİLİK] virtual Sure
            KolonEkle(nameof(Randevu.HastaAdSoyad), "Hasta", 140);
            KolonEkle(nameof(Randevu.DoktorAdSoyad), "Doktor", 170);
            KolonEkle(nameof(Randevu.Brans), "Branş", 115);
            KolonEkle(nameof(Randevu.DurumAciklamasi), "Durum", 110);
            var ucretKolonu = KolonEkle(nameof(Randevu.Ucret), "Ücret", 105, FormatType.Numeric, "c2"); // [ÇOK BİÇİMLİLİK]
            KolonEkle(nameof(Randevu.Notlar), "Notlar", 160);

            tarihKolonu.SortOrder = ColumnSortOrder.Descending;
            ToplamEkle(noKolonu, SummaryItemType.Count, "{0} randevu");
            ToplamEkle(ucretKolonu, SummaryItemType.Sum, "Toplam: {0:c2}");
        }

        protected override bool YeniKayitEkle()
        {
            using var form = new RandevuKayitForm();
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool KayitDuzenle(Randevu kayit)
        {
            using var form = new RandevuKayitForm(kayit);
            return form.ShowDialog(this) == DialogResult.OK;
        }

        protected override void KayitSil(Randevu kayit) => ServisFabrikasi.RandevuServisi.Sil(kayit.Id);

        private void DurumDegistir(Action<int> islem)
        {
            if (!KayitSeciliMi()) return;
            GuvenliCalistir(() =>
            {
                islem(SeciliKayit.Id);
                Yenile();
            });
        }

        private void SatirRenklendir(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;
            if (GridGorunumu.GetRow(e.RowHandle) is not Randevu randevu) return;

            if (randevu.Durum == RandevuDurumu.IptalEdildi)
            {
                e.Appearance.ForeColor = Color.FromArgb(148, 163, 184);
                e.Appearance.FontStyleDelta = FontStyle.Strikeout;
            }
            else if (randevu is AcilRandevu && randevu.Durum == RandevuDurumu.Bekliyor)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 242, 242);
            }
        }

        // Randevu Türü ve Durum kolonlarını modern renkli rozet (pill badge) olarak çizer
        private void HucreCiz(object sender, RowCellCustomDrawEventArgs e)
        {
            if (e.RowHandle < 0) return;
            if (GridGorunumu.GetRow(e.RowHandle) is not Randevu randevu) return;

            if (e.Column.FieldName == nameof(Randevu.RandevuTuru))
            {
                if (randevu is AcilRandevu acil)
                    RozetCiz(e, $"Acil (S{acil.AciliyetSeviyesi})", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28));
                else if (randevu is KontrolRandevusu)
                    RozetCiz(e, "Kontrol", Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161));
                else
                    RozetCiz(e, "Muayene", Color.FromArgb(238, 242, 255), Color.FromArgb(67, 56, 202));
            }
            else if (e.Column.FieldName == nameof(Randevu.DurumAciklamasi))
            {
                switch (randevu.Durum)
                {
                    case RandevuDurumu.Tamamlandi:
                        RozetCiz(e, "Tamamlandı", Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61));
                        break;
                    case RandevuDurumu.IptalEdildi:
                        RozetCiz(e, "İptal Edildi", Color.FromArgb(241, 245, 249), Color.FromArgb(100, 116, 139));
                        break;
                    default:
                        RozetCiz(e, "Bekliyor", Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9));
                        break;
                }
            }
        }
    }
}
