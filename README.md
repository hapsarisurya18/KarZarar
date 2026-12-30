# G32 - Kar Zarar Stok Takip Uygulaması

İşletme kâr ve zararının mal stokuna göre hesaplanmasını amaçlayan, C# Windows Forms ve MySQL tabanlı 4 katmanlı masaüstü uygulaması.

## Proje Ekibi
- Hapsari Surya Putri (G32)

## Bağlantılar
- GitHub Repository: [https://github.com/hapsarisurya18/KarZarar.git]
- GitHub Projects Panosu: [https://github.com/users/hapsarisurya18/projects/2]

## Teknolojiler ve Bağımlılıklar
- .NET: .NET 10.0 (Windows Forms)
- Veritabanı: MySQL
- Veri Erişimi: MySQL sürücü/bağımlılıkları (projedeki `.csproj` dosyalarına göre)

## Katmanlar
- `G32.Entities`: `Urun`, `SonucRaporu`
- `G32.DAL`: `Baglanti`, `UrunDAL`
- `G32.BLL`: `UrunBLL` (iş kuralları, doğrulama, raporlama)
- `G32.UI`: `Form1`, `SonucForm`

## Kurulum ve Yapılandırma
1. MySQL üzerinde boş bir veritabanı oluşturup `database/schema.sql` ve `database/seed.sql` dosyalarını sırayla çalıştırın.
2. `config.example.json` dosyasını kopyalayarak yerel ayar dosyanızı (ör. `config.local.json`) oluşturun ve kendi bağlantı bilgilerinizi girin. Yerel ayar dosyalarını ve `bin/`, `obj/`, `.vs/` klasörlerini GitHub'a yüklemeyin.
3. Çözümü Visual Studio'da açın, bağımlılıkları geri yükleyin ve derleyip çalıştırın.

## Kısa Kullanım
- `Form1` üzerinden ürün ekleme, güncelleme, silme ve stok hareketi (alış/satış/satış dışı) işlemlerini yapın.
- `SonucForm` üzerinden tarih/ürün filtreli kâr-zarar ve stok raporlarını görüntüleyin.

## Sürüm ve Katkı Notları
- Teslim Etiketi / Commit: `v1.0-final` (ilgili commit kimliği ve issue/PR bağlantıları eklenecektir)
