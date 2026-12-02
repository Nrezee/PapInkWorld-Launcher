using System;
using System.Collections.Generic;
using System.Reflection.Emit;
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
    /// Logique d'interaction pour BarsWindow.xaml
    /// </summary>
    public partial class BarsWindow : Window
    {

        int indice;
        public BarsWindow()
        {
            InitializeComponent();

            cbxLangue.SelectedIndex = 0;

            AnimationSection(btnInfoPrincipales);
            bdrInfosPrincipales.Visibility = Visibility.Visible;

            
        }

        private void AnimationFermerOn()
        {
            double opaciteFinale = 1.0;
            double opaciteActuelle = (double)(bdrBarreFermer.GetValue(Border.OpacityProperty));

            DoubleAnimation animation = new DoubleAnimation();
            animation.From = opaciteActuelle;
            animation.To = opaciteFinale;
            animation.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            bdrBarreFermer.BeginAnimation(Border.OpacityProperty, animation, HandoffBehavior.SnapshotAndReplace);

        }
        private void AnimationFermerOff()
        {
            double opaciteFinale = 0.0;
            double opaciteActuelle = (double)(bdrBarreFermer.GetValue(Border.OpacityProperty));

            DoubleAnimation animation = new DoubleAnimation();
            animation.From = opaciteActuelle;
            animation.To = opaciteFinale;
            animation.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            bdrBarreFermer.BeginAnimation(Border.OpacityProperty, animation, HandoffBehavior.SnapshotAndReplace);

        }

        private void AnimationSection(Button section)
        {
            Color couleurFinale = new Color();
            couleurFinale = Colors.White;

            var couleur = section.GetValue(Button.ForegroundProperty);

            ColorAnimation animation = new ColorAnimation();
            animation.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            if (couleur is SolidColorBrush brush)
            {
                brush = brush.CloneCurrentValue();
                section.Foreground = brush;
                Color couleurActuelle = brush.Color;
                animation.From = couleurActuelle;
                animation.To = couleurFinale;

                brush.BeginAnimation(SolidColorBrush.ColorProperty, animation, HandoffBehavior.SnapshotAndReplace);

                indice = 1;

                ShowSection();
            } 

        }

        private void ShowSection()
        {
            if (indice.Equals(1))
            {
                bdrInfosPrincipales.Visibility = Visibility.Visible;
            }
        }

        private void AnimationDesinstaller()
        {
            BitmapImage myBitMapImage = new BitmapImage();

            myBitMapImage.BeginInit();
            myBitMapImage.UriSource = new Uri("pack://application:,,,/Ressource/trash-can-solid_red.png");
            myBitMapImage.EndInit();

            imgDesinstaller.Source = myBitMapImage;

            Color couleurFinale = Color.FromRgb(236, 33, 33);
            var couleur = lblDesinstaller.GetValue(System.Windows.Controls.Label.ForegroundProperty);

            ColorAnimation animation = new ColorAnimation();
            animation.Duration = new Duration(TimeSpan.FromSeconds(0));

            if (couleur is SolidColorBrush brush)
            {
                brush = brush.CloneCurrentValue();
                lblDesinstaller.Foreground = brush;

                Color CouleurActuelle = brush.Color;

                animation.From = CouleurActuelle;
                animation.To = couleurFinale;

                brush.BeginAnimation(SolidColorBrush.ColorProperty, animation, HandoffBehavior.SnapshotAndReplace);
            }

        }





        private void btnFermer_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

       

        private void btnFermer_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationFermerOn();
        }

        private void btnFermer_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationFermerOff();
        }

        private void btnInfoPrincipales_Click(object sender, RoutedEventArgs e)
        {
            AnimationSection(btnInfoPrincipales);
        }

        private void lblDesinstaller_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationDesinstaller();
        }
    }
}
