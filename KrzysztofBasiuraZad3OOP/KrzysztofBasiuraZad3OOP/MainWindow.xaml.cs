using KrzysztofBasiuraZad3OOP.Models;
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

namespace KrzysztofBasiuraZad3OOP
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UruchomOperacjeBankowe();
        }

        private void UruchomOperacjeBankowe()
        {
            
            KontoBankowe mojeKonto = new KontoBankowe();

            string logiOperacji = "Historia operacji:\n";

            try
            {
                
                mojeKonto.Wplac(1000m);
                logiOperacji += $"Wpłacono 1000. Saldo: {mojeKonto.Saldo}\n";

                
                mojeKonto.Wyplac(300m);
                logiOperacji += $"Wypłacono 300. Saldo: {mojeKonto.Saldo}\n";

                
                logiOperacji += "Próba wypłaty 2000\n";
                mojeKonto.Wyplac(2000m);
            }
            catch (ArgumentException ex)
            {
                logiOperacji += $"BŁĄD ARGUMENTU: {ex.Message}\n";
            }
            catch (InvalidOperationException ex)
            {
                logiOperacji += $"BŁĄD OPERACJI: {ex.Message}\n";
            }
            catch (Exception ex)
            {
                logiOperacji += $"NIEOCZEKIWANY BŁĄD: {ex.Message}\n";
            }

            
            MessageBox.Show(logiOperacji, "System Bankowy - Obsługa Wyjątków");
        }
    }
}
