using KrzysztofBasiuraZad2OOP.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad2OOP.Models
{
    internal class Prostokat : IFigura
    {
        public double BokA { get; set; }
        public double BokB { get; set; }

        public double ObliczPole() => BokA * BokB; 
        public double ObliczObwod() => 2 * (BokA + BokB); 
    }
}
