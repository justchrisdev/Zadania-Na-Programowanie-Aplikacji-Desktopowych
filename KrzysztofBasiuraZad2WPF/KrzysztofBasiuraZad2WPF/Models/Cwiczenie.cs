using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad2WPF.Models
{
    public class Cwiczenie
    {
        public string Nazwa { get; set; }
        public int LiczbaSerii { get; set; }
        public int LiczbaPowtorzen { get; set; }
        public double Ciezar { get; set; }

        public Cwiczenie(string nazwa, int serie, int powt, double ciezar)
        {
            Nazwa = nazwa; LiczbaSerii = serie; LiczbaPowtorzen = powt; Ciezar = ciezar;
        }

        public double Objetosc() => LiczbaSerii * LiczbaPowtorzen * Ciezar;

        public override string ToString() => $"{Nazwa}: {LiczbaSerii}s x {LiczbaPowtorzen}p ({Ciezar}kg)";
    }
}
