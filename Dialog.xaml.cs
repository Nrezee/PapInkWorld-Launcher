using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Launcher
{
    /// <summary>
    /// Logique d'interaction pour Dialog.xaml
    /// </summary>
    public partial class Dialog : Window
    {
        public Dialog(string process, string? couleur, string message)
        {
            InitializeComponent();

            lblTypeMS.Content = process;
            lblMessMS.Content = message;

            if (couleur != null)
            {
                btnCancel.IsEnabled = false;
                AnimationCouleurBordure(couleur, MainBdr);
                AnimationCouleurLigne(couleur, lgnSeparerMS);
                AnimationCouleurLigne(couleur, lgnSeparerMStwo);
            }
        }

        private void AnimationCouleurBordure(string? couleur, Border bordure)
        {
            
                Color couleurFinale = (Color)System.Windows.Media.ColorConverter.ConvertFromString(couleur);
                var temp = bordure.GetValue(Border.BorderBrushProperty);

                ColorAnimation animation = new ColorAnimation();
                animation.Duration = new Duration(TimeSpan.FromSeconds(0.25));

                if (temp is SolidColorBrush brush)
                {
                    brush = brush.CloneCurrentValue();
                    bordure.BorderBrush = brush;
                    var couleurActuelle = brush.Color;

                    animation.From = couleurActuelle;
                    animation.To = couleurFinale;

                    brush.BeginAnimation(SolidColorBrush.ColorProperty, animation, HandoffBehavior.SnapshotAndReplace);
                }
            

        }
        private void AnimationCouleurLigne(string? couleur, Line ligne)
        {
            
                Color couleurFinale = (Color)System.Windows.Media.ColorConverter.ConvertFromString(couleur);
                var temp = ligne.GetValue(Line.StrokeProperty);

                ColorAnimation animation = new ColorAnimation();
                animation.Duration = new Duration(TimeSpan.FromSeconds(0.25));

                if (temp is SolidColorBrush brush)
                {
                    brush = brush.CloneCurrentValue();
                    ligne.Stroke = brush;
                    var couleurActuelle = brush.Color;

                    animation.From = couleurActuelle;
                    animation.To = couleurFinale;

                    brush.BeginAnimation(SolidColorBrush.ColorProperty, animation, HandoffBehavior.SnapshotAndReplace);
                }
            
        }

        private void AnimationOpaciteBouton(double opaciteFinale, Button bouton)
        {
            
            double opaciteActuelle = (double)(bouton.GetValue(Border.OpacityProperty));

            DoubleAnimation animation = new DoubleAnimation();
            animation.From = opaciteActuelle;
            animation.To = opaciteFinale;
            animation.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            bouton.BeginAnimation(Border.OpacityProperty, animation, HandoffBehavior.SnapshotAndReplace);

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
            AnimationOpaciteBouton(1.0, btnOK);
        }

        private void btnOK_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationOpaciteBouton(0.7, btnOK);
        }


        private void btnCancel_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationOpaciteBouton(1.0, btnCancel);
        }

        private void btnCancel_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationOpaciteBouton(0.7, btnCancel);
        }
    }

}
