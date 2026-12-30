using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;

namespace G32.Entities
{
    public class SonucRaporu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; } = string.Empty;
        public int EtkilenenSatir { get; set; }
        public decimal ToplamStokDegeri { get; set; }
        public decimal ToplamKarZarar { get; set; }
        public List<Urun> Urunler { get; set; } = new List<Urun>();
    }
}