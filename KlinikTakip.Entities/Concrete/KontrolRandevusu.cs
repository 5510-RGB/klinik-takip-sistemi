using KlinikTakip.Entities.Abstract;

namespace KlinikTakip.Entities.Concrete
{
    // =====================================================================
    // [KALITIM]  KontrolRandevusu : Randevu
    // [ÇOK BİÇİMLİLİK] Kontrol muayenesi daha kısa sürer (10 dk) ve
    // muayene ücretinin yarısı üzerinden, sigorta indirimi uygulanarak hesaplanır.
    // Hem Sure (virtual) hem UcretHesapla (abstract) override edilmiştir.
    // =====================================================================
    public class KontrolRandevusu : Randevu
    {
        public KontrolRandevusu(Hasta hasta, Doktor doktor, DateTime tarih, string notlar = "")
            : base(hasta, doktor, tarih, notlar)
        {
        }

        public override string RandevuTuru => "Kontrol";

        // [ÇOK BİÇİMLİLİK] Atadaki 20 dk varsayılanı 10 dk olarak değiştirildi.
        public override TimeSpan Sure => TimeSpan.FromMinutes(10);

        // [ÇOK BİÇİMLİLİK] Ücret = (Temel Ücret x %50) x (1 - Sigorta İndirimi)
        public override decimal UcretHesapla()
        {
            return Math.Round(TemelUcret * 0.5m * (1 - Hasta.IndirimOrani), 2);
        }
    }
}
