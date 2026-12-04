using System;using System.Collections.Generic;using System.Text;
namespace dolgozat
{
    internal class Jatek
    {
        string cim;
        string mufaj;
        DateTime kiadasDatum;
        int aktivJatekosok;
        double ertekeles;
        public string Cim { get => cim; set => cim = value; }
        public string Mufaj { get => mufaj; set => mufaj = value; }
        public DateTime KiadasDatum { get => kiadasDatum; set => kiadasDatum = value; }
        public int AktivJatekosok { get => aktivJatekosok; set => aktivJatekosok = value; }
        public double Ertekeles { get => ertekeles; set => ertekeles = value; }
        public Jatek(string sor)
        {
            var j = sor.Split(',');
            cim = j[0];
            mufaj = j[1];
            kiadasDatum = DateTime.Parse(j[2]);
            aktivJatekosok = int.Parse(j[3]);
            ertekeles = double.Parse(j[4].Replace('.', ','));
        }
    }
}