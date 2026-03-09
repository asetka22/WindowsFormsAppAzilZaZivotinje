using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppAzilZaZivotinje
{
    public static class Podaci
    {
        private static string putanja = "zivotinje.txt";
        public static List<Zivotinja> UcitajZivotinje()
        {
            if (!File.Exists(putanja)) return new List<Zivotinja>();
            return File.ReadAllLines(putanja).Select(Zivotinja.OdStringa).ToList();
        }
         public static void SpremiZivotinje(List<Zivotinja> zivotinje)
        {
            File.WriteAllLines(putanja, zivotinje.Select(z => z.ToString()));
        }
        
    }
}
