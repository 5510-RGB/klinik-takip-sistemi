using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.DataAccess.Context;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.DataAccess.Concrete
{
    // [KALITIM] InMemoryRepository<Doktor>'dan türer.
    public class DoktorRepository : InMemoryRepository<Doktor>, IDoktorRepository
    {
        public DoktorRepository() : base(KlinikVeriKaynagi.Ornek.Doktorlar)
        {
        }

        public List<Doktor> BransaGoreGetir(Brans brans)
            => Kayitlar.Where(d => d.Brans == brans).ToList();

        public Doktor TcIleGetir(string tcKimlikNo)
            => Kayitlar.FirstOrDefault(d => d.TcKimlikNo == tcKimlikNo);

        // [ÇOK BİÇİMLİLİK] Doktor güncellendiğinde randevulardaki doktor referansı da
        // aynı nesneye baktığı için ücret/branş/ünvan tüm randevularda otomatik güncellenir.
        public override void Update(Doktor entity)
        {
            Doktor mevcut = GetById(entity.Id)
                ?? throw new KeyNotFoundException($"Güncellenecek doktor bulunamadı (Id: {entity.Id}).");

            mevcut.Ad = entity.Ad;
            mevcut.Soyad = entity.Soyad;
            mevcut.TcKimlikNo = entity.TcKimlikNo;
            mevcut.Telefon = entity.Telefon;
            mevcut.DogumTarihi = entity.DogumTarihi;
            mevcut.Unvan = entity.Unvan;
            mevcut.Brans = entity.Brans;
            mevcut.MuayeneUcreti = entity.MuayeneUcreti;

            KlinikVeriKaynagi.Ornek.Kaydet();
        }
    }
}
