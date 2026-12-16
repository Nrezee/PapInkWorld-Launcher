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
    /// Logique d'interaction pour ScrollViewerDialog.xaml
    /// </summary>
    public partial class ScrollViewerDialog : Window
    {
        public ScrollViewerDialog(string process, Color couleur, string? message, List<string>? liste, bool CancelisEnabled)
        {
            InitializeComponent();

            lblTypeMS.Content = process;

            if (message != null && liste == null)
            { 
                lblMessMS.Content = message;
            }   
            else if (message == null && liste != null)
            {
                lblMessMS.Content = "";
                for (int x = 0; x < liste.Count; x++)
                {
                    string log = liste[x];
                    lblMessMS.Content += $"{Environment.NewLine} > {log}";
                }
                
            }


            if (CancelisEnabled)
            {
                btnCancel.IsEnabled = true;

            }
            else
            {
                btnCancel.IsEnabled = false;
            }

            Modules.AnimationLgnStrokeProperty(lgnSeparerMS, couleur);
            Modules.AnimationLgnStrokeProperty(lgnSeparerMStwo, couleur);
            Modules.AnimationBdrBBrushProperty(MainBdr, couleur);

        }

        private void FermerFenetre()
        {
            this.Close();
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {

            if (btnCancel.IsEnabled)
            {
                DialogResult = true;
                FermerFenetre();
            }
            else
            {
                FermerFenetre();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            FermerFenetre();
        }

        private void btnOK_MouseEnter(object sender, MouseEventArgs e)
        {
            Modules.AnimationBtnOpacityProperty(1.0, btnOK);
        }

        private void btnOK_MouseLeave(object sender, MouseEventArgs e)
        {
            Modules.AnimationBtnOpacityProperty(0.7, btnOK);
        }


        private void btnCancel_MouseEnter(object sender, MouseEventArgs e)
        {
            Modules.AnimationBtnOpacityProperty(1.0, btnCancel);
        }

        private void btnCancel_MouseLeave(object sender, MouseEventArgs e)
        {
            Modules.AnimationBtnOpacityProperty(0.7, btnCancel);
        }


    }

}
