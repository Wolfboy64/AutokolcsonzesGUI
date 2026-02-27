using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutokolcsonzesGUI
{
    public class Adatok
    {
        //"kolcsonzes_szama";"ugyfel";"rendszam";"automarka";"automodell";"napi_dij";"mettol";"meddig"
        public int KolcsonzesSzama { get; set; }
        public string Ugyfel { get; set; }
        public string Rendszam { get; set; }
        public string Automarka { get; set; }
        public string Automodell { get; set; }
        public int NapiDij { get; set; }
        public DateTime Mettol { get; set; }
        public DateTime Meddig { get; set; }
        public Adatok(int kolcsonzesSzama, string ugyfel, string rendszam, string automarka, string automodell, int napiDij, DateTime mettol, DateTime meddig)
        {
            KolcsonzesSzama = kolcsonzesSzama;
            Ugyfel = ugyfel;
            Rendszam = rendszam;
            Automarka = automarka;
            Automodell = automodell;
            NapiDij = napiDij;
            Mettol = mettol;
            Meddig = meddig;
        }
        public override string ToString()
        {
            return $"{KolcsonzesSzama} |{Ugyfel}|{Rendszam}|{Automarka}|{Automodell}|{NapiDij}|{Mettol:yyyy-MM-dd}|{Meddig:yyyy-MM-dd}" ;
        }

    }
}
