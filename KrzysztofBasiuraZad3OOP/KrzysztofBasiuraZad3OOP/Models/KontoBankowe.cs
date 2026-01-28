using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrzysztofBasiuraZad3OOP.Models
{
    public class KontoBankowe
    {

        private decimal _saldo;


        public decimal Saldo
        {
            get { return _saldo; }
        }


        public void Wplac(decimal kwota)
        {
            if (kwota <= 0)
                throw new ArgumentException("Kwota wpłaty musi być większa od 0.");

            _saldo += kwota;
        }


        public void Wyplac(decimal kwota)
        {
            if (kwota > _saldo)
                throw new InvalidOperationException("Brak wystarczających środków na koncie.");

            _saldo -= kwota;
        }
    }
}
