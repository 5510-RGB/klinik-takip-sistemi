namespace KlinikTakip.Entities.Dtos
{
    // DTO (Data Transfer Object): Dashboard'a sadece raporlama için gereken
    // düz (flat) veriyi taşır. İçinde iş kuralı bulunmaz.
    public class RandevuRaporDto
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string HastaAdSoyad { get; set; }
        public string DoktorAdSoyad { get; set; }
        public string Brans { get; set; }
        public string RandevuTuru { get; set; }
        public string Durum { get; set; }
        public string SigortaTuru { get; set; }
        public decimal Ucret { get; set; }
    }
}
