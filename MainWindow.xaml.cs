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

namespace pesel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void test_Click(object sender, RoutedEventArgs e)
        {
            string text = tetx.Text;
            string rokstr = text.Substring(0, 2);
            string miesiac = text.Substring(2, 2);
            string dzienstr = text.Substring(4, 2);

            int.TryParse(miesiac, out int mies);
            if (mies>20)
            {
                rokstr ="20" + rokstr;
                mies -= 20;
            }
            else
            {
                rokstr ="19" + rokstr;
            }
            int.TryParse
        }
    }
}