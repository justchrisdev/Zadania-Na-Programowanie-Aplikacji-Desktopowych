using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad1WPF.Models
{
    public enum StatusMiejsca { Wolne, Wybrane, Zajete }

    public class Seans
    {
        public string TytulFilmu { get; set; }
        public string Godzina { get; set; }
        public int NumerSali { get; set; }
        
        public StatusMiejsca[] Miejsca { get; set; }

        public Seans(string tytul, string godzina, int sala)
        {
            TytulFilmu = tytul;
            Godzina = godzina;
            NumerSali = sala;
            Miejsca = new StatusMiejsca[25];
        }
    }
}
