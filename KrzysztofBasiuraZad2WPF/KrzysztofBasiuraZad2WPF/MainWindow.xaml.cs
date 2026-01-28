using KrzysztofBasiuraZad2WPF.Models;
using System.IO;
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

namespace KrzysztofBasiuraZad2WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Trening _trening = new Trening();

        public MainWindow() => InitializeComponent();

        private void BtnDodaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var c = new Cwiczenie(TxtNazwa.Text, int.Parse(TxtSerie.Text),
                                      int.Parse(TxtPowt.Text), double.Parse(TxtCiezar.Text));
                _trening.Dodaj(c);
                ListCwiczenia.Items.Add(c.ToString());
                LblSuma.Content = $"Suma objętości: {_trening.SumarycznaObjetosc()} kg";
            }
            catch { MessageBox.Show("Błędne dane!"); }
        }

        private void BtnZapisz_Click(object sender, RoutedEventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("trening.txt"))
            {
                sw.WriteLine($"Data treningu: {_trening.Data}");
                foreach (var c in _trening.ListaCwiczen) sw.WriteLine(c.ToString());
                sw.WriteLine($"Suma: {_trening.SumarycznaObjetosc()} kg");
            }
            MessageBox.Show("Zapisano do trening.txt");
        }
    }
}