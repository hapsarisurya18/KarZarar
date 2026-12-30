# G32 — İşletme Kar ve Zararının Mal Stokuna Göre Hesaplanması (`KarZarar`)

**Ders:** IYZ2209 — Nesne Yönelimli Programlama (2026-2027 Güz Dönemi)

**Kurum:** Bursa Uludağ Üniversitesi, Yönetim Bilişim Sistemleri Bölümü

**Grup / Öğrenci:** G32 — Hapsari Surya Putri (Bireysel Proje)

> *Not: Kişisel veri gizliliği gereği bu belgede öğrenci numarası, parola veya bağlantı bilgisi yer almamaktadır.*

## 1. Onaylı Kapsam

### Problem ve Amaç

Küçük ve orta ölçekli işletmelerin mal stok hareketlerini (`ekleme`, `azalma`, `satis disi`), alış/satış birim fiyatlarını ve bu hareketlere bağlı kar-zarar durumunu düzenli bir şekilde takip edebilmesini sağlayan masaüstü bir uygulama geliştirmektir.

### Temel İşlevler

* **Ürün ve Stok Kayıt Yönetimi (CRUD):** Yeni kayıt ekleme, listeleme, güncelleme ve silme.

* **Arama ve Filtreleme:** `SonucForm` ekranında tarih aralığı ve ürün adına göre rapor filtreleme.

* **Temel İş Süreçleri ve İş Kuralları (`UrunBLL`):**

  * Ürün adı normalizasyonu (`UrunAdiNormalizeEt`).

  * Negatif stok engelleme: `azalma` ve `satis disi` işlemlerinde mevcut stoktan fazla çıkış yapılmasına izin verilmemesi.

  * Kar/zarar hesaplama: Satış (`azalma`) işlemlerinde satış fiyatı ile alış fiyatı farkının hesaplanması; `satis disi` (fire/kayıp vb.) işlemlerin alış fiyatı üzerinden zarar olarak kaydedilmesi.

* **Raporlama:** Seçili filtrelere göre toplam kar, zarar ve net durum özetinin gösterilmesi.

### Kapsam Dışı Bırakılan Özellikler

* Çoklu kullanıcı girişi ve rol bazlı yetkilendirme (Admin/Personel ayrımı).

* Barkod okuyucu entegrasyonu ve otomatik fatura/PDF çıktısı üretimi.

* Canlı sunucu/bulut senkronizasyonu (uygulama yapılandırmaya bağlı yerel/kurumsal MySQL üzerinde çalışır).

## 2. Sınıf İlişkileri ve Veri Modeli Şeması

### 4 Katmanlı Mimari (`src/`)

Uygulama, sorumlulukların ayrılması ilkesine göre dört ayrı projede düzenlenmiştir:

| Katman | Proje Adı | Sorumluluk | Öne Çıkan Sınıflar | 
| ----- | ----- | ----- | ----- | 
| **Sunum (UI)** | `G32.UI` | Kullanıcı girdilerini alır, `BLL` katmanını çağırır ve sonuçları gösterir. | `Form1`, `SonucForm` | 
| **İş Mantığı (BLL)** | `G32.BLL` | Doğrulama, normalizasyon, stok kontrolü ve kar-zarar hesaplamalarını yürütür. | `UrunBLL`, `UrunRaporSonucu` | 
| **Veri Erişimi (DAL)** | `G32.DAL` | Parametreli MySQL sorgularını çalıştırır, verileri okur/yazar. | `UrunDAL` | 
| **Model (Entities)** | `G32.Entities` | Katmanlar arasında taşınan ortak veri sınıflarını barındırır. | `Urun`, `SonucRaporu` | 

### Katmanlar Arası Akış (Metin Diyagramı)

```
[ G32.UI ]  (Form1 / SonucForm)
    │  Kullanıcı verisi / Filtre talebi
    ▼
[ G32.BLL ] (UrunBLL)
    │  Doğrulama, Normalizasyon, Stok & Kar/Zarar Kuralları
    ▼
[ G32.DAL ] (UrunDAL)
    │  Parametreli SQL (MySQL)
    ▼
[ MySQL Veritabanı ] (g32_karzarar)

* Ortak Modeller: [ G32.Entities ] (Urun, SonucRaporu) tüm katmanlar tarafından kullanılır.

```

### Veri Modeli (MySQL)

* **Veritabanı:** `g32_karzarar` (kurulum ve örnek veri betikleri `database/` klasöründedir).

* **Temel Tablo Yapısı:** Ürün/stok hareket kayıtlarını tutan tablo (birincil anahtar `Id`, ürün adı, işlem türü \[`ekleme`/`azalma`/`satis disi`\], miktar, alış fiyatı, satış fiyatı, işlem tarihi).

