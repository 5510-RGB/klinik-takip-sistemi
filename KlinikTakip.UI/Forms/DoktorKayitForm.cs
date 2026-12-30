using System.ComponentModel;
using DevExpress.XtraEditors;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Forms
{
    // [KALITIM] KisiKayitForm'dan türer (Hasta formu ile AYNI ata).
    // [ÇOK BİÇİMLİLİK] Hem yeni doktor ekleme hem mevcut doktor güncelleme modunu destekler.
    [DesignerCategory("Code")]
    public class DoktorKayitForm : KisiKayitForm
    {
        private readonly Doktor _duzenlenenDoktor;
        private readonly ComboBoxEdit _cmbUnvan;
        private readonly ComboBoxEdit _cmbBrans;
        private readonly SpinEdit _spnUcret;

        public DoktorKayitForm(Doktor mevcutDoktor = null)
            : base("Yeni Doktor Kaydı", "Hekim kimlik, uzmanlık branşı ve muayene ücreti bilgilerini giriniz.")
        {
            _duzenlenenDoktor = mevcutDoktor;
            DtDogumTarihi.DateTime = DateTime.Today.AddYears(-40);

            _cmbUnvan = AlanEkle("Ünvan:", new ComboBoxEdit());
            _cmbUnvan.Properties.Items.AddRange(new object[] { "Pratisyen Dr.", "Uzm. Dr.", "Op. Dr.", "Doç. Dr.", "Prof. Dr." });
            _cmbUnvan.SelectedIndex = 1;

            _cmbBrans = AlanEkle("Branş:", HastaKayitForm.EnumComboOlustur<Brans>());

            _spnUcret = AlanEkle("Muayene Ücreti (₺):", new SpinEdit());
            _spnUcret.Properties.MinValue = 0;
            _spnUcret.Properties.MaxValue = 100000;
            _spnUcret.Properties.Increment = 50;
            _spnUcret.Value = 750;

            if (_duzenlenenDoktor != null)
            {
                BaslikGuncelle($"Doktor Düzenle — {_duzenlenenDoktor.TamAd}",
                               "Muayene ücreti güncellendiğinde bağlı randevu ücretleri de otomatik hesaplanır.");
                KisiAlanlariniDoldur(_duzenlenenDoktor);
                _cmbUnvan.Text = _duzenlenenDoktor.Unvan;
                _cmbBrans.SelectedItem = _duzenlenenDoktor.Brans;
                _spnUcret.Value = _duzenlenenDoktor.MuayeneUcreti;
                FormuTamamla("Güncelle", SvgIkonlar.Duzenle);
            }
            else
            {
                FormuTamamla("Kaydet", SvgIkonlar.Tamamla);
            }
        }

        protected override void KaydiOlustur()
        {
            var doktor = new Doktor
            {
                Unvan = _cmbUnvan.Text,
                Brans = (Brans)_cmbBrans.SelectedItem,
                MuayeneUcreti = _spnUcret.Value
            };
            KisiBilgileriniAktar(doktor);

            if (_duzenlenenDoktor == null)
                ServisFabrikasi.DoktorServisi.Ekle(doktor);
            else
                ServisFabrikasi.DoktorServisi.Guncelle(_duzenlenenDoktor.Id, doktor);
        }
    }
}
