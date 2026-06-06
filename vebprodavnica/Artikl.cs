using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace vebprodavnica
{
    public class Artikl
    {

        private string p1;
        private string p2;
        private string p3;
        private string p4;
        private string p5;
        private string p6;
        private string p7;
        private string p8;
        private string p9;
        public Artikl(string p1, string p2, string p3, string p4, string p5, string p6,
       string p7, string p8, string p9)
        {
            // TODO: Complete member initialization
            this.p1 = p1;
            this.p2 = p2;
            this.p3 = p3;
            this.p4 = p4;
            this.p5 = p5;
            this.p6 = p6;
            this.p7 = p7;
            this.p8 = p8;
            this.p9 = p9;
        }
        public string Sifra { get { return p1; } }
        public string Naziv { get { return p2; } }
        public string Proizvodjac { get { return p3; } }
        public string Ram { get { return p4; } }
        public string Procesor { get { return p5; } }
        public string Kamera { get { return p6; } }
        public string Ekran { get { return p7; } }
        public string Slika { get { return p8; } }
        public string Cena
        {
            get
            {
                return p9;
            }
        }
    }
}