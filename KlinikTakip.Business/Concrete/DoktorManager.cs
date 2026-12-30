using KlinikTakip.Business.Abstract;
using KlinikTakip.Business.Exceptions;
using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Business.Concrete
{
    // [KALITIM] ManagerBase<Doktor>'dan türer.
    // [ÇOK BİÇİMLİLİK] Doktora özgü ekleme, güncelleme ve silme kuralları override edilir.
    public class DoktorManager : ManagerBase<Doktor>, IDoktorService
    {
        private readonly IDoktorRepository _doktorRepository;
        private readonly IRandevuRepository _randevuRepository;

        public DoktorManager(IDoktorRepository doktorRepository, IRandevuRepository randevuRepository)
            : base(doktorRepository)
        {
            _doktorRepository = doktorRepository;
            _randevuRepository = randevuRepository;
        }

        public List<Doktor> BransaGoreGetir(Brans brans) => _doktorRepository.BransaGoreGetir(brans);

        protected override void EklemeKurallariniDenetle(Doktor doktor)
        {
            if (_doktorRepository.TcIleGetir(doktor.TcKimlikNo) != null)
                throw new IsKuraliException("Bu TC kimlik numarasıyla kayıtlı bir doktor zaten var.");

            if (doktor.Yas < 24)
                throw new IsKuraliException("Doktor yaşı 24'ten küçük olamaz.");
        }

        protected override void GuncellemeKurallariniDenetle(Doktor doktor)
        {
            Doktor ayniTc = _doktorRepository.TcIleGetir(doktor.TcKimlikNo);
            if (ayniTc != null && ayniTc.Id != doktor.Id)
                throw new IsKuraliException("Bu TC kimlik numarası başka bir doktora ait.");

            if (doktor.Yas < 24)
                throw new IsKuraliException("Doktor yaşı 24'ten küçük olamaz.");
        }

        protected override void SilmeKurallariniDenetle(Doktor doktor)
        {
            if (_randevuRepository.DoktorunRandevulari(doktor.Id).Any(r => r.Durum == RandevuDurumu.Bekliyor))
                throw new IsKuraliException($"{doktor.TamAd} adlı doktorun bekleyen randevuları var, silinemez.");
        }
    }
}
