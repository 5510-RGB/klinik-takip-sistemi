using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;
using KlinikTakip.UI.Helpers;

namespace KlinikTakip.UI.Forms
{
    // [KALITIM] KisiKayitForm'dan türer -> ortak kişi alanları hazır gelir.
    // [ÇOK BİÇİMLİLİK] Hem yeni kayıt (mevcutHasta == null) hem düzenleme modunu destekler.
    [DesignerCategory("Code")]
    public class HastaKayitForm : KisiKayitForm
    {
        private readonly Hasta _duzenlenenHasta;
        private readonly ComboBoxEdit _cmbKanGrubu;
        private readonly ComboBoxEdit _cmbSigorta;
        private readonly TextEdit _txtAlerjiler;

        public HastaKayitForm(Hasta mevcutHasta = null)
            : base("Yeni Hasta Kaydı", "Hasta kimlik, sigorta ve tıbbi uyarı bilgilerini giriniz.")
        {
            _duzenlenenHasta = mevcutHasta;

            _cmbKanGrubu = AlanEkle("Kan Grubu:", EnumComboOlustur<KanGrubu>());
            _cmbSigorta = AlanEkle("Sigorta Türü:", EnumComboOlustur<SigortaTuru>());
            _cmbSigorta.SelectedItem = SigortaTuru.SGK;
            _txtAlerjiler = AlanEkle("Alerjiler:", new TextEdit());
            _txtAlerjiler.Properties.NullValuePrompt = "Varsa ilaç/besin alerjisi (isteğe bağlı)";

            if (_duzenlenenHasta != null)
            {
                BaslikGuncelle($"Hasta Düzenle — {_duzenlenenHasta.AdSoyad}",
                               "Sigorta veya kimlik bilgisini güncellediğinizde bağlı randevular da güncellenir.");
                KisiAlanlariniDoldur(_duzenlenenHasta);
                _cmbKanGrubu.SelectedItem = _duzenlenenHasta.KanGrubu;
                _cmbSigorta.SelectedItem = _duzenlenenHasta.SigortaTuru;
                _txtAlerjiler.Text = _duzenlenenHasta.Alerjiler;
                FormuTamamla("Güncelle", SvgIkonlar.Duzenle);
            }
            else
            {
                FormuTamamla("Kaydet", SvgIkonlar.Tamamla);
            }
        }

        protected override void KaydiOlustur()
        {
            // Önce yeni nesne üzerinde tüm kapsülleme doğrulamaları çalıştırılır;
            // hata varsa bellekteki mevcut nesne bozulmaz.
            var hasta = new Hasta
            {
                KanGrubu = (KanGrubu)_cmbKanGrubu.SelectedItem,
                SigortaTuru = (SigortaTuru)_cmbSigorta.SelectedItem,
                Alerjiler = _txtAlerjiler.Text
            };
            KisiBilgileriniAktar(hasta);

            if (_duzenlenenHasta == null)
                ServisFabrikasi.HastaServisi.Ekle(hasta);
            else
                ServisFabrikasi.HastaServisi.Guncelle(_duzenlenenHasta.Id, hasta);
        }

        internal static ComboBoxEdit EnumComboOlustur<TEnum>() where TEnum : struct, Enum
        {
            var combo = new ComboBoxEdit();
            combo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            foreach (TEnum deger in Enum.GetValues<TEnum>())
                combo.Properties.Items.Add(deger);
            combo.SelectedIndex = 0;
            return combo;
        }
    }
}
