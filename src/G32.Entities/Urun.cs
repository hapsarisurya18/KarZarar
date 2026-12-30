using System;
using System.Collections.Generic;
using System.Text;


namespace G32.Entities
{
    public class Urun
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty; // "ekleme", "azalma", "satis disi"
        public int StokAdedi { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal SatisFiyati { get; set; }
        public decimal BirimKarZarar { get; set; }
        public decimal StokDegeri { get; set; }
    }
}