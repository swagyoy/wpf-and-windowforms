using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace mamamama
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            dialk.Visibility = Visibility.Collapsed;
            dialm.Visibility = Visibility.Collapsed;
            dialsh.Visibility = Visibility.Collapsed;
        }

        private void ImageM(object sender, MouseEventArgs e)
        {

            if (dialk.Visibility == Visibility.Visible)
            {
                dialk.Visibility = Visibility.Collapsed;
            } 
            else
            {
                dialk.Visibility = Visibility.Visible;
            }
           
        }

        private void Imagemualan(object sender, MouseEventArgs e)
        {
            if (dialm.Visibility == Visibility.Visible)
            {
                dialm.Visibility = Visibility.Collapsed;
            }
            else
            {
                dialm.Visibility = Visibility.Visible;
            }

        }

        private void ImageSh(object sender, MouseEventArgs e)
        {
            
            if (dialsh.Visibility == Visibility.Visible)
            {
                dialsh.Visibility = Visibility.Collapsed;
            }
            else
            {
                dialsh.Visibility = Visibility.Visible;
            }
        }

        private void Tresh(object sender, MouseEventArgs e)
        {
            Window1 wind = new Window1();
            wind.Show();
            wind.Owner = this;
        }

        private void Trechure(object sender, MouseEventArgs e)
        {
            Window2 wind2 = new Window2();
            wind2.Show();
            wind2.Owner = this;
        }
    }
}
