using KlinikTakip.Business.Abstract;
using KlinikTakip.Business.Exceptions;
using KlinikTakip.DataAccess.Abstract;
using KlinikTakip.DataAccess.Context;
using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Dtos;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Business.Concrete
{
    // [KALITIM] ManagerBase<Randevu>'dan türer.
    // [ÇOK BİÇİMLİLİK] Randevu ekleme ve güncelleme kuralları (geçmiş tarih, çakışma, mesai saati)
    // override edilir. Ayrıca RaporVerisiGetir() içinde r.UcretHesapla() çağrısı
    // her randevunun GERÇEK tipine göre farklı hesaplama yapar.
    public class RandevuManager : ManagerBase<Randevu>, IRandevuService
    {
        private static readonly TimeSpan MesaiBaslangic = new TimeSpan(8, 0, 0);
        private static readonly TimeSpan MesaiBitis = new TimeSpan(18, 0, 0);

        private readonly IRandevuRepository _randevuRepository;

        public RandevuManager(IRandevuRepository randevuRepository) : base(randevuRepository)
        {
            _randevuRepository = randevuRepository;
        }

        public string VeriDosyasiYolu => KlinikVeriKaynagi.Ornek.VeriDosyasiYolu;

        public void OrnekVerilereSifirla() => KlinikVeriKaynagi.Ornek.OrnekVerilereSifirla();

        protected override void EklemeKurallariniDenetle(Randevu randevu)
        {
            ZamanVeCakismaDenetle(randevu, duzenlenenId: null);
        }

        protected override void GuncellemeKurallariniDenetle(Randevu randevu)
        {
            Randevu mevcut = GetById(randevu.Id);
            if (mevcut.Durum != RandevuDurumu.Bekliyor)
                throw new IsKuraliException("Yalnızca 'Bekliyor' durumundaki randevular düzenlenebilir.");

            ZamanVeCakismaDenetle(randevu, duzenlenenId: randevu.Id);
        }

        private void ZamanVeCakismaDenetle(Randevu randevu, int? duzenlenenId)
        {
            if (randevu.Tarih < DateTime.Now)
                throw new IsKuraliException("Geçmiş bir tarihe randevu verilemez.");

            // [ÇOK BİÇİMLİLİK] "is" ile tip kontrolü: Acil randevular mesai saati kuralından muaftır.
            bool acilMi = randevu is AcilRandevu;
            if (!acilMi && (randevu.Tarih.TimeOfDay < MesaiBaslangic || randevu.BitisZamani.TimeOfDay > MesaiBitis))
                throw new IsKuraliException("Normal randevular 08:00 - 18:00 mesai saatleri içinde olmalıdır.");

            if (!acilMi && randevu.Tarih.DayOfWeek == DayOfWeek.Sunday)
                throw new IsKuraliException("Pazar günü yalnızca acil randevu verilebilir.");

            Randevu doktorCakisma = _randevuRepository.DoktorunRandevulari(randevu.DoktorId)
                .FirstOrDefault(r => r.Id != duzenlenenId && r.ZamanCakisiyorMu(randevu));
            if (doktorCakisma != null)
                throw new IsKuraliException($"{randevu.DoktorAdSoyad} bu saatte dolu.\nÇakışan randevu: {doktorCakisma.Tarih:dd.MM.yyyy HH:mm} ({doktorCakisma.SureMetni})");

            Randevu hastaCakisma = _randevuRepository.HastaninRandevulari(randevu.HastaId)
                .FirstOrDefault(r => r.Id != duzenlenenId && r.ZamanCakisiyorMu(randevu));
            if (hastaCakisma != null)
                throw new IsKuraliException($"{randevu.HastaAdSoyad} adlı hastanın aynı saatte başka bir randevusu var.");
        }

        protected override void SilmeKurallariniDenetle(Randevu randevu)
        {
            if (randevu.Durum == RandevuDurumu.Tamamlandi)
                throw new IsKuraliException("Tamamlanmış randevular silinemez (tıbbi kayıt niteliğindedir).");
        }

        public void Tamamla(int randevuId)
        {
            // Durum değişikliği entity'nin kendi metoduyla yapılır [KAPSÜLLEME].
            Randevu randevu = GetById(randevuId);
            if (randevu.Tarih > DateTime.Now.AddHours(1))
                throw new IsKuraliException("Henüz zamanı gelmemiş bir randevu tamamlanamaz.");
            randevu.Tamamla();
            Repository.Update(randevu);
        }

        public void IptalEt(int randevuId)
        {
            Randevu randevu = GetById(randevuId);
            randevu.IptalEt();
            Repository.Update(randevu);
        }

        public List<Randevu> BugunkuRandevular()
            => Repository.Find(r => r.Tarih.Date == DateTime.Today).OrderBy(r => r.Tarih).ToList();

        public List<RandevuRaporDto> RaporVerisiGetir()
        {
            return Repository.GetAll().Select(r => new RandevuRaporDto
            {
                Id = r.Id,
                Tarih = r.Tarih,
                HastaAdSoyad = r.HastaAdSoyad,
                DoktorAdSoyad = r.DoktorAdSoyad,
                Brans = r.Brans,
                RandevuTuru = r.RandevuTuru,          // [ÇOK BİÇİMLİLİK] override edilmiş property
                Durum = r.DurumAciklamasi,
                SigortaTuru = r.Hasta.SigortaTuru.ToString(),
                Ucret = r.Durum == RandevuDurumu.IptalEdildi ? 0 : r.UcretHesapla()  // [ÇOK BİÇİMLİLİK]
            }).ToList();
        }
    }
}
