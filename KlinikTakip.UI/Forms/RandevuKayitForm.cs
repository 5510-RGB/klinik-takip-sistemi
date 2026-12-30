using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KlinikTakip.Business.Concrete;
using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Forms
{
    // =====================================================================
    // [KALITIM] BaseKayitForm'dan türer.
    // [ÇOK BİÇİMLİLİK] Seçilen türe göre RandevuFabrikasi'ndan soyut "Randevu"
    // döner; UcretHesapla() ve Sure her türde farklı sonuç üretir.
    // Ayrıca bekleyen randevuların tarih/tür/doktor bilgileri düzenlenebilir.
    // =====================================================================
    [DesignerCategory("Code")]
    public class RandevuKayitForm : BaseKayitForm
    {
        private readonly Randevu _duzenlenenRandevu;
        private readonly LookUpEdit _lkHasta;
        private readonly LookUpEdit _lkDoktor;
        private readonly ComboBoxEdit _cmbTur;
        private readonly DateEdit _dtTarih;
        private readonly TimeEdit _tmSaat;
        private readonly SpinEdit _spnAciliyet;
        private readonly TextEdit _txtNot;
        private readonly LabelControl _lblUcret;

        public RandevuKayitForm(Randevu mevcutRandevu = null)
            : base("Yeni Randevu Oluştur", "Randevu türünü değiştirdikçe ücret ve süre çok biçimli olarak hesaplanır.")
        {
            _duzenlenenRandevu = mevcutRandevu;

            _lkHasta = AlanEkle("Hasta:", new LookUpEdit());
            _lkHasta.Properties.DataSource = ServisFabrikasi.HastaServisi.GetAll();
            _lkHasta.Properties.DisplayMember = nameof(Hasta.AdSoyad);
            _lkHasta.Properties.ValueMember = nameof(Hasta.Id);
            _lkHasta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Hasta.AdSoyad), "Ad Soyad"));
            _lkHasta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Hasta.TcKimlikNo), "TC"));
            _lkHasta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Hasta.SigortaTuru), "Sigorta"));
            _lkHasta.Properties.NullText = "Hasta seçiniz...";
            _lkHasta.Properties.SearchMode = SearchMode.AutoFilter;

            _lkDoktor = AlanEkle("Doktor:", new LookUpEdit());
            _lkDoktor.Properties.DataSource = ServisFabrikasi.DoktorServisi.GetAll();
            _lkDoktor.Properties.DisplayMember = nameof(Doktor.TamAd);
            _lkDoktor.Properties.ValueMember = nameof(Doktor.Id);
            _lkDoktor.Properties.Columns.Add(new LookUpColumnInfo(nameof(Doktor.TamAd), "Doktor"));
            _lkDoktor.Properties.Columns.Add(new LookUpColumnInfo(nameof(Doktor.BransAdi), "Branş"));
            _lkDoktor.Properties.NullText = "Doktor seçiniz...";

            _cmbTur = AlanEkle("Randevu Türü:", HastaKayitForm.EnumComboOlustur<RandevuTipi>());

            _dtTarih = AlanEkle("Tarih:", new DateEdit());
            _dtTarih.DateTime = DateTime.Today.AddDays(1);
            _dtTarih.Properties.MinValue = DateTime.Today;

            _tmSaat = AlanEkle("Saat:", new TimeEdit());
            _tmSaat.Time = DateTime.Today.AddHours(10);
            _tmSaat.Properties.DisplayFormat.FormatString = "HH:mm";
            _tmSaat.Properties.EditFormat.FormatString = "HH:mm";

            _spnAciliyet = AlanEkle("Aciliyet (1-5):", new SpinEdit());
            _spnAciliyet.Properties.MinValue = 1;
            _spnAciliyet.Properties.MaxValue = 5;
            _spnAciliyet.Properties.IsFloatValue = false;
            _spnAciliyet.Value = 3;
            _spnAciliyet.Enabled = false;

            _txtNot = AlanEkle("Notlar:", new TextEdit());

            _lblUcret = AlanEkle("Tahmini Ücret:", new LabelControl { Text = "Hasta ve doktor seçiniz" });
            _lblUcret.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            _lblUcret.Appearance.ForeColor = Color.FromArgb(22, 163, 74);

            if (_duzenlenenRandevu != null)
            {
                BaslikGuncelle($"Randevu Düzenle (#{_duzenlenenRandevu.Id})",
                               "Yalnızca 'Bekliyor' durumundaki randevular güncellenebilir.");
                _lkHasta.EditValue = _duzenlenenRandevu.HastaId;
                _lkDoktor.EditValue = _duzenlenenRandevu.DoktorId;
                _cmbTur.SelectedItem = _duzenlenenRandevu switch
                {
                    AcilRandevu => RandevuTipi.Acil,
                    KontrolRandevusu => RandevuTipi.Kontrol,
                    _ => RandevuTipi.Muayene
                };
                _dtTarih.DateTime = _duzenlenenRandevu.Tarih.Date >= DateTime.Today
                    ? _duzenlenenRandevu.Tarih.Date
                    : DateTime.Today.AddDays(1);
                _tmSaat.Time = DateTime.Today + _duzenlenenRandevu.Tarih.TimeOfDay;
                if (_duzenlenenRandevu is AcilRandevu acil)
                    _spnAciliyet.Value = acil.AciliyetSeviyesi;
                _txtNot.Text = _duzenlenenRandevu.Notlar;
            }

            _lkHasta.EditValueChanged += (s, e) => UcretOnizle();
            _lkDoktor.EditValueChanged += (s, e) => UcretOnizle();
            _cmbTur.SelectedIndexChanged += (s, e) => UcretOnizle();
            _spnAciliyet.EditValueChanged += (s, e) => UcretOnizle();

            UcretOnizle();
            FormuTamamla(_duzenlenenRandevu == null ? "Kaydet" : "Güncelle",
                         _duzenlenenRandevu == null ? SvgIkonlar.Tamamla : SvgIkonlar.Duzenle);
        }

        private RandevuTipi SeciliTur => (RandevuTipi)_cmbTur.SelectedItem;

        private Randevu RandevuNesnesiOlustur()
        {
            if (_lkHasta.EditValue is not int hastaId)
                throw new ArgumentException("Lütfen bir hasta seçiniz.");
            if (_lkDoktor.EditValue is not int doktorId)
                throw new ArgumentException("Lütfen bir doktor seçiniz.");

            Hasta hasta = ServisFabrikasi.HastaServisi.GetById(hastaId);
            Doktor doktor = ServisFabrikasi.DoktorServisi.GetById(doktorId);
            DateTime tarih = _dtTarih.DateTime.Date + _tmSaat.Time.TimeOfDay;

            return RandevuFabrikasi.Olustur(SeciliTur, hasta, doktor, tarih, (int)_spnAciliyet.Value, _txtNot.Text);
        }

        private void UcretOnizle()
        {
            _spnAciliyet.Enabled = SeciliTur == RandevuTipi.Acil;
            try
            {
                Randevu randevu = RandevuNesnesiOlustur();
                _lblUcret.Text = $"{randevu.UcretHesapla():C2}   •   {randevu.RandevuTuru} ({randevu.SureMetni})";
            }
            catch (Exception)
            {
                _lblUcret.Text = "Hasta ve doktor seçiniz";
            }
        }

        protected override void KaydiOlustur()
        {
            Randevu yeniRandevu = RandevuNesnesiOlustur();
            if (_duzenlenenRandevu == null)
                ServisFabrikasi.RandevuServisi.Ekle(yeniRandevu);
            else
                ServisFabrikasi.RandevuServisi.Guncelle(_duzenlenenRandevu.Id, yeniRandevu);
        }
    }
}
