using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.DataAccess.Context;
using KlinikTakip.Entities.Abstract;

namespace KlinikTakip.DataAccess.Concrete
{
    // [KALITIM + ÇOK BİÇİMLİLİK]
    // Liste tipi List<Randevu>'dur (soyut tip). İçinde MuayeneRandevusu,
    // KontrolRandevusu ve AcilRandevu nesneleri BİRLİKTE durur.
    // Bir alt sınıf nesnesinin ata tipindeki bir değişkende tutulabilmesi
    // çok biçimliliğin temelidir (Liskov Yerine Geçme İlkesi).
    public class RandevuRepository : InMemoryRepository<Randevu>, IRandevuRepository
    {
        public RandevuRepository() : base(KlinikVeriKaynagi.Ornek.Randevular)
        {
        }

        // [ÇOK BİÇİMLİLİK] Randevular en yeni tarih en üstte olacak şekilde döner.
        public override List<Randevu> GetAll()
            => Kayitlar.OrderByDescending(r => r.Tarih).ToList();

        public List<Randevu> DoktorunRandevulari(int doktorId)
            => Kayitlar.Where(r => r.DoktorId == doktorId).ToList();

        public List<Randevu> HastaninRandevulari(int hastaId)
            => Kayitlar.Where(r => r.HastaId == hastaId).ToList();
    }
}
