using KlinikTakip.Business.Abstract;
using KlinikTakip.Business.Exceptions;
using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.Entities.Abstract;

namespace KlinikTakip.Business.Concrete
{
    // =====================================================================
    // [SOYUTLAMA + KALITIM + ÇOK BİÇİMLİLİK]  (Template Method Tasarım Deseni)
    //
    // ManagerBase<T> tüm manager'ların ortak atasıdır. Ekle/Guncelle/Sil
    // akışının İSKELETİ burada sabittir:
    //      1) null kontrolü  2) kuralları denetle  3) repository'e gönder
    //
    // "Kuralları denetle" adımı ise abstract/virtual metotlara bırakılmıştır.
    // HastaManager, DoktorManager, RandevuManager bu metotları override ederek
    // KENDİ iş kurallarını uygular.
    //
    // [KAPSÜLLEME] Repository "protected readonly": sadece alt sınıflar erişir,
    // arayüz katmanı veri katmanına doğrudan ulaşamaz.
    // =====================================================================
    public abstract class ManagerBase<T> : IService<T> where T : BaseEntity
    {
        protected readonly IRepository<T> Repository;

        protected ManagerBase(IRepository<T> repository)
        {
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public virtual List<T> GetAll() => Repository.GetAll();

        public T GetById(int id)
        {
            return Repository.GetById(id)
                   ?? throw new IsKuraliException($"Kayıt bulunamadı (Id: {id}).");
        }

        public void Ekle(T entity)
        {
            if (entity == null) throw new IsKuraliException("Eklenecek kayıt boş olamaz.");
            EklemeKurallariniDenetle(entity);      // <-- alt sınıfa göre değişir
            Repository.Add(entity);
        }

        public void Guncelle(T entity)
        {
            if (entity == null) throw new IsKuraliException("Güncellenecek kayıt boş olamaz.");
            GuncellemeKurallariniDenetle(entity);  // <-- alt sınıfa göre değişir
            Repository.Update(entity);
        }

        // [ÇOK BİÇİMLİLİK - Metot Aşırı Yükleme (Overloading)] + [KAPSÜLLEME]
        // UI katmanı Id alanına değer atayamaz (internal set); bunun yerine doğrulanmış
        // yeni nesneyi ve güncellenecek kaydın Id'sini iş katmanına gönderir.
        public void Guncelle(int id, T yeniBilgiler)
        {
            if (yeniBilgiler == null) throw new IsKuraliException("Güncellenecek kayıt boş olamaz.");
            GetById(id); // Kaydın varlığını doğrula
            yeniBilgiler.Id = id;
            Guncelle(yeniBilgiler);
        }

        public void Sil(int id)
        {
            T entity = GetById(id);
            SilmeKurallariniDenetle(entity);       // <-- alt sınıfa göre değişir
            Repository.Delete(id);
        }

        // [SOYUTLAMA] Her manager ekleme kuralını yazmak ZORUNDA.
        protected abstract void EklemeKurallariniDenetle(T entity);

        // [ÇOK BİÇİMLİLİK] Varsayılan: kural yok. İsteyen alt sınıf override eder.
        protected virtual void GuncellemeKurallariniDenetle(T entity) { }

        protected virtual void SilmeKurallariniDenetle(T entity) { }
    }
}
