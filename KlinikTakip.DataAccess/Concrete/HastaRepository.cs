using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.DataAccess.Context;
using KlinikTakip.Entities.Concrete;

namespace KlinikTakip.DataAccess.Concrete
{
    // [KALITIM] InMemoryRepository<Hasta>'dan türer -> CRUD kodu hazır gelir.
    // Ayrıca IHastaRepository'yi uygulayarak hastaya özel metodu ekler.
    public class HastaRepository : InMemoryRepository<Hasta>, IHastaRepository
    {
        public HastaRepository() : base(KlinikVeriKaynagi.Ornek.Hastalar)
        {
        }

        public Hasta TcIleGetir(string tcKimlikNo)
            => Kayitlar.FirstOrDefault(h => h.TcKimlikNo == tcKimlikNo);

        // [ÇOK BİÇİMLİLİK] Atadaki GetAll() override edilerek hastalar ada göre sıralanır.
        public override List<Hasta> GetAll()
            => Kayitlar.OrderBy(h => h.Ad).ThenBy(h => h.Soyad).ToList();

        // [ÇOK BİÇİMLİLİK] Mevcut nesne referansı korunarak güncellenir; böylece
        // hastaya bağlı randevular yeni ad/sigorta indirimini anında yansıtır.
        public override void Update(Hasta entity)
        {
            Hasta mevcut = GetById(entity.Id)
                ?? throw new KeyNotFoundException($"Güncellenecek hasta bulunamadı (Id: {entity.Id}).");

            mevcut.Ad = entity.Ad;
            mevcut.Soyad = entity.Soyad;
            mevcut.TcKimlikNo = entity.TcKimlikNo;
            mevcut.Telefon = entity.Telefon;
            mevcut.DogumTarihi = entity.DogumTarihi;
            mevcut.KanGrubu = entity.KanGrubu;
            mevcut.SigortaTuru = entity.SigortaTuru;
            mevcut.Alerjiler = entity.Alerjiler;

            KlinikVeriKaynagi.Ornek.Kaydet();
        }
    }
}
