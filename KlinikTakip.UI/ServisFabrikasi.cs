using KlinikTakip.Business.Abstract;
using KlinikTakip.Business.Concrete;
using KlinikTakip.DataAccess.Concrete;

namespace KlinikTakip.UI
{
    // =====================================================================
    // Composition Root (Nesnelerin birbirine bağlandığı tek nokta).
    // Arayüz kodu servisleri ARAYÜZ tipiyle (IHastaService vb.) kullanır;
    // somut sınıfların (HastaManager, HastaRepository) adı yalnızca burada geçer.
    //
    // [KAPSÜLLEME] "internal static" + sadece get'li property'ler:
    // servisler uygulama içinde paylaşılır ama dışarıdan değiştirilemez.
    // =====================================================================
    internal static class ServisFabrikasi
    {
        public static IHastaService HastaServisi { get; }
        public static IDoktorService DoktorServisi { get; }
        public static IRandevuService RandevuServisi { get; }

        static ServisFabrikasi()
        {
            var hastaRepository = new HastaRepository();
            var doktorRepository = new DoktorRepository();
            var randevuRepository = new RandevuRepository();

            HastaServisi = new HastaManager(hastaRepository, randevuRepository);
            DoktorServisi = new DoktorManager(doktorRepository, randevuRepository);
            RandevuServisi = new RandevuManager(randevuRepository);
        }
    }
}
