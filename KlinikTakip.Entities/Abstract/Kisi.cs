using System.Globalization;

namespace KlinikTakip.Entities.Abstract
{
    // =====================================================================
    // [KALITIM - Ara Ata Sınıf]
    // Kisi : BaseEntity  -> Kisi, BaseEntity'nin Id ve OlusturmaTarihi alanlarını miras alır.
    // Hasta ve Doktor da Kisi'den türeyecektir. Böylece Ad, Soyad, TC, Telefon,
    // Doğum Tarihi gibi ortak bilgiler TEK bir yerde tanımlanır.
    //
    //          BaseEntity (abstract)
    //              │
    //            Kisi (abstract)
    //           ┌──┴──┐
    //        Hasta   Doktor
    //
    // [SOYUTLAMA] Kisi de abstract'tır; çünkü gerçek hayatta "sadece kişi" diye bir
    // kayıt yoktur, kişi ya Hasta ya da Doktordur.
    // =====================================================================
    public abstract class Kisi : BaseEntity, IBilgiGosterilebilir
    {
        private static readonly CultureInfo TurkceKultur = new CultureInfo("tr-TR");

        // -----------------------------------------------------------------
        // [KAPSÜLLEME] Alanlar "private" tutulur; dış dünya bu alanlara DOĞRUDAN
        // erişemez. Erişim yalnızca aşağıdaki property'ler (get/set) üzerinden olur
        // ve set bloklarında DOĞRULAMA yapılır. Böylece nesne asla geçersiz
        // bir duruma (ör. 5 haneli TC, boş ad, gelecekte doğum tarihi) düşemez.
        // -----------------------------------------------------------------
        private string _ad = string.Empty;
        private string _soyad = string.Empty;
        private string _tcKimlikNo = string.Empty;
        private string _telefon = string.Empty;
        private DateTime _dogumTarihi = DateTime.Today.AddYears(-30);

        public string Ad
        {
            get => _ad;
            set => _ad = MetniDuzenle(value, "Ad");
        }

        public string Soyad
        {
            get => _soyad;
            set => _soyad = MetniDuzenle(value, "Soyad").ToUpper(TurkceKultur);
        }

        // [KAPSÜLLEME] TC Kimlik No kuralı sınıfın İÇİNDE saklıdır.
        // Formdan, testten ya da başka bir yerden gelen her değer burada denetlenir.
        public string TcKimlikNo
        {
            get => _tcKimlikNo;
            set
            {
                string tc = value?.Trim() ?? string.Empty;
                if (tc.Length != 11 || !tc.All(char.IsDigit) || tc[0] == '0')
                    throw new ArgumentException("TC Kimlik No 11 haneli olmalı, sadece rakam içermeli ve 0 ile başlamamalıdır.");
                _tcKimlikNo = tc;
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                string tel = (value ?? string.Empty).Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
                if (tel.Length > 0 && (!tel.All(char.IsDigit) || tel.Length < 10 || tel.Length > 11))
                    throw new ArgumentException("Telefon numarası 10 veya 11 haneli olmalıdır (ör. 05321234567).");
                _telefon = tel;
            }
        }

        public DateTime DogumTarihi
        {
            get => _dogumTarihi;
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("Doğum tarihi bugünden ileri bir tarih olamaz.");
                if (value.Date < DateTime.Today.AddYears(-130))
                    throw new ArgumentException("Geçersiz doğum tarihi.");
                _dogumTarihi = value.Date;
            }
        }

        // [KAPSÜLLEME] Hesaplanan (türetilmiş) özellik: Yaş veritabanında saklanmaz,
        // her istendiğinde doğum tarihinden hesaplanır. Dışarıdan set edilemez.
        public int Yas
        {
            get
            {
                DateTime bugun = DateTime.Today;
                int yas = bugun.Year - _dogumTarihi.Year;
                if (_dogumTarihi > bugun.AddYears(-yas)) yas--;
                return yas;
            }
        }

        public string AdSoyad => $"{Ad} {Soyad}";

        // [SOYUTLAMA + ÇOK BİÇİMLİLİK] abstract property: Kisi "rolün ne" sorusunun
        // cevabını bilmez; her alt sınıf (Hasta / Doktor) kendi cevabını override ile verir.
        public abstract string Rol { get; }

        // [ÇOK BİÇİMLİLİK] virtual metot: Varsayılan bir davranış sunar,
        // alt sınıflar isterse "override" ile bu davranışı değiştirir/genişletir.
        public virtual string BilgiGetir()
        {
            return $"{AdSoyad} | {Rol} | Yaş: {Yas} | TC: {TcKimlikNo}";
        }

        // [ÇOK BİÇİMLİLİK] object sınıfından gelen ToString() override edilir;
        // böylece LookUp/ComboBox gibi kontrollerde kişi adı görünür.
        public override string ToString() => AdSoyad;

        // [KAPSÜLLEME] protected: sadece bu sınıf ve ondan türeyen sınıflar kullanabilir.
        protected static string MetniDuzenle(string deger, string alanAdi)
        {
            if (string.IsNullOrWhiteSpace(deger))
                throw new ArgumentException($"{alanAdi} alanı boş bırakılamaz.");

            deger = deger.Trim();
            if (deger.Length < 2)
                throw new ArgumentException($"{alanAdi} en az 2 karakter olmalıdır.");

            return char.ToUpper(deger[0], TurkceKultur) + deger.Substring(1);
        }
    }
}
