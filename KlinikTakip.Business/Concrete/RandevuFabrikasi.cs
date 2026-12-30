using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Business.Concrete
{
    // =====================================================================
    // [ÇOK BİÇİMLİLİK] (Factory / Fabrika Tasarım Deseni)
    // Metodun dönüş tipi soyut "Randevu"dur; ama geriye seçilen türe göre
    // MuayeneRandevusu, KontrolRandevusu veya AcilRandevu nesnesi döner.
    // Çağıran kod (arayüz) hangi alt sınıfın oluştuğunu bilmek zorunda değildir;
    // sadece Randevu tipiyle çalışır ve UcretHesapla() doğru sonucu verir.
    // =====================================================================
    public static class RandevuFabrikasi
    {
        public static Randevu Olustur(RandevuTipi tip, Hasta hasta, Doktor doktor, DateTime tarih,
                                      int aciliyetSeviyesi = 3, string notlar = "")
        {
            return tip switch
            {
                RandevuTipi.Kontrol => new KontrolRandevusu(hasta, doktor, tarih, notlar),
                RandevuTipi.Acil => new AcilRandevu(hasta, doktor, tarih, aciliyetSeviyesi, notlar),
                _ => new MuayeneRandevusu(hasta, doktor, tarih, notlar)
            };
        }
    }
}
