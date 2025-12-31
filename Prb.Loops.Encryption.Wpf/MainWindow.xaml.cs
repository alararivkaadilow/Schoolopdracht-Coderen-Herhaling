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


        Guid authenticationkey = Guid.NewGuid();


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

        string DeCodeerSimpel(string code)
        {
            string gedecodeerdecode = string.Empty;

            for (int i = 0; i < code.Length; i++)
            {

                char codeletter = (char)code[i];
                byte codecijfer = (byte)codeletter;
                codecijfer -= 128;
                codeletter = (char)codecijfer;
                gedecodeerdecode += codeletter;

            }
            return gedecodeerdecode;
        }

        string CodeerComlex(string code)
        {
            string gedecodeerdecodecomplex = string.Empty;

            for (int i = code.Length -1; i > -1; i--)
            {
                string keystringauthentication = authenticationkey.ToString();
                int authenticationcodeindex = 0;

                char codeletter = (char)code[i];
                byte codecijfer = (byte)codeletter;
                char authenticaletter = (char)keystringauthentication[authenticationcodeindex];
                byte authenticacijfer = (byte)authenticaletter;
                codecijfer += authenticacijfer;
                codeletter = (char)codecijfer;
                gedecodeerdecodecomplex += codeletter;
                authenticationcodeindex++;

            }
            return gedecodeerdecodecomplex;
        }


        string DeCodeerComlex(string code)
        {
            string gedecodeerdecodecomplex = string.Empty;

            for (int i = code.Length - 1; i > -1; i--)
            {
                string keystringauthentication = authenticationkey.ToString();
                int authenticationcodeindex = 0;

                char codeletter = (char)code[i];
                byte codecijfer = (byte)codeletter;
                char authenticaletter = (char)keystringauthentication[authenticationcodeindex];
                byte authenticacijfer = (byte)authenticaletter;
                codecijfer -= authenticacijfer;
                codeletter = (char)codecijfer;
                gedecodeerdecodecomplex += codeletter;
                authenticationcodeindex++;

            }
            return gedecodeerdecodecomplex;
        }


        private void BtnEncodeSimple_Click(object sender, RoutedEventArgs e)
        {
            string inputcode = txtUpper.Text;
            txtLower.Text = CodeerSimpel(inputcode);
            txtUpper.Text = string.Empty;
        }

        private void BtnDecodeSimple_Click(object sender, RoutedEventArgs e)
        {
            string inputcode = txtLower.Text;
            txtUpper.Text = DeCodeerSimpel(inputcode);
            txtLower.Text = string.Empty;
        }

        private void BtnEncodeComplex_Click(object sender, RoutedEventArgs e)
        {
            string inputcode = txtUpper.Text;
            txtLower.Text = CodeerComlex(inputcode);
            txtUpper.Text = string.Empty;
        }

        private void BtnDecodeComplex_Click(object sender, RoutedEventArgs e)
        {

            string inputcode = txtLower.Text.ToString();
            txtUpper.Text = DeCodeerComlex(inputcode);
            txtLower.Text = string.Empty;

        }
    }
}
