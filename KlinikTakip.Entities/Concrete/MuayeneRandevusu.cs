using KlinikTakip.Entities.Abstract;

namespace KlinikTakip.Entities.Concrete
{
    // =====================================================================
    // [KALITIM]  MuayeneRandevusu : Randevu
    // [ÇOK BİÇİMLİLİK] Standart muayene: doktorun muayene ücretinden
    // hastanın sigorta indirimi düşülür. Süre: atadan gelen varsayılan 20 dk
    // (Sure override EDİLMEDİ -> atanın virtual davranışı aynen kullanılır).
    // =====================================================================
    public class MuayeneRandevusu : Randevu
    {
        public MuayeneRandevusu(Hasta hasta, Doktor doktor, DateTime tarih, string notlar = "")
            : base(hasta, doktor, tarih, notlar)   // [KALITIM] Atanın constructor'ı çağrılır
        {
        }

        public override string RandevuTuru => "Muayene";

        // [ÇOK BİÇİMLİLİK] Ücret = Temel Ücret x (1 - Sigorta İndirimi)
        public override decimal UcretHesapla()
        {
            return Math.Round(TemelUcret * (1 - Hasta.IndirimOrani), 2);
        }
    }
}
