using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad4OOP.Models
{
    public class Ksiazka
    {
        public string Tytul { get; set; }
        public string Autor { get; set; }
        public int RokWydania { get; set; }
        public string Gatunek { get; set; }

        // Nadpisujemy ToString, aby łatwiej wyświetlić dane w raporcie
        public override string ToString()
        {
            return $"[{RokWydania}] \"{Tytul}\" - {Autor} ({Gatunek})";
        }
    }
}
