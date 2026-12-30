using System;
using System.Collections.Generic;
using System.Linq;
using G32.DAL;
using G32.Entities;

namespace G32.BLL
{
    public sealed class UrunRaporSatiri
    {
        public string UrunAdi { get; set; } = string.Empty;
        public int SatisVeSatisDisi { get; set; }
        public int KalanStok { get; set; }
        public int EklemeAdedi { get; set; }
        public int AzalmaAdedi { get; set; }
        public int SatisDisiAdedi { get; set; }
        public decimal ToplamKar { get; set; }
        public decimal ToplamZarar { get; set; }
        public decimal NetKar => ToplamKar - ToplamZarar;
    }

    public sealed class UrunRaporSonucu
    {
        public List<UrunRaporSatiri> Satirlar { get; set; } = new List<UrunRaporSatiri>();
        public decimal GenelToplamKar { get; set; }
        public decimal GenelToplamZarar { get; set; }
        public decimal GenelNetKar => GenelToplamKar - GenelToplamZarar;
    }

    public class UrunBLL
    {
        private readonly UrunDAL _dal = new UrunDAL();

        private static readonly HashSet<string> GecerliAciklamalar = new(StringComparer.OrdinalIgnoreCase)
        {
            "ekleme",
            "azalma",
            "satis disi"
        };

        public static string UrunAdiNormalizeEt(string? ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return string.Empty;

            var parcalar = ad.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parcalar);
        }

        public static decimal BirimKarZararHesapla(Urun kayit)
        {
            string tip = (kayit.Aciklama ?? string.Empty).Trim().ToLowerInvariant();

            if (tip == "azalma")
                return kayit.SatisFiyati - kayit.AlisFiyati;

            if (tip == "satis disi")
                return -kayit.AlisFiyati;

            return 0m;
        }

        public static int KalanStokHesapla(IEnumerable<Urun> kayitlar, string urunAdi)
        {
            string hedef = UrunAdiNormalizeEt(urunAdi);
            int kalan = 0;

            foreach (var kayit in kayitlar)
            {
                if (!string.Equals(UrunAdiNormalizeEt(kayit.Ad), hedef, StringComparison.OrdinalIgnoreCase))
                    continue;

                string tip = (kayit.Aciklama ?? string.Empty).Trim().ToLowerInvariant();
                if (tip == "ekleme")
                    kalan += kayit.StokAdedi;
                else if (tip == "azalma" || tip == "satis disi")
                    kalan -= kayit.StokAdedi;
            }

            return kalan;
        }

        public SonucRaporu ListeleVeRaporla()
        {
            try
            {
                List<Urun> urunler = _dal.TumunuGetir() ?? new List<Urun>();
                return new SonucRaporu
                {
                    Basarili = true,
                    Mesaj = "Kayıtlar listelendi.",
                    Urunler = urunler
                };
            }
            catch (Exception ex)
            {
                return new SonucRaporu
                {
                    Basarili = false,
                    Mesaj = $"Listeleme hatası: {ex.Message}",
                    Urunler = new List<Urun>()
                };
            }
        }

        public SonucRaporu Ekle(Urun urun)
        {
            if (!KayitGecerliMi(urun, stokSifirOlabilir: false, out string hata))
                return new SonucRaporu { Basarili = false, Mesaj = hata };

            try
            {
                _dal.Ekle(urun);
                return new SonucRaporu { Basarili = true, Mesaj = "Kayıt eklendi." };
            }
            catch (Exception ex)
            {
                return new SonucRaporu { Basarili = false, Mesaj = $"Ekleme hatası: {ex.Message}" };
            }
        }

        public SonucRaporu Guncelle(Urun urun)
        {
            if (urun.Id <= 0)
                return new SonucRaporu { Basarili = false, Mesaj = "Geçerli bir kayıt seçilmelidir." };

            if (!KayitGecerliMi(urun, stokSifirOlabilir: true, out string hata))
                return new SonucRaporu { Basarili = false, Mesaj = hata };

            try
            {
                _dal.Guncelle(urun);
                return new SonucRaporu { Basarili = true, Mesaj = "Kayıt güncellendi." };
            }
            catch (Exception ex)
            {
                return new SonucRaporu { Basarili = false, Mesaj = $"Güncelleme hatası: {ex.Message}" };
            }
        }

