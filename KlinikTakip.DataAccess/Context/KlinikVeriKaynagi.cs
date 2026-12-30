using System.Text.Encodings.Web;
using System.Text.Json;
using KlinikTakip.Entities.Abstract;
using KlinikTakip.Entities.Concrete;
using KlinikTakip.Entities.Enums;

namespace KlinikTakip.DataAccess.Context
{
    // =====================================================================
    // Uygulamanın kalıcı JSON destekli veri kaynağı (Singleton tasarım deseni).
    // Tüm ekleme, güncelleme ve silme işlemleri otomatik olarak JSON dosyasına
    // yazılır; uygulama kapatılıp açıldığında kayıtlar korunur.
    //
    // [KAPSÜLLEME]
    //  - Constructor "private": dışarıdan "new KlinikVeriKaynagi()" yazılamaz.
    //  - Tek örneğe sadece "Ornek" property'si ile erişilir.
    //  - Listeler "internal": sadece DataAccess katmanı (repository'ler) görebilir.
    // =====================================================================
    public sealed class KlinikVeriKaynagi
    {
        private static readonly Lazy<KlinikVeriKaynagi> _ornek =
            new Lazy<KlinikVeriKaynagi>(() => new KlinikVeriKaynagi());

        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static KlinikVeriKaynagi Ornek => _ornek.Value;

        public string VeriDosyasiYolu { get; }

        internal List<Hasta> Hastalar { get; } = new List<Hasta>();
        internal List<Doktor> Doktorlar { get; } = new List<Doktor>();
        internal List<Randevu> Randevular { get; } = new List<Randevu>();

        private KlinikVeriKaynagi()
        {
            VeriDosyasiYolu = VeriDosyasiYolunuBelirle();

            if (!DosyadanYukle())
            {
                OrnekVerileriYukle();
                Kaydet();
            }
        }

        // Proje kök klasörü bulunursa "Veri/klinik_verileri.json" içine yazar (sunumda kolayca açıp göstermek için).
        private static string VeriDosyasiYolunuBelirle()
        {
            DirectoryInfo dizin = new DirectoryInfo(AppContext.BaseDirectory);
            while (dizin != null)
            {
                if (File.Exists(Path.Combine(dizin.FullName, "KlinikTakip.sln")))
                {
                    string veriKlasoru = Path.Combine(dizin.FullName, "Veri");
                    Directory.CreateDirectory(veriKlasoru);
                    return Path.Combine(veriKlasoru, "klinik_verileri.json");
                }
                dizin = dizin.Parent;
            }

            string varsayilanKlasor = Path.Combine(AppContext.BaseDirectory, "Veri");
            Directory.CreateDirectory(varsayilanKlasor);
            return Path.Combine(varsayilanKlasor, "klinik_verileri.json");
        }

        internal void Kaydet()
        {
            var paket = new VeriPaketi
            {
                Hastalar = Hastalar.Select(h => new HastaKayitModel
                {
                    Id = h.Id,
                    Ad = h.Ad,
                    Soyad = h.Soyad,
                    TcKimlikNo = h.TcKimlikNo,
                    Telefon = h.Telefon,
                    DogumTarihi = h.DogumTarihi,
                    KanGrubu = h.KanGrubu,
                    SigortaTuru = h.SigortaTuru,
                    Alerjiler = h.Alerjiler
                }).ToList(),
                Doktorlar = Doktorlar.Select(d => new DoktorKayitModel
                {
                    Id = d.Id,
                    Ad = d.Ad,
                    Soyad = d.Soyad,
                    TcKimlikNo = d.TcKimlikNo,
                    Telefon = d.Telefon,
                    DogumTarihi = d.DogumTarihi,
                    Unvan = d.Unvan,
                    Brans = d.Brans,
                    MuayeneUcreti = d.MuayeneUcreti
                }).ToList(),
                Randevular = Randevular.Select(r => new RandevuKayitModel
                {
                    Id = r.Id,
                    Tip = r switch
                    {
                        AcilRandevu => RandevuTipi.Acil,
                        KontrolRandevusu => RandevuTipi.Kontrol,
                        _ => RandevuTipi.Muayene
                    },
                    HastaId = r.HastaId,
                    DoktorId = r.DoktorId,
                    Tarih = r.Tarih,
                    Durum = r.Durum,
                    AciliyetSeviyesi = r is AcilRandevu acil ? acil.AciliyetSeviyesi : 3,
                    Notlar = r.Notlar
                }).ToList()
            };

            string json = JsonSerializer.Serialize(paket, JsonAyarlari);
            File.WriteAllText(VeriDosyasiYolu, json);
        }

