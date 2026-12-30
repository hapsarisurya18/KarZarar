using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using G32.BLL;
using G32.Entities;

namespace G32.UI
{
    public partial class Form1 : Form
    {
        private readonly UrunBLL _bll = new UrunBLL();
        private readonly CultureInfo _tr = new CultureInfo("tr-TR");
        private List<Urun> _mevcutUrunler = new List<Urun>();
        private int _seciliId = 0;

        public Form1()
        {
            InitializeComponent();
            dgvUrunler.DataBindingComplete += dgvUrunler_DataBindingComplete;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private SonucRaporu? Listele()
        {
            SonucRaporu rapor = _bll.ListeleVeRaporla();
            if (!rapor.Basarili)
            {
                MessageBox.Show(rapor.Mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            _mevcutUrunler = rapor.Urunler ?? new List<Urun>();

            dgvUrunler.DataSource = null;
            dgvUrunler.DataSource = _mevcutUrunler;
            return rapor;
        }

        private void dgvUrunler_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn col in dgvUrunler.Columns)
            {
                if (string.Equals(col.Name, "StokDegeri", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.DataPropertyName, "StokDegeri", StringComparison.OrdinalIgnoreCase))
                {
                    col.Visible = false;
                }
            }
        }

        private Urun FormdanUrunAl(string aciklama, int id = 0)
        {
            return new Urun
            {
                Id = id,
                Tarih = dtpTarih.Value,
                Ad = UrunBLL.UrunAdiNormalizeEt(txtAd.Text),
                Aciklama = aciklama,
                StokAdedi = Convert.ToInt32(numStok.Value),
                AlisFiyati = numAlis.Value,
                SatisFiyati = numSatis.Value
            };
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                numStok.Value <= 0 ||
                numAlis.Value <= 0 ||
                numSatis.Value <= 0)
            {
                MessageBox.Show("Tüm alanlar doldurulmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SonucRaporu sonuc = _bll.Ekle(FormdanUrunAl("ekleme"));
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı");

            if (sonuc.Basarili)
                Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                MessageBox.Show("Lütfen güncellenecek ürünü tablodan seçin.", "Uyarı");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                numStok.Value < 0 ||
                numAlis.Value <= 0)
            {
                MessageBox.Show("Tüm alanlar doldurulmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string aciklama = numSatis.Value == 0 ? "satis disi" : "ekleme";
            SonucRaporu sonuc = _bll.Guncelle(FormdanUrunAl(aciklama, _seciliId));
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı");

            if (sonuc.Basarili)
                Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                MessageBox.Show("Lütfen silinecek ürünü tablodan seçin.", "Uyarı");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili ürünü silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            SonucRaporu sonuc = _bll.Sil(_seciliId);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı");

            if (sonuc.Basarili)
            {
                _seciliId = 0;
                Listele();
            }
        }

        private void btnAzal_Click(object sender, EventArgs e)
        {
            string adNormalize = UrunBLL.UrunAdiNormalizeEt(txtAd.Text);
            int azaltmaMiktari = Convert.ToInt32(numStok.Value);

            if (string.IsNullOrWhiteSpace(adNormalize) ||
                azaltmaMiktari <= 0 ||
                numAlis.Value <= 0)
            {
                MessageBox.Show("Tüm alanlar doldurulmalıdır (Satış fiyatı hariç).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool kayitVar = _mevcutUrunler.Any(u =>
                string.Equals(UrunBLL.UrunAdiNormalizeEt(u.Ad), adNormalize, StringComparison.OrdinalIgnoreCase));

            if (!kayitVar)
            {
                MessageBox.Show("Girilen ürün adına ait kayıt bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kalanStok = UrunBLL.KalanStokHesapla(_mevcutUrunler, adNormalize);
            if (azaltmaMiktari > kalanStok)
            {
                MessageBox.Show(
                    $"Azaltma miktarı kalan stoktan fazla olamaz. Kalan stok: {kalanStok}",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string aciklama = numSatis.Value == 0 ? "satis disi" : "azalma";
            decimal satisFiyati = numSatis.Value == 0 ? 0m : numSatis.Value;

            // Yeni satır olarak ekle; mevcut kaydı değiştirme
            var yeniSatir = new Urun
            {
                Tarih = dtpTarih.Value,
                Ad = adNormalize,
                Aciklama = aciklama,
                StokAdedi = azaltmaMiktari,
                AlisFiyati = numAlis.Value,
                SatisFiyati = satisFiyati
            };

            SonucRaporu sonuc = _bll.Ekle(yeniSatir);
            MessageBox.Show(sonuc.Mesaj, sonuc.Basarili ? "Bilgi" : "Uyarı");

            if (sonuc.Basarili)
            {
                FormuTemizle();
                Listele();
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnSonuc_Click(object sender, EventArgs e)
        {
            SonucRaporu? rapor = Listele();
            if (rapor == null)
                return;

            using var sonucForm = new SonucForm(_mevcutUrunler, _tr);
            sonucForm.ShowDialog(this);
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUrunler.CurrentRow?.DataBoundItem is not Urun secili)
                return;

            _seciliId = secili.Id;
            txtAd.Text = UrunBLL.UrunAdiNormalizeEt(secili.Ad);
            dtpTarih.Value = secili.Tarih == default ? DateTime.Now : secili.Tarih;
            numStok.Value = Math.Clamp(secili.StokAdedi, numStok.Minimum, numStok.Maximum);
            numAlis.Value = Math.Clamp(secili.AlisFiyati, numAlis.Minimum, numAlis.Maximum);
            numSatis.Value = Math.Clamp(secili.SatisFiyati, numSatis.Minimum, numSatis.Maximum);
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            txtAd.Clear();
            dtpTarih.Value = DateTime.Now;
            numStok.Value = 0;
            numAlis.Value = 0;
            numSatis.Value = 0;
        }
    }
}