        public SonucRaporu Sil(int id)
        {
            if (id <= 0)
                return new SonucRaporu { Basarili = false, Mesaj = "Geçerli bir kayıt seçilmelidir." };

            try
            {
                _dal.Sil(id);
                return new SonucRaporu { Basarili = true, Mesaj = "Kayıt silindi." };
            }
            catch (Exception ex)
            {
                return new SonucRaporu { Basarili = false, Mesaj = $"Silme hatası: {ex.Message}" };
            }
        }

        public UrunRaporSonucu RaporOlustur(
            IEnumerable<Urun> tumUrunler,
            DateTime baslangic,
            DateTime bitis,
            string? seciliUrun)
        {
            DateTime bas = baslangic.Date;
            DateTime bit = bitis.Date;
            string filtreUrun = string.IsNullOrWhiteSpace(seciliUrun) ? "TÜMÜ" : UrunAdiNormalizeEt(seciliUrun);

            var filtreli = (tumUrunler ?? Enumerable.Empty<Urun>())
                .Where(u => u.Tarih.Date >= bas && u.Tarih.Date <= bit)
                .Where(u => filtreUrun.Equals("TÜMÜ", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(UrunAdiNormalizeEt(u.Ad), filtreUrun, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var gruplar = filtreli
                .GroupBy(u => UrunAdiNormalizeEt(u.Ad), StringComparer.OrdinalIgnoreCase)
                .Where(g => !string.IsNullOrWhiteSpace(g.Key))
                .OrderBy(g => g.Key);

            var sonuc = new UrunRaporSonucu();

            foreach (var grup in gruplar)
            {
                int eklemeAdedi = 0;
                int azalmaAdedi = 0;
                int satisDisiAdedi = 0;
                decimal urunKar = 0m;
                decimal urunZarar = 0m;

                foreach (var kayit in grup)
                {
                    string tip = (kayit.Aciklama ?? string.Empty).Trim().ToLowerInvariant();

                    if (tip == "ekleme")
                    {
                        eklemeAdedi += kayit.StokAdedi;
                    }
                    else if (tip == "azalma" || tip == "satis disi")
                    {
                        if (tip == "azalma")
                            azalmaAdedi += kayit.StokAdedi;
                        else
                            satisDisiAdedi += kayit.StokAdedi;

                        decimal satirKarZarar = BirimKarZararHesapla(kayit) * kayit.StokAdedi;
                        if (satirKarZarar > 0m)
                            urunKar += satirKarZarar;
                        else if (satirKarZarar < 0m)
                            urunZarar += Math.Abs(satirKarZarar);
                    }
                }

                int satisVeSatisDisi = azalmaAdedi + satisDisiAdedi;
                var satir = new UrunRaporSatiri
                {
                    UrunAdi = grup.Key,
                    SatisVeSatisDisi = satisVeSatisDisi,
                    KalanStok = eklemeAdedi - satisVeSatisDisi,
                    EklemeAdedi = eklemeAdedi,
                    AzalmaAdedi = azalmaAdedi,
                    SatisDisiAdedi = satisDisiAdedi,
                    ToplamKar = urunKar,
                    ToplamZarar = urunZarar
                };

                sonuc.Satirlar.Add(satir);
                sonuc.GenelToplamKar += urunKar;
                sonuc.GenelToplamZarar += urunZarar;
            }

            return sonuc;
        }

        private static bool KayitGecerliMi(Urun urun, bool stokSifirOlabilir, out string hata)
        {
            urun.Ad = UrunAdiNormalizeEt(urun.Ad);
            string tip = (urun.Aciklama ?? string.Empty).Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(urun.Ad))
            {
                hata = "Ürün adı boş olamaz.";
                return false;
            }

            if (!GecerliAciklamalar.Contains(tip))
            {
                hata = "Geçersiz açıklama türü.";
                return false;
            }

            if (stokSifirOlabilir ? urun.StokAdedi < 0 : urun.StokAdedi <= 0)
            {
                hata = "Stok adedi geçersiz.";
                return false;
            }

            if (urun.AlisFiyati <= 0m)
            {
                hata = "Alış fiyatı sıfırdan büyük olmalıdır.";
                return false;
            }

            urun.Aciklama = tip;
            hata = string.Empty;
            return true;
        }
    }
}