        private bool DosyadanYukle()
        {
            if (!File.Exists(VeriDosyasiYolu)) return false;

            try
            {
                string json = File.ReadAllText(VeriDosyasiYolu);
                VeriPaketi paket = JsonSerializer.Deserialize<VeriPaketi>(json, JsonAyarlari);
                if (paket == null || paket.Doktorlar == null || paket.Hastalar == null || paket.Randevular == null)
                    return false;

                Hastalar.Clear();
                Doktorlar.Clear();
                Randevular.Clear();

                foreach (var h in paket.Hastalar)
                {
                    Hastalar.Add(new Hasta
                    {
                        Id = h.Id,
                        Ad = h.Ad,
                        Soyad = h.Soyad,
                        TcKimlikNo = h.TcKimlikNo,
                        Telefon = h.Telefon,
                        DogumTarihi = h.DogumTarihi,
                        KanGrubu = h.KanGrubu,
                        SigortaTuru = h.SigortaTuru,
                        Alerjiler = h.Alerjiler
                    });
                }

                foreach (var d in paket.Doktorlar)
                {
                    Doktorlar.Add(new Doktor
                    {
                        Id = d.Id,
                        Ad = d.Ad,
                        Soyad = d.Soyad,
                        TcKimlikNo = d.TcKimlikNo,
                        Telefon = d.Telefon,
                        DogumTarihi = d.DogumTarihi,
                        Unvan = d.Unvan,
                        Brans = d.Brans,
                        MuayeneUcreti = d.MuayeneUcreti
                    });
                }

                // [ÇOK BİÇİMLİLİK] Kaydedilen türe göre uygun alt sınıf nesnesi oluşturulur.
                foreach (var r in paket.Randevular)
                {
                    Hasta hasta = Hastalar.FirstOrDefault(x => x.Id == r.HastaId);
                    Doktor doktor = Doktorlar.FirstOrDefault(x => x.Id == r.DoktorId);
                    if (hasta == null || doktor == null) continue;

                    Randevu randevu = r.Tip switch
                    {
                        RandevuTipi.Acil => new AcilRandevu(hasta, doktor, r.Tarih, r.AciliyetSeviyesi, r.Notlar),
                        RandevuTipi.Kontrol => new KontrolRandevusu(hasta, doktor, r.Tarih, r.Notlar),
                        _ => new MuayeneRandevusu(hasta, doktor, r.Tarih, r.Notlar)
                    };
                    randevu.Id = r.Id;

                    // [KAPSÜLLEME] Durum doğrudan atanamaz; kendi davranış metotlarıyla geri yüklenir.
                    if (r.Durum == RandevuDurumu.Tamamlandi) randevu.Tamamla();
                    else if (r.Durum == RandevuDurumu.IptalEdildi) randevu.IptalEt();

                    Randevular.Add(randevu);
                }

                return Doktorlar.Count > 0 && Hastalar.Count > 0;
            }
            catch
            {
                Hastalar.Clear();
                Doktorlar.Clear();
                Randevular.Clear();
                return false;
            }
        }

        public void OrnekVerilereSifirla()
        {
            Hastalar.Clear();
            Doktorlar.Clear();
            Randevular.Clear();
            OrnekVerileriYukle();
            Kaydet();
        }

