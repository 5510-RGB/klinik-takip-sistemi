using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Dtos;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Business.Abstract
{
    // =====================================================================
    // [SOYUTLAMA] İş katmanının dışarıya açtığı sözleşmeler.
    // Arayüz (UI) katmanı somut Manager sınıflarını değil, bu arayüzleri kullanır.
    // =====================================================================
    public interface IService<T> where T : BaseEntity
    {
        List<T> GetAll();
        T GetById(int id);
        void Ekle(T entity);
        void Guncelle(T entity);
        void Guncelle(int id, T yeniBilgiler);
        void Sil(int id);
    }

    // [KALITIM - Arayüzler arası] Ortak CRUD metotları IService<T>'den miras alınır.
    public interface IHastaService : IService<Hasta>
    {
        Hasta TcIleGetir(string tcKimlikNo);
    }

    public interface IDoktorService : IService<Doktor>
    {
        List<Doktor> BransaGoreGetir(Brans brans);
    }

    public interface IRandevuService : IService<Randevu>
    {
        void Tamamla(int randevuId);
        void IptalEt(int randevuId);
        List<Randevu> BugunkuRandevular();
        List<RandevuRaporDto> RaporVerisiGetir();
        void OrnekVerilereSifirla();
        string VeriDosyasiYolu { get; }
    }
}
