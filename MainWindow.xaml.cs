using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DiakokJSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class Diak
        {
            public Nev név { get; set; }
            public String telefonszám { get; set; }
            public String emailcím { get; set; }
            public int zsebpénz { get; set; }
            public String telefontípus { get; set; }

            public Diak(Nev név, string telefonszám, int zsebpénz, string telefontípus)
            {
                this.név = név;
                this.telefonszám = telefonszám;
                this.zsebpénz = zsebpénz;
                this.telefontípus = telefontípus;
            }
        }

        public class Nev 
        {
            public string keresztnév { get; set; }
            public string vezetéknév { get; set; }
            public Nev(string keresztnév, string vezetéknév)
            {
                this.keresztnév = keresztnév;
                this.vezetéknév = vezetéknév;
            }

            public override string? ToString()
            {
                return vezetéknév + " " + keresztnév;
            }
        }



        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            //MessageBox.Show(jsonfile);
            List<Diak> diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
            dataGrid.ItemsSource = diakok;
        }
    }
}