        private void OrnekVerileriYukle()
        {
            // ----------------------------- DOKTORLAR -----------------------------
            Doktorlar.AddRange(new[]
            {
                new Doktor { Id = 1, Ad = "Ahmet",  Soyad = "Yılmaz", TcKimlikNo = "12345678901", Telefon = "05321112233", DogumTarihi = new DateTime(1970, 3, 12), Unvan = "Prof. Dr.", Brans = Brans.Kardiyoloji, MuayeneUcreti = 1500 },
                new Doktor { Id = 2, Ad = "Elif",   Soyad = "Kaya",   TcKimlikNo = "23456789012", Telefon = "05332223344", DogumTarihi = new DateTime(1985, 7, 4),  Unvan = "Uzm. Dr.",  Brans = Brans.Pediatri,    MuayeneUcreti = 800 },
                new Doktor { Id = 3, Ad = "Mehmet", Soyad = "Demir",  TcKimlikNo = "34567890123", Telefon = "05343334455", DogumTarihi = new DateTime(1978, 11, 23), Unvan = "Doç. Dr.", Brans = Brans.Ortopedi,    MuayeneUcreti = 1200 },
                new Doktor { Id = 4, Ad = "Zeynep", Soyad = "Şahin",  TcKimlikNo = "45678901234", Telefon = "05354445566", DogumTarihi = new DateTime(1988, 1, 30), Unvan = "Uzm. Dr.",  Brans = Brans.Dahiliye,    MuayeneUcreti = 700 },
                new Doktor { Id = 5, Ad = "Can",    Soyad = "Öztürk", TcKimlikNo = "56789012345", Telefon = "05365556677", DogumTarihi = new DateTime(1982, 9, 15), Unvan = "Uzm. Dr.",  Brans = Brans.Dermatoloji, MuayeneUcreti = 900 }
            });

            // ----------------------------- HASTALAR ------------------------------
            Hastalar.AddRange(new[]
            {
                new Hasta { Id = 1, Ad = "Ayşe",   Soyad = "Çelik",  TcKimlikNo = "11122233344", Telefon = "05401234567", DogumTarihi = new DateTime(1990, 5, 20), KanGrubu = KanGrubu.A_RhPozitif,  SigortaTuru = SigortaTuru.SGK },
                new Hasta { Id = 2, Ad = "Mustafa",Soyad = "Arslan", TcKimlikNo = "22233344455", Telefon = "05412345678", DogumTarihi = new DateTime(1965, 2, 8),  KanGrubu = KanGrubu.O_RhNegatif,  SigortaTuru = SigortaTuru.OzelSigorta, Alerjiler = "Penisilin" },
                new Hasta { Id = 3, Ad = "Fatma",  Soyad = "Koç",    TcKimlikNo = "33344455566", Telefon = "05423456789", DogumTarihi = new DateTime(2015, 8, 14), KanGrubu = KanGrubu.B_RhPozitif,  SigortaTuru = SigortaTuru.SGK },
                new Hasta { Id = 4, Ad = "Emre",   Soyad = "Aydın",  TcKimlikNo = "44455566677", Telefon = "05434567890", DogumTarihi = new DateTime(1998, 12, 1), KanGrubu = KanGrubu.AB_RhPozitif, SigortaTuru = SigortaTuru.Yok },
                new Hasta { Id = 5, Ad = "Selin",  Soyad = "Yıldız", TcKimlikNo = "55566677788", Telefon = "05445678901", DogumTarihi = new DateTime(1975, 4, 17), KanGrubu = KanGrubu.A_RhNegatif,  SigortaTuru = SigortaTuru.OzelSigorta, Alerjiler = "Polen, Toz" },
                new Hasta { Id = 6, Ad = "Burak",  Soyad = "Polat",  TcKimlikNo = "66677788899", Telefon = "05456789012", DogumTarihi = new DateTime(1955, 10, 3), KanGrubu = KanGrubu.O_RhPozitif,  SigortaTuru = SigortaTuru.SGK },
                new Hasta { Id = 7, Ad = "Deniz",  Soyad = "Kurt",   TcKimlikNo = "77788899900", Telefon = "05467890123", DogumTarihi = new DateTime(2010, 6, 25), KanGrubu = KanGrubu.B_RhNegatif,  SigortaTuru = SigortaTuru.SGK },
                new Hasta { Id = 8, Ad = "Gizem",  Soyad = "Özkan",  TcKimlikNo = "88899900011", Telefon = "05478901234", DogumTarihi = new DateTime(1993, 3, 9),  KanGrubu = KanGrubu.AB_RhNegatif, SigortaTuru = SigortaTuru.Yok, Alerjiler = "Aspirin" }
            });

            // ----------------------------- RANDEVULAR ----------------------------
            // [ÇOK BİÇİMLİLİK] Farklı türdeki randevular aynı List<Randevu> içine eklenir.
            for (int i = 0; i < 36; i++)
            {
                Doktor doktor = Doktorlar[i % Doktorlar.Count];
                Hasta hasta = Hastalar[(i * 3) % Hastalar.Count];
                DateTime tarih = DateTime.Today.AddDays(-120 + i * 4).AddHours(9 + i % 8);

                Randevu randevu;
                if (i % 7 == 0)
                    randevu = new AcilRandevu(hasta, doktor, tarih, 1 + i % 5, "Acil başvuru");
                else if (i % 3 == 0)
                    randevu = new KontrolRandevusu(hasta, doktor, tarih, "Tahlil sonuç kontrolü");
                else
                    randevu = new MuayeneRandevusu(hasta, doktor, tarih, "Genel muayene");

                randevu.Id = i + 1;

                if (tarih < DateTime.Now)
                {
                    if (i % 9 == 4) randevu.IptalEt();
                    else randevu.Tamamla();
                }

                Randevular.Add(randevu);
            }
        }

        // ----------------- JSON serileştirme için iç modeller [KAPSÜLLEME: private] -----------------
        private sealed class VeriPaketi
        {
            public List<HastaKayitModel> Hastalar { get; set; } = new();
            public List<DoktorKayitModel> Doktorlar { get; set; } = new();
            public List<RandevuKayitModel> Randevular { get; set; } = new();
        }

        private sealed class HastaKayitModel
        {
            public int Id { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string TcKimlikNo { get; set; }
            public string Telefon { get; set; }
            public DateTime DogumTarihi { get; set; }
            public KanGrubu KanGrubu { get; set; }
            public SigortaTuru SigortaTuru { get; set; }
            public string Alerjiler { get; set; }
        }

        private sealed class DoktorKayitModel
        {
            public int Id { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string TcKimlikNo { get; set; }
            public string Telefon { get; set; }
            public DateTime DogumTarihi { get; set; }
            public string Unvan { get; set; }
            public Brans Brans { get; set; }
            public decimal MuayeneUcreti { get; set; }
        }

        private sealed class RandevuKayitModel
        {
            public int Id { get; set; }
            public RandevuTipi Tip { get; set; }
            public int HastaId { get; set; }
            public int DoktorId { get; set; }
            public DateTime Tarih { get; set; }
            public RandevuDurumu Durum { get; set; }
            public int AciliyetSeviyesi { get; set; }
            public string Notlar { get; set; }
        }
    }
}
