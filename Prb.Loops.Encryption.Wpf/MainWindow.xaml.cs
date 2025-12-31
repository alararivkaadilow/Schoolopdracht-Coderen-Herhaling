using System;
using System.CodeDom;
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

namespace Prb.Loops.Encryption.Wpf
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


        string CodeerSimpel(string code)
        {
            string gecodeerdecode = string.Empty;


            for (int i = 0; i < code.Length; i++)
            {

               char codeletter = (char)code[i];
                byte codecijfer = (byte)codeletter;
                codecijfer += 128;
                codeletter = (char)codecijfer;
                gecodeerdecode += codeletter;

            }
            return gecodeerdecode;
        }

        private void BtnEncodeSimple_Click(object sender, RoutedEventArgs e)
        {
            string inputcode = txtUpper.Text;
            txtLower.Text = CodeerSimpel(inputcode);
        }

        private void BtnDecodeSimple_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnEncodeComplex_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnDecodeComplex_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
