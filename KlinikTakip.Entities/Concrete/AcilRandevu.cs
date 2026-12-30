using KlinikTakip.Entities.Abstract;

namespace KlinikTakip.Entities.Concrete
{
    // =====================================================================
    // [KALITIM]  AcilRandevu : Randevu
    // [ÇOK BİÇİMLİLİK] Acil randevuda sigorta indirimi UYGULANMAZ; ücret
    // %50 zamlı temel ücret + aciliyet seviyesi başına 100 TL ek ücrettir.
    // Süre 30 dk'dır. BilgiGetir() de override edilerek "ACİL" vurgusu eklenir.
    //
    // [KAPSÜLLEME] AciliyetSeviyesi 1-5 aralığı dışında olamaz; "private set"
    // olduğundan yalnızca constructor üzerinden, doğrulamadan geçerek atanır.
    // =====================================================================
    public class AcilRandevu : Randevu
    {
        private int _aciliyetSeviyesi;

        public AcilRandevu(Hasta hasta, Doktor doktor, DateTime tarih, int aciliyetSeviyesi, string notlar = "")
            : base(hasta, doktor, tarih, notlar)
        {
            AciliyetSeviyesi = aciliyetSeviyesi;
        }

        public int AciliyetSeviyesi
        {
            get => _aciliyetSeviyesi;
            private set
            {
                if (value < 1 || value > 5)
                    throw new ArgumentException("Aciliyet seviyesi 1 ile 5 arasında olmalıdır.");
                _aciliyetSeviyesi = value;
            }
        }

        public override string RandevuTuru => "Acil";

        public override TimeSpan Sure => TimeSpan.FromMinutes(30);

        // [ÇOK BİÇİMLİLİK] Ücret = Temel Ücret x 1.5 + (Aciliyet x 100 TL)
        public override decimal UcretHesapla()
        {
            return Math.Round(TemelUcret * 1.5m + AciliyetSeviyesi * 100m, 2);
        }

        // [ÇOK BİÇİMLİLİK + KALITIM] Atanın çıktısına ek bilgi eklenir.
        public override string BilgiGetir()
        {
            return $"!!! ACİL (Seviye {AciliyetSeviyesi}/5) !!! " + base.BilgiGetir();
        }
    }
}
