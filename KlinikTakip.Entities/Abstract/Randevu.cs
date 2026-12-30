using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Entities.Abstract
{
    // =====================================================================
    // [SOYUTLAMA + KALITIM]
    // Randevu soyut (abstract) bir sınıftır. Tüm randevu türlerinin ortak
    // özelliklerini (Hasta, Doktor, Tarih, Durum ...) barındırır.
    //
    //              Randevu (abstract)
    //        ┌──────────┼───────────┐
    //  MuayeneRandevusu  KontrolRandevusu  AcilRandevu
    //
    // [ÇOK BİÇİMLİLİK] UcretHesapla() "abstract", Sure "virtual" tanımlanmıştır.
    // Her randevu türü ücretini ve süresini KENDİ kuralına göre hesaplar.
    // Grid'de "Ücret" kolonu List<Randevu> üzerinden gösterilir; hangi satırda
    // hangi alt sınıfın metodu çalışacağına ÇALIŞMA ZAMANINDA karar verilir
    // (geç bağlama / late binding).
    //
    // [KAPSÜLLEME] Hasta, Doktor, Tarih ve Durum "private set"tir.
    // Durum yalnızca Tamamla() / IptalEt() metotlarıyla, kurallara uyularak değişir.
    // Örneğin dışarıdan "randevu.Durum = Tamamlandi" yazmak DERLENMEZ.
    // =====================================================================
    public abstract class Randevu : BaseEntity, IBilgiGosterilebilir
    {
        // protected constructor: sadece alt sınıflar çağırabilir.
        protected Randevu(Hasta hasta, Doktor doktor, DateTime tarih, string notlar)
        {
            Hasta = hasta ?? throw new ArgumentException("Randevu için hasta seçilmelidir.");
            Doktor = doktor ?? throw new ArgumentException("Randevu için doktor seçilmelidir.");
            Tarih = tarih;
            Notlar = notlar ?? string.Empty;
            Durum = RandevuDurumu.Bekliyor;
        }

        // ------------------- KAPSÜLLENMİŞ ÖZELLİKLER -------------------
        public Hasta Hasta { get; private set; }
        public Doktor Doktor { get; private set; }
        public DateTime Tarih { get; private set; }
        public RandevuDurumu Durum { get; private set; }
        public string Notlar { get; set; }

        // Grid'de kolay gösterim için türetilmiş (sadece okunur) özellikler
        public int HastaId => Hasta.Id;
        public int DoktorId => Doktor.Id;
        public string HastaAdSoyad => Hasta.AdSoyad;
        public string DoktorAdSoyad => Doktor.TamAd;
        public string Brans => Doktor.BransAdi;
        public DateTime BitisZamani => Tarih.Add(Sure);
        public string SureMetni => $"{Sure.TotalMinutes:0} dk";

        public string DurumAciklamasi => Durum switch
        {
            RandevuDurumu.Tamamlandi => "Tamamlandı",
            RandevuDurumu.IptalEdildi => "İptal Edildi",
            _ => "Bekliyor"
        };

        // ------------------- ÇOK BİÇİMLİ ÜYELER -------------------

        // [SOYUTLAMA] Her alt sınıf kendi tür adını vermek ZORUNDA.
        public abstract string RandevuTuru { get; }

        // [ÇOK BİÇİMLİLİK] Varsayılan süre 20 dk; alt sınıflar override edebilir.
        public virtual TimeSpan Sure => TimeSpan.FromMinutes(20);

        // [KAPSÜLLEME] protected: sadece alt sınıflar temel ücrete erişebilir.
        protected decimal TemelUcret => Doktor.MuayeneUcreti;

        // [SOYUTLAMA + ÇOK BİÇİMLİLİK] Ücret hesaplama kuralı türden türe değişir;
        // bu yüzden gövdesiz (abstract) bırakılmıştır.
        public abstract decimal UcretHesapla();

        // Grid'e bağlanan özellik. Arka planda hangi alt sınıfın UcretHesapla()
        // metodu çalışacağını nesnenin GERÇEK tipi belirler.
        public decimal Ucret => UcretHesapla();

        // ------------------- KAPSÜLLENMİŞ DAVRANIŞLAR -------------------
        public void Tamamla()
        {
            if (Durum == RandevuDurumu.IptalEdildi)
                throw new InvalidOperationException("İptal edilmiş bir randevu tamamlanamaz.");
            if (Durum == RandevuDurumu.Tamamlandi)
                throw new InvalidOperationException("Bu randevu zaten tamamlanmış.");
            Durum = RandevuDurumu.Tamamlandi;
        }

        public void IptalEt()
        {
            if (Durum == RandevuDurumu.Tamamlandi)
                throw new InvalidOperationException("Tamamlanmış bir randevu iptal edilemez.");
            if (Durum == RandevuDurumu.IptalEdildi)
                throw new InvalidOperationException("Bu randevu zaten iptal edilmiş.");
            Durum = RandevuDurumu.IptalEdildi;
        }

        // İki randevunun zaman olarak çakışıp çakışmadığını kontrol eder.
        public bool ZamanCakisiyorMu(Randevu diger)
        {
            if (diger == null || ReferenceEquals(this, diger)) return false;
            if (Durum == RandevuDurumu.IptalEdildi || diger.Durum == RandevuDurumu.IptalEdildi) return false;
            return Tarih < diger.BitisZamani && diger.Tarih < BitisZamani;
        }

        // [ÇOK BİÇİMLİLİK] IBilgiGosterilebilir sözleşmesinin uygulanması (virtual).
        public virtual string BilgiGetir()
        {
            return $"[{RandevuTuru}] {Tarih:dd.MM.yyyy HH:mm} ({SureMetni}) | " +
                   $"{HastaAdSoyad} → {DoktorAdSoyad} | Ücret: {Ucret:C2} | {DurumAciklamasi}";
        }

        public override string ToString() => BilgiGetir();
    }
}
