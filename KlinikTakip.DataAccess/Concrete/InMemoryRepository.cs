using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.DataAccess.Context;
using KlinikTakip.Entities.Abstract;

namespace KlinikTakip.DataAccess.Concrete
{
    // =====================================================================
    // [KALITIM + ÇOK BİÇİMLİLİK + GENERIC]
    // InMemoryRepository<T>, IRepository<T> sözleşmesini BİR KEZ uygular.
    // HastaRepository, DoktorRepository, RandevuRepository bu sınıftan
    // türeyerek Add/Delete/GetAll... kodlarını yeniden yazmadan kullanır.
    //
    // Her değişiklikten sonra veriler otomatik olarak JSON dosyasına kaydedilir.
    //
    // [KAPSÜLLEME] Veri listesi "protected readonly": dışarıdan erişilemez,
    // GetAll() ise listenin KOPYASINI döndürür; böylece arayüz katmanı
    // listeye doğrudan eleman ekleyip/silip iş kurallarını atlayamaz.
    // =====================================================================
    public abstract class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly List<T> Kayitlar;

        protected InMemoryRepository(List<T> kayitlar)
        {
            Kayitlar = kayitlar ?? throw new ArgumentNullException(nameof(kayitlar));
        }

        public virtual List<T> GetAll() => Kayitlar.ToList();

        public virtual T GetById(int id) => Kayitlar.FirstOrDefault(x => x.Id == id);

        public virtual List<T> Find(Func<T, bool> kosul) => Kayitlar.Where(kosul).ToList();

        public virtual void Add(T entity)
        {
            entity.Id = Kayitlar.Count == 0 ? 1 : Kayitlar.Max(x => x.Id) + 1;
            Kayitlar.Add(entity);
            KlinikVeriKaynagi.Ornek.Kaydet();
        }

        public virtual void Update(T entity)
        {
            int index = Kayitlar.FindIndex(x => x.Id == entity.Id);
            if (index < 0)
                throw new KeyNotFoundException($"Güncellenecek kayıt bulunamadı (Id: {entity.Id}).");
            Kayitlar[index] = entity;
            KlinikVeriKaynagi.Ornek.Kaydet();
        }

        public virtual void Delete(int id)
        {
            Kayitlar.RemoveAll(x => x.Id == id);
            KlinikVeriKaynagi.Ornek.Kaydet();
        }
    }
}
