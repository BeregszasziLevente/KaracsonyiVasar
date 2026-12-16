using System;
using System.Collections.Generic;
using System.Text;

namespace KaracsonyiVasar
{
    public class Arus
    {
        public string StandNev { get; set; }
        public string Kategoria { get; set; }
        public int BereltNapok {  get; set; }
        public int MeretNm { get; set; }
        public bool Diszkiviligitas { get; set; }
        
        public Arus(string sor)
        {
            string[] darabolt = sor.Split(";");
            StandNev = darabolt[0];
            Kategoria = darabolt[1];
            BereltNapok = int.Parse(darabolt[2]);
            MeretNm = int.Parse(darabolt[3]);
            Diszkiviligitas = bool.Parse(darabolt[4]);
        }

        public int FizetendoOsszeg()
        {
            int dij = 2500 * MeretNm * BereltNapok;
            if (Kategoria == "KEZMUYES" || Kategoria == "AJANDEK") dij = 1800 * MeretNm * BereltNapok;
            if (Diszkiviligitas) dij += 3000 * BereltNapok;
            if (BereltNapok >= 20) dij = Convert.ToInt32(Math.Round(dij*0.9, 0));
            return dij;
        }

        public override string ToString()
        {
            string kivilagitas = "Kivilágítás nélkül";
            if (Diszkiviligitas) kivilagitas = "Díszkivilágítással";

            return $"{StandNev} ({Kategoria}): {BereltNapok} nap, {MeretNm} nm [{kivilagitas}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
