using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.Entities.Concrete
{
    // =====================================================================
    // [KALITIM]  Hasta : Kisi
    // Hasta sınıfı Ad, Soyad, TC, Telefon, DogumTarihi, Yas, Id ... gibi alanları
    // tekrar yazmaz; hepsini Kisi (ve dolaylı olarak BaseEntity) sınıfından miras alır.
    // Sadece hastaya ÖZGÜ alanları (KanGrubu, SigortaTuru, Alerjiler) ekler.
    //
    // [ÇOK BİÇİMLİLİK] Rol ve BilgiGetir() üyelerini override ederek
    // atadan gelen davranışı hastaya özel hale getirir.
    //
    // [KAPSÜLLEME] IndirimOrani dışarıdan değiştirilemez; sigorta türüne göre
    // sınıfın kendi içinde hesaplanır.
    // =====================================================================
    public class Hasta : Kisi
    {
        private string _alerjiler = string.Empty;

        public KanGrubu KanGrubu { get; set; } = KanGrubu.A_RhPozitif;

        public SigortaTuru SigortaTuru { get; set; } = SigortaTuru.SGK;

        // [KAPSÜLLEME] null gelirse boş metne çevrilir, baştaki/sondaki boşluklar temizlenir.
        public string Alerjiler
        {
            get => _alerjiler;
            set => _alerjiler = value?.Trim() ?? string.Empty;
        }

        // [KAPSÜLLEME] Sadece okunabilir, iş kuralı sınıf içinde gizli.
        // Randevu sınıfları ücret hesaplarken bu oranı kullanır.
        public decimal IndirimOrani => SigortaTuru switch
        {
            SigortaTuru.SGK => 0.80m,          // SGK'lı hasta ücretin %20'sini öder
            SigortaTuru.OzelSigorta => 0.50m,  // Özel sigorta %50 karşılar
            _ => 0m                             // Sigortasız hasta tam ücret öder
        };

        public string KanGrubuMetni => KanGrubu.ToString()
                                               .Replace("_RhPozitif", " Rh+")
                                               .Replace("_RhNegatif", " Rh-");

        // [ÇOK BİÇİMLİLİK] Kisi'deki abstract Rol property'si burada somutlaşır.
        public override string Rol => "Hasta";

        // [ÇOK BİÇİMLİLİK + KALITIM] base.BilgiGetir() ile atanın davranışı
        // çağrılır, ardından hastaya özel bilgiler eklenir (davranışı GENİŞLETME).
        public override string BilgiGetir()
        {
            return base.BilgiGetir() +
                   $" | Kan Grubu: {KanGrubuMetni} | Sigorta: {SigortaTuru} (%{IndirimOrani * 100:0} indirim)";
        }
    }
}
