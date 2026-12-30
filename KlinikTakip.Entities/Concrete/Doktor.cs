using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Entities.Concrete
{
    // =====================================================================
    // [KALITIM]  Doktor : Kisi
    // Hasta ile AYNI atadan (Kisi) türer; ortak kişi bilgilerini miras alır,
    // doktora özgü Unvan, Brans ve MuayeneUcreti alanlarını ekler.
    //
    // [KAPSÜLLEME] MuayeneUcreti private alan (_muayeneUcreti) ile korunur;
    // sıfır veya negatif ücret girilmesi set bloğunda engellenir.
    //
    // [ÇOK BİÇİMLİLİK] Rol, BilgiGetir() ve ToString() override edilir.
    // Hasta.BilgiGetir() ile Doktor.BilgiGetir() aynı isimli metot olmasına
    // rağmen tamamen farklı çıktı üretir.
    // =====================================================================
    public class Doktor : Kisi
    {
        private decimal _muayeneUcreti = 500m;
        private string _unvan = "Uzm. Dr.";

        public Brans Brans { get; set; } = Brans.Dahiliye;

        public string Unvan
        {
            get => _unvan;
            set => _unvan = string.IsNullOrWhiteSpace(value) ? "Dr." : value.Trim();
        }

        public decimal MuayeneUcreti
        {
            get => _muayeneUcreti;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Muayene ücreti sıfırdan büyük olmalıdır.");
                if (value > 100000)
                    throw new ArgumentException("Muayene ücreti 100.000 TL'yi geçemez.");
                _muayeneUcreti = value;
            }
        }

        public string TamAd => $"{Unvan} {AdSoyad}";

        public string BransAdi => Brans switch
        {
            Brans.GozHastaliklari => "Göz Hastalıkları",
            Brans.KulakBurunBogaz => "Kulak Burun Boğaz",
            Brans.Noroloji => "Nöroloji",
            _ => Brans.ToString()
        };

        // [ÇOK BİÇİMLİLİK] abstract Rol burada "Doktor" olarak somutlaşır.
        public override string Rol => "Doktor";

        // [ÇOK BİÇİMLİLİK] Atadaki davranış tamamen YENİDEN yazılır (base çağrılmaz).
        public override string BilgiGetir()
        {
            return $"{TamAd} | Branş: {BransAdi} | Muayene Ücreti: {MuayeneUcreti:C2} | Yaş: {Yas}";
        }

        public override string ToString() => TamAd;
    }
}
