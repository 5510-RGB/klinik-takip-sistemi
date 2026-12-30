using KlinikTakip.Business.Abstract;
using KlinikTakip.Business.Exceptions;
using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Business.Concrete
{
    // [KALITIM] ManagerBase<Hasta>'dan türer: Ekle/Sil/GetAll akışı hazır gelir.
    // [ÇOK BİÇİMLİLİK] Ekleme ve silme kurallarını hastaya özel olarak override eder.
    public class HastaManager : ManagerBase<Hasta>, IHastaService
    {
        private readonly IHastaRepository _hastaRepository;
        private readonly IRandevuRepository _randevuRepository;

        // Bağımlılıklar constructor üzerinden ARAYÜZ tipinde alınır (Dependency Injection).
        public HastaManager(IHastaRepository hastaRepository, IRandevuRepository randevuRepository)
            : base(hastaRepository)
        {
            _hastaRepository = hastaRepository;
            _randevuRepository = randevuRepository;
        }

        public Hasta TcIleGetir(string tcKimlikNo) => _hastaRepository.TcIleGetir(tcKimlikNo);

        protected override void EklemeKurallariniDenetle(Hasta hasta)
        {
            if (_hastaRepository.TcIleGetir(hasta.TcKimlikNo) != null)
                throw new IsKuraliException($"{hasta.TcKimlikNo} TC kimlik numaralı hasta zaten kayıtlı.");
        }

        protected override void GuncellemeKurallariniDenetle(Hasta hasta)
        {
            Hasta ayniTc = _hastaRepository.TcIleGetir(hasta.TcKimlikNo);
            if (ayniTc != null && ayniTc.Id != hasta.Id)
                throw new IsKuraliException("Bu TC kimlik numarası başka bir hastaya ait.");
        }

        protected override void SilmeKurallariniDenetle(Hasta hasta)
        {
            bool bekleyenVar = _randevuRepository.HastaninRandevulari(hasta.Id)
                                                 .Any(r => r.Durum == RandevuDurumu.Bekliyor);
            if (bekleyenVar)
                throw new IsKuraliException($"{hasta.AdSoyad} adlı hastanın bekleyen randevusu var. Önce randevuları iptal ediniz.");
        }
    }
}
