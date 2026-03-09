using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppAzilZaZivotinje
{
    public class Zivotinja
    {
        public string ID { get; set; }
        public string Ime { get; set; }
        public string Vrsta { get; set; }
        public string Pasmina { get; set; }
        public string Spol { get; set; }
        public int Dob { get; set; }
        public string Status { get; set; }
        public string PutanjaSlike { get; set; }
        public DateTime DatumDolaska { get; set; }
        public string DatumUdomljavanja { get; set; }
        public bool Cijepljen { get; set; }
        public bool Kastriran { get; set; }
        public string Napomena { get; set; }
        public string Udomitelj { get; set; }
        public string Kontakt { get; set; }

        public override string ToString()
        {
            return $"{ID}|{Ime}|{Vrsta}|{Pasmina}|{Spol}|{Dob}|{Status}|{PutanjaSlike}|{DatumDolaska:yyyy-MM-dd}|{DatumUdomljavanja}|{Cijepljen}|{Kastriran}|{Napomena}|{Udomitelj}|{Kontakt}";
        }

        public static Zivotinja OdStringa(string linija)
        {
            var p = linija.Split('|');
            return new Zivotinja
            {
                ID = p[0],
                Ime = p[1],
                Vrsta = p[2],
                Pasmina = p[3],
                Spol = p[4],
                Dob = int.Parse(p[5]),
                Status = p[6],
                PutanjaSlike = p[7],
                DatumDolaska = DateTime.Parse(p[8]),
                DatumUdomljavanja = p[9],
                Cijepljen = bool.Parse(p[10]),
                Kastriran = bool.Parse(p[11]),
                Napomena = p[12],
                Udomitelj = p[13],
                Kontakt = p[14]
            };
        }
    }
}
