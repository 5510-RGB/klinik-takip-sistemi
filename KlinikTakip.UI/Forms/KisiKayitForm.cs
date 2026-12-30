using System.ComponentModel;
using DevExpress.XtraEditors;
using KlinikTakip.Entities.Abstract;

namespace KlinikTakip.UI.Forms
{
    // =====================================================================
    // [KALITIM + SOYUTLAMA]  KisiKayitForm : BaseKayitForm
    // Hasta ve Doktor formlarında ORTAK olan Ad, Soyad, TC, Telefon ve
    // Doğum Tarihi alanları burada bir kez oluşturulur.
    //
    // [ÇOK BİÇİMLİLİK] KisiBilgileriniAktar(Kisi) ve KisiAlanlariniDoldur(Kisi)
    // soyut "Kisi" tipini alır; hem Hasta hem Doktor gönderilebilir.
    // =====================================================================
    [DesignerCategory("Code")]
    public abstract class KisiKayitForm : BaseKayitForm
    {
        protected readonly TextEdit TxtAd;
        protected readonly TextEdit TxtSoyad;
        protected readonly TextEdit TxtTcKimlikNo;
        protected readonly TextEdit TxtTelefon;
        protected readonly DateEdit DtDogumTarihi;

        protected KisiKayitForm(string baslik, string aciklama) : base(baslik, aciklama)
        {
            TxtAd = AlanEkle("Ad:", new TextEdit());
            TxtSoyad = AlanEkle("Soyad:", new TextEdit());

            TxtTcKimlikNo = AlanEkle("TC Kimlik No:", new TextEdit());
            TxtTcKimlikNo.Properties.MaxLength = 11;
            TxtTcKimlikNo.Properties.NullValuePrompt = "11 haneli TC No";

            TxtTelefon = AlanEkle("Telefon:", new TextEdit());
            TxtTelefon.Properties.MaxLength = 11;
            TxtTelefon.Properties.NullValuePrompt = "05XXXXXXXXX";

            DtDogumTarihi = AlanEkle("Doğum Tarihi:", new DateEdit());
            DtDogumTarihi.DateTime = DateTime.Today.AddYears(-30);
            DtDogumTarihi.Properties.MaxValue = DateTime.Today;
        }

        // Düzenleme modunda mevcut kişi bilgilerini form alanlarına doldurur.
        protected void KisiAlanlariniDoldur(Kisi kisi)
        {
            if (kisi == null) return;
            TxtAd.Text = kisi.Ad;
            TxtSoyad.Text = kisi.Soyad;
            TxtTcKimlikNo.Text = kisi.TcKimlikNo;
            TxtTelefon.Text = kisi.Telefon;
            DtDogumTarihi.DateTime = kisi.DogumTarihi;
        }

        // Ortak alanları Kisi nesnesine aktarır -> Kisi set bloklarındaki doğrulamalar çalışır [KAPSÜLLEME].
        protected void KisiBilgileriniAktar(Kisi kisi)
        {
            kisi.Ad = TxtAd.Text;
            kisi.Soyad = TxtSoyad.Text;
            kisi.TcKimlikNo = TxtTcKimlikNo.Text;
            kisi.Telefon = TxtTelefon.Text;
            kisi.DogumTarihi = DtDogumTarihi.DateTime;
        }
    }
}
