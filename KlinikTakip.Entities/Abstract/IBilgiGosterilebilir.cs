namespace KlinikTakip.Entities.Abstract
{
    // =====================================================================
    // [SOYUTLAMA + ÇOK BİÇİMLİLİK (Arayüz Tabanlı)]
    // Bu arayüz bir "sözleşmedir": onu uygulayan her sınıf BilgiGetir() metodunu
    // yazmak ZORUNDADIR. Hasta, Doktor ve Randevu birbirinden tamamen farklı
    // sınıflar olsa da hepsi IBilgiGosterilebilir tipinde tek bir listede
    // tutulabilir ve aynı metot çağrısı her birinde FARKLI sonuç üretir.
    // (Bkz. AnaForm -> "Çok Biçimlilik Demosu" butonu)
    // =====================================================================
    public interface IBilgiGosterilebilir
    {
        string BilgiGetir();
    }
}
