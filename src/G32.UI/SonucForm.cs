using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using G32.BLL;
using G32.Entities;

namespace G32.UI
{
    public class SonucForm : Form
    {
        private readonly UrunBLL _bll = new UrunBLL();
        private readonly List<Urun> _tumUrunler;
        private readonly CultureInfo _tr;

        private readonly ComboBox _cmbUrun;
        private readonly DateTimePicker _dtpBaslangic;
        private readonly DateTimePicker _dtpBitis;
        private readonly Button _btnHesapla;
        private readonly RichTextBox _rtbSonuc;

        public SonucForm(List<Urun> tumUrunler, CultureInfo tr)
        {
            _tumUrunler = tumUrunler ?? new List<Urun>();
            _tr = tr;

            Text = "Sonuç - Stok ve Kâr / Zarar Raporu";
            ClientSize = new System.Drawing.Size(820, 540);
            MinimumSize = new System.Drawing.Size(680, 400);
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var filtrePanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            _cmbUrun = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            _dtpBaslangic = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short };
            _dtpBitis = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short };
            _btnHesapla = new Button { Text = "Göster", Width = 85 };
            _btnHesapla.Click += (_, _) => RaporOlustur();

            filtrePanel.Controls.AddRange(new Control[]
            {
                new Label { Text = "Ürün:", AutoSize = true, Padding = new Padding(0, 6, 4, 0) },
                _cmbUrun,
                new Label { Text = "Başlangıç:", AutoSize = true, Padding = new Padding(10, 6, 4, 0) },
                _dtpBaslangic,
                new Label { Text = "Bitiş:", AutoSize = true, Padding = new Padding(10, 6, 4, 0) },
                _dtpBitis,
                _btnHesapla
            });

            _rtbSonuc = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = RichTextBoxScrollBars.Both,
                Font = new System.Drawing.Font("Consolas", 10f)
            };

            layout.Controls.Add(filtrePanel, 0, 0);
            layout.Controls.Add(_rtbSonuc, 0, 1);
            Controls.Add(layout);

            Load += (_, _) =>
            {
                DoldurFiltreler();
                RaporOlustur();
            };
        }

        private void DoldurFiltreler()
        {
            var isimler = _tumUrunler
                .Select(u => UrunBLL.UrunAdiNormalizeEt(u.Ad))
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(a => a)
                .Cast<object>()
                .ToList();

            isimler.Insert(0, "TÜMÜ");
            _cmbUrun.DataSource = isimler;
            _cmbUrun.SelectedIndex = 0;

            if (_tumUrunler.Count > 0)
            {
                DateTime minTarih = _tumUrunler.Min(u => u.Tarih.Date);
                DateTime maxTarih = _tumUrunler.Max(u => u.Tarih.Date);
                TarihAraliginiAyarla(minTarih, maxTarih);
            }
            else
            {
                DateTime bugun = DateTime.Today;
                TarihAraliginiAyarla(bugun, bugun);
            }
        }

        private void TarihAraliginiAyarla(DateTime baslangic, DateTime bitis)
        {
            DateTime minSinir = baslangic.AddYears(-1);
            DateTime maxSinir = bitis.AddYears(1);

            _dtpBaslangic.MinDate = DateTimePicker.MinimumDateTime;
            _dtpBaslangic.MaxDate = DateTimePicker.MaximumDateTime;
            _dtpBitis.MinDate = DateTimePicker.MinimumDateTime;
            _dtpBitis.MaxDate = DateTimePicker.MaximumDateTime;

            _dtpBaslangic.Value = baslangic;
            _dtpBitis.Value = bitis;

            _dtpBaslangic.MinDate = minSinir;
            _dtpBaslangic.MaxDate = maxSinir;
            _dtpBitis.MinDate = minSinir;
            _dtpBitis.MaxDate = maxSinir;
        }

        private void RaporOlustur()
        {
            DateTime bas = _dtpBaslangic.Value.Date;
            DateTime bit = _dtpBitis.Value.Date;
            if (bit < bas)
            {
                MessageBox.Show(
                    "Bitiş tarihi başlangıç tarihinden küçük olamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string seciliUrun = _cmbUrun.SelectedItem?.ToString() ?? "TÜMÜ";
            UrunRaporSonucu rapor = _bll.RaporOlustur(_tumUrunler, bas, bit, seciliUrun);

            var satirlar = new List<string>
            {
                $"Tarih Aralığı : {bas:dd.MM.yyyy} - {bit:dd.MM.yyyy}",
                $"Ürün Filtresi : {seciliUrun}",
                new string('=', 68)
            };

            foreach (var s in rapor.Satirlar)
            {
                var aciklamaParcalari = new List<string>();
                if (s.EklemeAdedi > 0) aciklamaParcalari.Add($"ekleme: {s.EklemeAdedi}");
                if (s.AzalmaAdedi > 0) aciklamaParcalari.Add($"azalma: {s.AzalmaAdedi}");
                if (s.SatisDisiAdedi > 0) aciklamaParcalari.Add($"satis disi: {s.SatisDisiAdedi}");

                string aciklamaMetni = aciklamaParcalari.Count > 0
                    ? string.Join(", ", aciklamaParcalari)
                    : "-";

                satirlar.Add($"Ürün Adı          : {s.UrunAdi}");
                satirlar.Add($"Satış / Satış Dışı: {s.SatisVeSatisDisi}");
                satirlar.Add($"Kalan Stok        : {s.KalanStok}");
                satirlar.Add($"Açıklama          : {aciklamaMetni}");
                satirlar.Add($"Toplam Kâr        : {s.ToplamKar.ToString("C2", _tr)}");
                satirlar.Add($"Toplam Zarar      : {s.ToplamZarar.ToString("C2", _tr)}");
                satirlar.Add($"Net Kâr           : {s.NetKar.ToString("C2", _tr)}");
                satirlar.Add(new string('-', 68));
            }

            satirlar.Add($"Toplam Kâr        : {rapor.GenelToplamKar.ToString("C2", _tr)}");
            satirlar.Add($"Toplam Zarar      : {rapor.GenelToplamZarar.ToString("C2", _tr)}");
            satirlar.Add($"Net Kâr           : {rapor.GenelNetKar.ToString("C2", _tr)}");

            _rtbSonuc.Text = string.Join(Environment.NewLine, satirlar);
        }
    }
}
