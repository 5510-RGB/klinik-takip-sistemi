namespace KlinikTakip.Entities.Abstract
{
    // =====================================================================
    // [SOYUTLAMA + KALITIM]
    // BaseEntity, sistemdeki TÜM varlıkların (Hasta, Doktor, Randevu) ortak atasıdır.
    // "abstract" olduğu için "new BaseEntity()" yazılamaz; sadece miras alınarak kullanılır.
    // Ortak alanlar (Id, OlusturmaTarihi) burada bir kez yazılır, alt sınıflar
    // bunları KALITIM yoluyla otomatik olarak kazanır (kod tekrarı önlenir).
    // =====================================================================
    public abstract class BaseEntity
    {
        // [KAPSÜLLEME] Id herkes tarafından OKUNABİLİR ama sadece "internal" set
        // sayesinde yalnızca veri erişim katmanı (InternalsVisibleTo) tarafından ATANABİLİR.
        // Arayüzdeki bir kod yanlışlıkla Id'yi değiştiremez.
        public int Id { get; internal set; }

        // [KAPSÜLLEME] Sadece get'i olan (read-only) özellik: nesne oluştuğu an atanır,
        // sonradan hiçbir şekilde değiştirilemez.
        public DateTime OlusturmaTarihi { get; } = DateTime.Now;
    }
}
