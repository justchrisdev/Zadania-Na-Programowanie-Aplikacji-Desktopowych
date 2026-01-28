using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad1OOP
{
    public class Manager : Pracownik
    {
        public int LiczbaPodwladnych;

        public override decimal ObliczWynagrodzenie()
        {
            
            return 8000m + (LiczbaPodwladnych * 300m);
        }
    }
}
