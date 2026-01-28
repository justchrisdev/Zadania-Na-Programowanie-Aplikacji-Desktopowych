using KrzysztofBasiuraZad4OOP.Models;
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

namespace KrzysztofBasiuraZad4OOP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ZarzadzajBiblioteka();
        }

        private void ZarzadzajBiblioteka()
        {
            
            List<Ksiazka> biblioteka = new List<Ksiazka>
            {
                new Ksiazka { Tytul = "Pan Tadeusz", Autor = "Adam Mickiewicz", RokWydania = 1834, Gatunek = "Poemat" },
                new Ksiazka { Tytul = "Wiedźmin", Autor = "Andrzej Sapkowski", RokWydania = 1993, Gatunek = "Fantasy" },
                new Ksiazka { Tytul = "Lalka", Autor = "Bolesław Prus", RokWydania = 1890, Gatunek = "Powieść" },
                new Ksiazka { Tytul = "Problem trzech ciał", Autor = "Cixin Liu", RokWydania = 2008, Gatunek = "Sci-Fi" },
                new Ksiazka { Tytul = "Czysty Kod", Autor = "Robert C. Martin", RokWydania = 2008, Gatunek = "Edukacja" }
            };

            string raport = "--- WYNIKI LINQ ---\n\n";

            
            string wybranyAutor = "Andrzej Sapkowski";
            List<Ksiazka> ksiazkiAutora = biblioteka.Where(k => k.Autor == wybranyAutor).ToList();

            raport += $"Książki autora {wybranyAutor}:\n";
            ksiazkiAutora.ForEach(k => raport += $"{k}\n");

            List<Ksiazka> po2000 = biblioteka.Where(k => k.RokWydania > 2000).ToList();

            raport += "\nKsiążki wydane po roku 2000:\n";
            po2000.ForEach(k => raport += $"{k}\n");


            List<Ksiazka> posortowane = biblioteka.OrderBy(k => k.Tytul).ToList();

            raport += "\nKsiążki posortowane alfabetycznie:\n";
            posortowane.ForEach(k => raport += $"{k}\n");

            
            MessageBox.Show(raport, "Zadanie 4 - Zarządzanie Biblioteką (LINQ)");
        }
    }
}