* **Güvenlik ve Tutarlılık:** Tüm SQL sorguları parametreli olarak çalıştırılır. Bağlantı ayarları kaynak kodda sabit tutulmaz; depoda yalnızca boş şablon olarak `config.example.json` bulunur.

## 3. Kullanım Senaryoları ve Test Sonuçları

Aşağıdaki 6 senaryo uygulama üzerinde çalıştırılmış ve veritabanı tutarlılığı doğrulanmıştır. *(Kendi test verilerinize göre tarih veya miktar örneklerini güncelleyebilirsiniz.)*

| No | Senaryo Adı | Başlangıç Verisi | Adımlar | Beklenen Sonuç | Gerçekleşen Sonuç | Durum | 
| ----- | ----- | ----- | ----- | ----- | ----- | ----- | 
| **1** | Başarılı Stok Ekleme (`ekleme`) | Veritabanında `kalem` kaydı yok veya mevcut stok biliniyor. | Ürün adı `"  kalem  "`, işlem `ekleme`, geçerli miktar, alış fiyatı ve satış fiyatı girilip kaydedilir. | Ürün adı normalize edilir, kayıt eklenir ve stok artar. | Başarılı mesajı gösterildi, kayıt veritabanına normalize edilmiş şekilde eklendi. | Başarılı | 
| **2** | Başarılı Satış / Azalma (`azalma`) | Yeterli stoku bulunan bir ürün mevcut. | Mevcut stoktan az/eşit bir miktarla `azalma` , alış fiyatı ve sıfırdan yukarıya doğru sayıları içerebilen satış fiyatı girilip kaydedilir. | Stok düşer; satış ve alış fiyatı üzerinden kar/zarar doğru hesaplanır. | İşlem onaylandı, rapor ekranında kar/zarar tutarı doğru göründü. | Başarılı | 
| **3** | Negatif Stok Engelleme (Hatalı `azalma`) | Ürünün mevcut stoku ör. `5`. | Aynı ürün için miktar `10` girilerek `azalma` denenir. | İşlem reddedilir, anlaşılır uyarı verilir; veritabanında stok `5` olarak kalır. | Uyarı mesajı gösterildi, veritabanına hatalı çıkış kaydı eklenmedi. | Başarılı | 
| **4** | Satış Dışı Çıkış (`satis disi`) | Yeterli stoku bulunan bir ürün mevcut. | İşlem türü `satis disi` seçilip geçerli miktar ile kaydedilir. | Stok düşer; işlem tutarı `AlisFiyati` üzerinden zarar olarak kaydedilir. | Kayıt oluşturuldu ve raporda zarar hanesine doğru yansıdı. | Başarılı | 
| **5** | Kayıt Güncelleme ve Silme (`Guncelle` / `Sil`) | Listede seçilebilir bir ürün kaydı mevcut. | Kayıt seçilip fiyat/miktar güncellenir; ardından test amaçlı silme işlemi uygulanır. | Geçerli kayıt hatasız güncellenir ve silme sonrası listeden kalkar. | `Guncelle` ve `Sil` işlemleri hatasız çalıştı, liste ve veritabanı tutarlı kaldı. | Başarılı | 
| **6** | Rapor Filtreleme (`SonucForm`) | Farklı tarih ve ürünlere ait kayıtlar mevcut. | `SonucForm` açılıp tarih aralığı ve ürün adı filtresi uygulanır. | Yalnızca filtreye uyan kayıtlar listelenir ve toplam kar/zarar özeti güncellenir. | Filtreli liste ve toplam özet değerleri beklenen şekilde görüntülendi. | Başarılı | 

## 4. Bilinen Eksikler

* Kapsamlı kullanıcı oturumu (Login) ve yetkilendirme modülü bulunmamaktadır.

* Rapor ekranı için Excel/PDF dışa aktarım özelliği eklenmemiştir.

* Ürün adı/işlem türü için ayrı ilişkisel referans tabloları (ör. kategori tablosu) yerine mevcut sade tablo yapısı kullanılmaktadır.

## 5. Kaynaklar ve Yapay Zeka Kullanımı

* **Resmî Dokümantasyon:** Microsoft Learn (.NET Windows Forms), MySQL Connector/NET belgeleri, GitHub Docs (Projects, Branch & Pull Request).

* **Yapay Zeka Desteği:** Proje geliştirme sürecinde karşılaşılan derleme/dosya kilitleme hatalarının (`MSB30xx`, `CS1061`) giderilmesi, Git/GitHub iş akışı adımlarının planlanması ve bu dokümantasyon şablonunun oluşturulması amacıyla yapay zeka desteğinden yararlanılmıştır. Teslim edilen kodların çalışma mantığı ve test doğrulamaları öğrenci tarafından kontrol edilmiştir.