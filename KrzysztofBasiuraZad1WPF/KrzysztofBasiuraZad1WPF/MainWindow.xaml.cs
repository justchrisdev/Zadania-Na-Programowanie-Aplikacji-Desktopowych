using KrzysztofBasiuraZad1WPF.Models;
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

namespace KrzysztofBasiuraZad1WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Seans _aktualnySeans = new Seans("Gladiator 2", "19:00", 1);
        private Button[] _przyciski = new Button[25];

        public MainWindow()
        {
            InitializeComponent();
            InicjalizujSale();
        }

        private void InicjalizujSale()
        {
            for (int i = 0; i < 25; i++)
            {
                Button btn = new Button { Content = (i + 1).ToString(), Margin = new Thickness(2), Background = Brushes.Green };
                int index = i;
                btn.Click += (s, e) => KlikniecieMiejsca(index);
                _przyciski[i] = btn;
                GridMiejsc.Children.Add(btn);
            }
        }

        private void KlikniecieMiejsca(int i)
        {
            
            if (_aktualnySeans.Miejsca[i] == StatusMiejsca.Zajete)
            {
                return;
            }

            if (_aktualnySeans.Miejsca[i] == StatusMiejsca.Wolne)
            {
                _aktualnySeans.Miejsca[i] = StatusMiejsca.Wybrane;
                _przyciski[i].Background = Brushes.Yellow;
            }
            else
            {
                _aktualnySeans.Miejsca[i] = StatusMiejsca.Wolne;
                _przyciski[i].Background = Brushes.Green;
            }
        }

        private void BtnRezerwuj_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(TxtKlient.Text))
            {
                MessageBox.Show("Błąd: Pole imienia i nazwiska nie może być puste!");
                return;
            }

            for (int i = 0; i < 25; i++)
            {
                
                if (_aktualnySeans.Miejsca[i] == StatusMiejsca.Wybrane)
                {
                    
                    _aktualnySeans.Miejsca[i] = StatusMiejsca.Zajete;

                    
                    _przyciski[i].Background = Brushes.Red;

                    
                    _przyciski[i].IsHitTestVisible = false;
                }
            }
        }
    }
}