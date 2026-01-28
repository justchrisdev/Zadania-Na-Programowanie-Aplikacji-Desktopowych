using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad2WPF.Models
{
    public class Trening
    {
        public DateTime Data { get; private set; } = DateTime.Now;
        public List<Cwiczenie> ListaCwiczen { get; private set; } = new List<Cwiczenie>();

        public void Dodaj(Cwiczenie c) => ListaCwiczen.Add(c);
        public double SumarycznaObjetosc() => ListaCwiczen.Sum(c => c.Objetosc());
    }
}
