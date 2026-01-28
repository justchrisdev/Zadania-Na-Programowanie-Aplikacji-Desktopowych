using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad1OOP
{
    public class Programista : Pracownik
    {
        public string Technologia;
        public int LiczbaJezykow;

        public override decimal ObliczWynagrodzenie()
        {
            decimal podstawa = 6000m;
            decimal premia = LiczbaJezykow * 500m;
            return podstawa + premia;
        }
    }
}
