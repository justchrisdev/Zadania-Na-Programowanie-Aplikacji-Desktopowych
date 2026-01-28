using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad1OOP
{
    public abstract class Pracownik
    {
        public string Imie;
        public string Nazwisko;
        public string Pesel;
        public abstract decimal ObliczWynagrodzenie();
    }
}
