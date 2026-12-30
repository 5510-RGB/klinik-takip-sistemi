namespace KlinikTakip.Entities.Enums
{
    // Sabit değer kümeleri enum olarak tanımlanır; "sihirli metin" kullanımının önüne geçer.

    public enum KanGrubu
    {
        A_RhPozitif, A_RhNegatif,
        B_RhPozitif, B_RhNegatif,
        AB_RhPozitif, AB_RhNegatif,
        O_RhPozitif, O_RhNegatif
    }

    public enum SigortaTuru
    {
        Yok,
        SGK,
        OzelSigorta
    }

    public enum Brans
    {
        Dahiliye,
        Kardiyoloji,
        Pediatri,
        Ortopedi,
        GozHastaliklari,
        KulakBurunBogaz,
        Dermatoloji,
        Noroloji
    }

    public enum RandevuDurumu
    {
        Bekliyor,
        Tamamlandi,
        IptalEdildi
    }

    public enum RandevuTipi
    {
        Muayene,
        Kontrol,
        Acil
    }
}
