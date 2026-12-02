using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Launcher
{
    /// <summary>
    /// Logique d'interaction pour BarsWindow.xaml
    /// </summary>
    public partial class BarsWindow : Window
    {
        public BarsWindow()
        {
            InitializeComponent();

            cbxLangue.SelectedIndex = 0;

            
        }

        

        private void btnFermer_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }
    }
}
