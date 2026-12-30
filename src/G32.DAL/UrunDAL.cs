using System;
using System.Collections.Generic;
using G32.Entities;
using MySqlConnector;

namespace G32.DAL
{
    public class UrunDAL
    {
        public List<Urun> TumunuGetir()
        {
            var liste = new List<Urun>();

            using var conn = Baglanti.Olustur();
            conn.Open();

            string sql = @"
                SELECT Id, Tarih, Ad, Aciklama, StokAdedi, AlisFiyati, SatisFiyati, BirimKarZarar, StokDegeri
                FROM Urunler
                ORDER BY Id DESC;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                liste.Add(new Urun
                {
                    Id = reader.GetInt32("Id"),
                    Tarih = reader.GetDateTime("Tarih"),
                    Ad = reader.GetString("Ad"),
                    Aciklama = reader.IsDBNull(reader.GetOrdinal("Aciklama")) ? string.Empty : reader.GetString("Aciklama"),
                    StokAdedi = reader.GetInt32("StokAdedi"),
                    AlisFiyati = reader.GetDecimal("AlisFiyati"),
                    SatisFiyati = reader.GetDecimal("SatisFiyati"),
                    BirimKarZarar = reader.GetDecimal("BirimKarZarar"),
                    StokDegeri = reader.GetDecimal("StokDegeri")
                });
            }

            return liste;
        }

        public int Ekle(Urun urun)
        {
            using var conn = Baglanti.Olustur();
            conn.Open();

            string sql = @"
                INSERT INTO Urunler
                    (Tarih, Ad, Aciklama, StokAdedi, AlisFiyati, SatisFiyati, BirimKarZarar, StokDegeri)
                VALUES
                    (@Tarih, @Ad, @Aciklama, @StokAdedi, @AlisFiyati, @SatisFiyati, @BirimKarZarar, @StokDegeri);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Tarih", urun.Tarih);
            cmd.Parameters.AddWithValue("@Ad", urun.Ad);
            cmd.Parameters.AddWithValue("@Aciklama", urun.Aciklama);
            cmd.Parameters.AddWithValue("@StokAdedi", urun.StokAdedi);
            cmd.Parameters.AddWithValue("@AlisFiyati", urun.AlisFiyati);
            cmd.Parameters.AddWithValue("@SatisFiyati", urun.SatisFiyati);
            cmd.Parameters.AddWithValue("@BirimKarZarar", urun.BirimKarZarar);
            cmd.Parameters.AddWithValue("@StokDegeri", urun.StokDegeri);

            return cmd.ExecuteNonQuery();
        }

        public int Guncelle(Urun urun)
        {
            using var conn = Baglanti.Olustur();
            conn.Open();

            string sql = @"
                UPDATE Urunler
                SET Tarih = @Tarih,
                    Ad = @Ad,
                    Aciklama = @Aciklama,
                    StokAdedi = @StokAdedi,
                    AlisFiyati = @AlisFiyati,
                    SatisFiyati = @SatisFiyati,
                    BirimKarZarar = @BirimKarZarar,
                    StokDegeri = @StokDegeri
                WHERE Id = @Id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", urun.Id);
            cmd.Parameters.AddWithValue("@Tarih", urun.Tarih);
            cmd.Parameters.AddWithValue("@Ad", urun.Ad);
            cmd.Parameters.AddWithValue("@Aciklama", urun.Aciklama);
            cmd.Parameters.AddWithValue("@StokAdedi", urun.StokAdedi);
            cmd.Parameters.AddWithValue("@AlisFiyati", urun.AlisFiyati);
            cmd.Parameters.AddWithValue("@SatisFiyati", urun.SatisFiyati);
            cmd.Parameters.AddWithValue("@BirimKarZarar", urun.BirimKarZarar);
            cmd.Parameters.AddWithValue("@StokDegeri", urun.StokDegeri);

            return cmd.ExecuteNonQuery();
        }

        public int Sil(int id)
        {
            using var conn = Baglanti.Olustur();
            conn.Open();

            string sql = "DELETE FROM Urunler WHERE Id = @Id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            return cmd.ExecuteNonQuery();
        }
    }
}