using KrzysztofBasiuraZad2OOP.Interfaces;
using KrzysztofBasiuraZad2OOP.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KrzysztofBasiuraZad2OOP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            TestujFigury();
        }

        private void TestujFigury()
        {
            
            IFigura[] figury = new IFigura[]
            {
                new Kolo { Promien = 5.5 },
                new Prostokat { BokA = 10, BokB = 4.5 },
                new Kolo { Promien = 3 },
                new Prostokat { BokA = 2, BokB = 2 }
            };

            string wyniki = "Wyniki obliczeń dla figur:\n\n";

            
            foreach (var figura in figury)
            {
                wyniki += $"Typ: {figura.GetType().Name}\n";
                wyniki += $"Pole: {figura.ObliczPole():F2}\n";
                wyniki += $"Obwód: {figura.ObliczObwod():F2}\n";
                wyniki += "--------------------\n";
            }

            
            MessageBox.Show(wyniki, "Zadanie 2 - Interfejsy");
        }
    }
}
