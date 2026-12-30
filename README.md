# Klinik Takip Sistemi (C# · .NET 10 · DevExpress v26.2 WinForms)

Nesne yönelimli programlama (OOP) ilkelerine uygun, **4 katmanlı mimaride** geliştirilmiş modern klinik takip uygulaması.

## 1. Çalıştırma

1. **.NET 10 SDK** ve **DevExpress WinForms v26.2.3** kuruludur (`nuget.config` yerel paket klasörüne ayarlıdır).
2. Klasördeki **`Calistir.bat`** dosyasına çift tıklayarak veya terminalden `dotnet run --project KlinikTakip.UI` komutuyla çalıştırabilirsiniz.
3. Tüm ekleme, düzenleme ve silme işlemleri otomatik olarak **`Veri/klinik_verileri.json`** dosyasına kaydedilir; uygulamayı kapatıp açtığınızda verileriniz korunur. İsterseniz Ribbon menüdeki **"Örnek Verilere Sıfırla"** butonuyla başlangıç verilerine dönebilirsiniz.

## 2. Katmanlı Mimari Diyagramı

```mermaid
flowchart TD
    UI["KlinikTakip.UI (Sunum Katmanı)<br/>RibbonForm · AccordionControl · GridControl · DashboardViewer"]
    BLL["KlinikTakip.Business (İş Katmanı)<br/>IService&lt;T&gt; · ManagerBase&lt;T&gt; · Hasta/Doktor/RandevuManager · RandevuFabrikasi"]
    DAL["KlinikTakip.DataAccess (Veri Erişim Katmanı)<br/>IRepository&lt;T&gt; · InMemoryRepository&lt;T&gt; · KlinikVeriKaynagi (JSON)"]
    ENT["KlinikTakip.Entities (Varlık Katmanı)<br/>BaseEntity · Kisi · Hasta · Doktor · Randevu · Muayene/Kontrol/Acil"]

    UI -->|"IService arayüzleri"| BLL
    BLL -->|"IRepository arayüzleri"| DAL
    UI --> ENT
    BLL --> ENT
    DAL --> ENT
```

## 3. OOP UML Sınıf Diyagramı

> Uygulama içindeki **"Mimari & UML"** menüsünden de bu diyagramı etkileşimli olarak açıp sınıf kutularına tıklayarak sunum notlarını gösterebilirsiniz.

```mermaid
classDiagram
    class IBilgiGosterilebilir {
        <<interface>>
        +BilgiGetir() string
    }

    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime OlusturmaTarihi
    }

    class Kisi {
        <<abstract>>
        -string _ad
        -string _soyad
        -string _tcKimlikNo
        -string _telefon
        +int Yas
        +string Rol*
        +BilgiGetir() string
    }

    class Hasta {
        +KanGrubu KanGrubu
        +SigortaTuru SigortaTuru
        +decimal IndirimOrani
        +BilgiGetir() string
    }

    class Doktor {
        -decimal _muayeneUcreti
        +string Unvan
        +Brans Brans
        +BilgiGetir() string
    }

    class Randevu {
        <<abstract>>
        +Hasta Hasta
        +Doktor Doktor
        +RandevuDurumu Durum
        +TimeSpan Sure
        +UcretHesapla()* decimal
        +Tamamla()
        +IptalEt()
    }

    class MuayeneRandevusu {
        +UcretHesapla() decimal
    }

    class KontrolRandevusu {
        +TimeSpan Sure
        +UcretHesapla() decimal
    }

    class AcilRandevu {
        +int AciliyetSeviyesi
        +TimeSpan Sure
        +UcretHesapla() decimal
        +BilgiGetir() string
    }

    BaseEntity <|-- Kisi
    BaseEntity <|-- Randevu
    IBilgiGosterilebilir <|.. Kisi
    IBilgiGosterilebilir <|.. Randevu
    Kisi <|-- Hasta
    Kisi <|-- Doktor
    Randevu <|-- MuayeneRandevusu
    Randevu <|-- KontrolRandevusu
    Randevu <|-- AcilRandevu
```

## 4. Sunum İçin OOP İlkeleri Haritası

Kodda her ilke `[KALITIM]`, `[KAPSÜLLEME]`, `[ÇOK BİÇİMLİLİK]`, `[SOYUTLAMA]` etiketli Türkçe yorumlarla işaretlenmiştir (`Ctrl+Shift+F` ile aratabilirsiniz).

| İlke | Nerede? | Ne gösteriyor? |
|---|---|---|
| **Kalıtım** | `Kisi → Hasta, Doktor` | Ortak kişi bilgileri tek yerde, alt sınıflar miras alır |
| **Kalıtım** | `Randevu → Muayene/Kontrol/AcilRandevu` | Ortak randevu özellikleri tek yerde |
| **Kalıtım** | `ManagerBase<T>`, `InMemoryRepository<T>`, `BaseListeControl<T>`, `BaseKayitForm → KisiKayitForm` | Tüm katmanlarda kod tekrarını önleme |
| **Kapsülleme** | `Kisi.TcKimlikNo`, `Ad`, `Telefon`, `DogumTarihi` | `private` alan + doğrulamalı `set` |
| **Kapsülleme** | `Doktor.MuayeneUcreti`, `AcilRandevu.AciliyetSeviyesi` | Geçersiz değer atanamaz |
| **Kapsülleme** | `Randevu.Durum { get; private set; }` | Durum sadece `Tamamla()` / `IptalEt()` ile değişir |
| **Kapsülleme** | `BaseEntity.Id { get; internal set; }` + `InternalsVisibleTo` | Id'yi arayüz katmanı değiştiremez |
| **Çok biçimlilik** | `Randevu.UcretHesapla()` (abstract) / `Sure` (virtual) | Her randevu türü farklı ücret ve süre hesaplar |
| **Çok biçimlilik** | `Kisi.BilgiGetir()`, `Rol` → Hasta/Doktor override | Aynı çağrı, farklı çıktı |
| **Çok biçimlilik** | `RandevuFabrikasi.Olustur()` | Dönüş tipi `Randevu`, gerçek nesne alt sınıf |
| **Çok biçimlilik** | `HastaRepository.Update()` / `DoktorRepository.Update()` | `override` ile referans koruyarak güncelleme |
| **Soyutlama** | `IRepository<T>`, `IService<T>`, `IBilgiGosterilebilir` | Sözleşme tabanlı katmanlar arası iletişim |

## 5. Arayüz ve Sunum Özellikleri

- **Modern Office 365 Ribbon + Sol Accordion Menü** ve **Canlı Tema / Renk Paleti Değiştirici** (Açık/Koyu tema)
- **KPI Özet Kartları** ve Grid hücrelerinde **Renkli Durum/Tür Rozetleri (Pill Badges)**
- **Tam CRUD (Ekle / Düzenle / Sil / Listele):** Satıra çift tıklayarak veya *Düzenle* butonuyla kayıt güncelleme
- **Kalıcı JSON Kaydı (`Veri/klinik_verileri.json`)** ve tek tıkla **Örnek Verilere Sıfırlama**
- **DevExpress Baskı Önizleme / PDF İndirme (`ShowRibbonPrintPreview`)** ve **Excel'e Aktarma**
- **Etkileşimli Mimari & UML Sınıf Diyagramı** sekmesi ve **Çok Biçimlilik Canlı Demosu**
