using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;
using System.Net.Http;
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

        string? nom;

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

        private void AnimationDesinstallerOn()
        {
            BitmapImage myBitMapImage = new BitmapImage();

            myBitMapImage.BeginInit();
            myBitMapImage.UriSource = new Uri("pack://application:,,,/Ressource/trash-can-solid_red.png", UriKind.RelativeOrAbsolute);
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

        private void AnimationDesinstallerOff()
        {
            BitmapImage myBitMapImage = new BitmapImage();

            myBitMapImage.BeginInit();
            myBitMapImage.UriSource = new Uri("pack://application:,,,/Ressource/trash-can-solid_white.png", UriKind.RelativeOrAbsolute);
            myBitMapImage.EndInit();

            imgDesinstaller.Source = myBitMapImage;

            Color couleurFinale = Color.FromRgb(255, 255, 255);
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

        private void AnimationDossierOn()
        {
            BitmapImage myBitMapImage = new BitmapImage();

            myBitMapImage.BeginInit();
            myBitMapImage.UriSource = new Uri("pack://application:,,,/Ressource/folder-open-solid_yellow.png", UriKind.RelativeOrAbsolute);
            myBitMapImage.EndInit();

            imgDossier.Source = myBitMapImage;

            Color couleurFinale = Color.FromRgb(255, 212, 59);
            var couleur = lblOuvrirDossier.GetValue(System.Windows.Controls.Label.ForegroundProperty);

            ColorAnimation animation = new ColorAnimation();
            animation.Duration = new Duration(TimeSpan.FromSeconds(0));

            if (couleur is SolidColorBrush brush)
            {
                brush = brush.CloneCurrentValue();
                lblOuvrirDossier.Foreground = brush;

                Color CouleurActuelle = brush.Color;

                animation.From = CouleurActuelle;
                animation.To = couleurFinale;

                brush.BeginAnimation(SolidColorBrush.ColorProperty, animation, HandoffBehavior.SnapshotAndReplace);
            }

        }

        private void AnimationDossierOff()
        {
            BitmapImage myBitMapImage = new BitmapImage();

            myBitMapImage.BeginInit();
            myBitMapImage.UriSource = new Uri("pack://application:,,,/Ressource/folder-open-solid_white.png", UriKind.RelativeOrAbsolute);
            myBitMapImage.EndInit();

            imgDossier.Source = myBitMapImage;

            Color couleurFinale = Color.FromRgb(255, 255, 255);
            var couleur = lblOuvrirDossier.GetValue(System.Windows.Controls.Label.ForegroundProperty);

            ColorAnimation animation = new ColorAnimation();
            animation.Duration = new Duration(TimeSpan.FromSeconds(0));

            if (couleur is SolidColorBrush brush)
            {
                brush = brush.CloneCurrentValue();
                lblOuvrirDossier.Foreground = brush;

                Color CouleurActuelle = brush.Color;

                animation.From = CouleurActuelle;
                animation.To = couleurFinale;

                brush.BeginAnimation(SolidColorBrush.ColorProperty, animation, HandoffBehavior.SnapshotAndReplace);
            }

        }

        private async void TestRequeteAPI()
        {
            HttpClient client = new HttpClient();

            string url = "https://nurezee.github.io/PapInkWorld/json/main_infos.json";

            string reponse = await client.GetStringAsync(url);

            JsonDocument document = JsonDocument.Parse(reponse);
            JsonElement racine = document.RootElement;

            double? version = racine.GetProperty("version").GetDouble();

            if (version != null)
            {
                lblVersionDuJeu.Content += "  " + version;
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
            AnimationDesinstallerOn();
        }

        private void lblDesinstaller_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationDesinstallerOff();
        }

        private void lblOuvrirDossier_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationDossierOn();
        }

        private void lblOuvrirDossier_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationDossierOff();
        }

        private void lblVersionDuJeu_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            TestRequeteAPI();
        }
    }
}
