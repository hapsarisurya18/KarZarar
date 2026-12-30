using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;

namespace G32.DAL
{
    public static class Baglanti
    {
        private static string _connectionString =
            "Server=localhost;Port=3306;Database=g32_karzarar;Uid=root;Pwd=;";

        public static void Ayarla(string connectionString)
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
                _connectionString = connectionString;
        }

        public static MySqlConnection Olustur()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}