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

namespace KrzysztofBasiuraZad1OOP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UruchomLogikePracownikow();
        }

        private void UruchomLogikePracownikow()
        { 
            List<Pracownik> pracownicy = new List<Pracownik>
            {
                new Programista
                {
                    Imie = "Jan",
                    Nazwisko = "Kowalski",
                    Pesel = "92010112345",
                    Technologia = "C#",
                    LiczbaJezykow = 4
                },
                new Manager
                {
                    Imie = "Anna",
                    Nazwisko = "Nowak",
                    Pesel = "85050554321",
                    LiczbaPodwladnych = 10
                }
            };

           
            string raport = "Lista Pracowników:\n\n";
            foreach (Pracownik p in pracownicy)
            {
                raport += $"{p.Imie} {p.Nazwisko} - Wynagrodzenie: {p.ObliczWynagrodzenie()} zł\n";
            }

            MessageBox.Show(raport, "Wyniki Zadania 1");
        }
    }
}