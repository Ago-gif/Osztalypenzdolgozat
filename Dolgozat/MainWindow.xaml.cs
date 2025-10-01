using System.Diagnostics.Eventing.Reader;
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

namespace Dolgozat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
		private double osszesenkod = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

		private void Hozzaad_Click(object sender, RoutedEventArgs e)
		{
			var neves = nev.Text.ToString();
			var fizetettes = (double.TryParse(fizetett.Text, out double fizetdouble));
			if (fizetdouble >= 1)
			{
				Lista.Items.Add($"Név: {neves} Fizetett: {fizetdouble} Ft");

				osszesenkod += fizetdouble;
				Frissitesosszesent();

			}
			else
			{
				MessageBox.Show("Hiba");
				nev.Text = string.Empty;
				fizetett.Text = "0";
			}

		}

		private void CE_Click(object sender, RoutedEventArgs e)
		{
			nev.Text = string.Empty;
			fizetett.Text = "0";
		}

		private void C_Click(object sender, RoutedEventArgs e)
		{
			Lista.Items.Clear();
			osszesenkod = 0;
			nev.Text = string.Empty;
			fizetett.Text = "0";
			Frissitesosszesent();
		}

		private void Kijelolt_Click(object sender, RoutedEventArgs e)
		{
			if (Lista.SelectedItems.Count == 0)
			{
				MessageBox.Show("Hiba");
			}
			else
			{
				for (int i = Lista.SelectedItems.Count - 1; i >= 0; i--)
				{
					var sor = Lista.SelectedItems[i]?.ToString();
					if (sor != null)
					{
						var reszek = sor.Split(" ");
						if (double.TryParse(reszek[^2], out double fizetett))
						{
							osszesenkod -= fizetett;
							Frissitesosszesent();
						}
						Lista.Items.Remove(sor);
					}
				}
			}

			
		}

		private void Frissitesosszesent()
		{
			if (osszesenkod >= 0)
			{
				osszesen.Text = $"Összesen: {osszesenkod} Ft";
			}
		}
	}
}