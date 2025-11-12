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
using System.IO;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
		string fajlNev = "gyumolcs.txt";
		bool vanUjAdat = false;
		public MainWindow()
        {
            InitializeComponent();
        }
		private void MenuItem_Open_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (File.Exists(fajlNev))
				{
					string[] sorok = File.ReadAllLines(fajlNev);
					listboxAdatok.Items.Clear();
					foreach (var sor in sorok)
					{
						listboxAdatok.Items.Add(sor);
					}
				}
				else
				{
					MessageBox.Show("A fájl nem található!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			} 
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt a megnyitás során.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error); 
			}
		}
		private void MenuItem_Save_Click(object sender, RoutedEventArgs e)
		{
			MessageBoxResult result = MessageBox.Show("Biztosan el akarja menteni az adatokat a fájlba?", "Mentés", MessageBoxButton.YesNo, MessageBoxImage.Question);
			if (result != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				string[] adatok = new string[listboxAdatok.Items.Count];
				for (int i = 0; i < listboxAdatok.Items.Count; i++)
				{
					adatok[i] = listboxAdatok.Items[i].ToString();
				}
				File.WriteAllLines(fajlNev, adatok);
				vanUjAdat = false;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt a mentés során.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
		{
			if (vanUjAdat)
			{
				MessageBoxResult result = MessageBox.Show("Vannak el nem mentett adatok. Biztosan kilép mentés nélkül?", "Figyelmeztetés", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				{
					if (result != MessageBoxResult.Yes)
					{
						return;
					}
				}
			}
			Application.Current.Shutdown();
		}
		private void MenuItem_About_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("Gyümölcsök\n@ 2025 Phan Thi Linh Tra 12.E", "Névjegy", MessageBoxButton.OK, MessageBoxImage.Information);
		}
		private void buttonHozzaad_Click(object sender, RoutedEventArgs e)
		{
			string ujAdat = textBoxUjAdat.Text.Trim();
			if (string.IsNullOrWhiteSpace(ujAdat))
			{
				MessageBox.Show("Kérlek írj be egy adatot!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			listboxAdatok.Items.Add(ujAdat);
			textBoxUjAdat.Clear();
		}
	}
}