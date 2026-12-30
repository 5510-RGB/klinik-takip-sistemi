namespace KlinikTakip.Business.Exceptions
{
    // [KALITIM] .NET'in Exception sınıfından türeyen özel hata sınıfı.
    // Arayüz katmanı bu tip hatayı yakalayıp kullanıcıya "uyarı" olarak gösterir;
    // böylece iş kuralı ihlalleri ile beklenmeyen sistem hataları ayrışır.
    public class IsKuraliException : Exception
    {
        public IsKuraliException(string mesaj) : base(mesaj)
        {
        }
    }
}
