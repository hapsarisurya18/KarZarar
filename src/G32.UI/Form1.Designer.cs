using System;
using System.Windows.Forms;

namespace G32.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtAd;
        private DateTimePicker dtpTarih;
        private NumericUpDown numStok;
        private NumericUpDown numAlis;
        private NumericUpDown numSatis;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnAzal;
        private Button btnYenile;
        private Button btnSonuc;
        private DataGridView dgvUrunler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtAd = new TextBox();
            this.dtpTarih = new DateTimePicker();
            this.numStok = new NumericUpDown();
            this.numAlis = new NumericUpDown();
            this.numSatis = new NumericUpDown();
            this.btnEkle = new Button();
            this.btnGuncelle = new Button();
            this.btnSil = new Button();
            this.btnAzal = new Button();
            this.btnYenile = new Button();
            this.btnSonuc = new Button();
            this.dgvUrunler = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.numStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAlis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.SuspendLayout();

            var lblAd = new Label { Text = "Ad:", Location = new System.Drawing.Point(16, 18), AutoSize = true };
            this.txtAd.Location = new System.Drawing.Point(70, 15);
            this.txtAd.Size = new System.Drawing.Size(340, 23);

            var lblTarih = new Label { Text = "Tarih:", Location = new System.Drawing.Point(440, 18), AutoSize = true };
            this.dtpTarih.Location = new System.Drawing.Point(490, 15);
            this.dtpTarih.Size = new System.Drawing.Size(350, 23);

            var lblStok = new Label { Text = "Stok:", Location = new System.Drawing.Point(16, 54), AutoSize = true };
            this.numStok.Location = new System.Drawing.Point(70, 51);
            this.numStok.Size = new System.Drawing.Size(140, 23);
            this.numStok.Maximum = 1000000;

            var lblAlis = new Label { Text = "Alış:", Location = new System.Drawing.Point(240, 54), AutoSize = true };
            this.numAlis.DecimalPlaces = 2;
            this.numAlis.Location = new System.Drawing.Point(285, 51);
            this.numAlis.Size = new System.Drawing.Size(160, 23);
            this.numAlis.Maximum = 100000000;

            var lblSatis = new Label { Text = "Satış:", Location = new System.Drawing.Point(475, 54), AutoSize = true };
            this.numSatis.DecimalPlaces = 2;
            this.numSatis.Location = new System.Drawing.Point(525, 51);
            this.numSatis.Size = new System.Drawing.Size(160, 23);
            this.numSatis.Maximum = 100000000;

            this.btnEkle.Text = "Ekle";
            this.btnEkle.Location = new System.Drawing.Point(16, 92);
            this.btnEkle.Size = new System.Drawing.Size(100, 32);
            this.btnEkle.Click += new EventHandler(this.btnEkle_Click);

            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Location = new System.Drawing.Point(124, 92);
            this.btnGuncelle.Size = new System.Drawing.Size(100, 32);
            this.btnGuncelle.Click += new EventHandler(this.btnGuncelle_Click);

            this.btnSil.Text = "Sil";
            this.btnSil.Location = new System.Drawing.Point(232, 92);
            this.btnSil.Size = new System.Drawing.Size(100, 32);
            this.btnSil.Click += new EventHandler(this.btnSil_Click);

            this.btnAzal.Text = "Azalt";
            this.btnAzal.Location = new System.Drawing.Point(340, 92);
            this.btnAzal.Size = new System.Drawing.Size(100, 32);
            this.btnAzal.Click += new EventHandler(this.btnAzal_Click);

            this.btnYenile.Text = "Yenile";
            this.btnYenile.Location = new System.Drawing.Point(448, 92);
            this.btnYenile.Size = new System.Drawing.Size(100, 32);
            this.btnYenile.Click += new EventHandler(this.btnYenile_Click);

            this.btnSonuc.Text = "Sonuç";
            this.btnSonuc.Location = new System.Drawing.Point(556, 92);
            this.btnSonuc.Size = new System.Drawing.Size(100, 32);
            this.btnSonuc.Click += new EventHandler(this.btnSonuc_Click);

            this.dgvUrunler.Location = new System.Drawing.Point(16, 138);
            this.dgvUrunler.Size = new System.Drawing.Size(824, 330);
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrunler.CellClick += new DataGridViewCellEventHandler(this.dgvUrunler_CellClick);

            this.ClientSize = new System.Drawing.Size(856, 484);
            this.Text = "KarZarar - Stok Yönetimi";
            this.Controls.AddRange(new Control[]
            {
                lblAd, this.txtAd, lblTarih, this.dtpTarih,
                lblStok, this.numStok, lblAlis, this.numAlis, lblSatis, this.numSatis,
                this.btnEkle, this.btnGuncelle, this.btnSil, this.btnAzal, this.btnYenile, this.btnSonuc,
                this.dgvUrunler
            });
            this.Load += new EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.numStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAlis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSatis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}