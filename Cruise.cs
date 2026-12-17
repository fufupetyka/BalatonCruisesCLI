using System;
using System.Collections.Generic;
using System.Text;

namespace BalatonCruisesCLI
{
    internal class Cruise
    {
        public DateTime Datum { get; set; }
        public string Jarat { get; set; }
        public string Kikoto { get; set; }
        public double Tav_km { get; set; }
        public int Ido_perc { get; set; }
        public int Utasok { get; set; }
        public string Kapitany { get; set; }

        public override string ToString() =>
            $"\tDátum: {Datum}\n" +
            $"\tJárat: {Jarat}\n" +
            $"\tKikötő: {Kikoto}\n" +
            $"\tTávolság (km): {Tav_km}\n" +
            $"\tIdő (perc): {Ido_perc}\n" +
            $"\tUtasok: {Utasok}\n" +
            $"\tKapitány: {Kapitany}";
    }
}
