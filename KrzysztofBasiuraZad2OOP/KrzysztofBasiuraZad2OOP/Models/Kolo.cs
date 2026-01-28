using KrzysztofBasiuraZad2OOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad2OOP.Models
{
    public class Kolo : IFigura
    {
        
        public double Promien { get; set; }

        public double ObliczPole() => Math.PI * Math.Pow(Promien, 2); //
        public double ObliczObwod() => 2 * Math.PI * Promien; //
    }
}
