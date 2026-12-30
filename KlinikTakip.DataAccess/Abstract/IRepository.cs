using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.DataAccess.Abstract
{
    // =====================================================================
    // [SOYUTLAMA + GENERIC]
    // IRepository<T>: Tüm varlıklar için ortak CRUD sözleşmesi.
    // "where T : BaseEntity" kısıtı sayesinde sadece BaseEntity'den TÜREYEN
    // (Hasta, Doktor, Randevu) tipler kullanılabilir -> KALITIM ile bağlantı.
    //
    // İş katmanı somut sınıfları değil bu ARAYÜZLERİ tanır. Yarın verileri
    // SQL Server'a taşımak istersek sadece yeni bir sınıf yazarız, iş katmanı
    // ve arayüz katmanı hiç değişmez (Dependency Inversion).
    // =====================================================================
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> GetAll();
        T GetById(int id);
        List<T> Find(Func<T, bool> kosul);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }

    // [KALITIM - Arayüzler arası] Arayüzler de birbirinden türeyebilir.
    // IHastaRepository, IRepository<Hasta>'nın tüm metotlarını miras alır
    // ve hastaya özel bir metot ekler.
    public interface IHastaRepository : IRepository<Hasta>
    {
        Hasta TcIleGetir(string tcKimlikNo);
    }

    public interface IDoktorRepository : IRepository<Doktor>
    {
        List<Doktor> BransaGoreGetir(Brans brans);
        Doktor TcIleGetir(string tcKimlikNo);
    }

    public interface IRandevuRepository : IRepository<Randevu>
    {
        List<Randevu> DoktorunRandevulari(int doktorId);
        List<Randevu> HastaninRandevulari(int hastaId);
    }
}
