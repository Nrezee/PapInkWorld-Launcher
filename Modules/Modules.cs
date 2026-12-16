using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Launcher
{
    public class Modules
    {

        private static MediaPlayer audio = new MediaPlayer();
        //Bordure
        public static void AnimationBdrOpacity(Border bordure, double fin)
        {

            DoubleAnimation animationBodrureOn = new DoubleAnimation();

            double debut = (double)(bordure.GetValue(UIElement.OpacityProperty));
            animationBodrureOn.From = debut;
            animationBodrureOn.To = fin;
            animationBodrureOn.Duration = new Duration(TimeSpan.FromSeconds(0.25));
            animationBodrureOn.AutoReverse = false;

            bordure.BeginAnimation(Border.OpacityProperty, animationBodrureOn, HandoffBehavior.SnapshotAndReplace);
        }

        public static void AnimationBdrBGProperty(Border bordure, string couleur)
        {
            ColorAnimation animationBtnDemarrer = new ColorAnimation();
            object brush = bordure.GetValue(Border.BackgroundProperty);
            var couleurFinale = (Color)ColorConverter.ConvertFromString(couleur);

            if (brush is SolidColorBrush solidBrush)
            {
                solidBrush = solidBrush.CloneCurrentValue();
                bordure.Background = solidBrush;
                var couleurDepart = solidBrush.Color;

                animationBtnDemarrer.From = couleurDepart;
                animationBtnDemarrer.To = couleurFinale;
                animationBtnDemarrer.Duration = new Duration(TimeSpan.FromSeconds(0.25));

                solidBrush.BeginAnimation(SolidColorBrush.ColorProperty, animationBtnDemarrer, HandoffBehavior.SnapshotAndReplace);
            }
            

        }

        public static void AnimationBdrBBrushProperty(Border section, Color couleurFinale)
        {
            var temp = section.GetValue(Border.BorderBrushProperty);

            ColorAnimation animation = new ColorAnimation();
            animation.Duration = new Duration(TimeSpan.FromSeconds(0.25));

            if (temp is SolidColorBrush brush)
            {
                brush = brush.CloneCurrentValue();
                section.BorderBrush = brush;
                Color couleurActuelle = brush.Color;
                animation.From = couleurActuelle;
                animation.To = couleurFinale;

                brush.BeginAnimation(SolidColorBrush.ColorProperty, animation, HandoffBehavior.SnapshotAndReplace);

                SettingsandInfos.indice = 1;
            }
        }

        //Bouton

        public static void AnimationBtnFRGProperty(Button bouton, string couleur)
        {
            ColorAnimation animationBtnDemarrer = new ColorAnimation();
            object brush = bouton.GetValue(Button.ForegroundProperty);
            var couleurFinale = (Color)ColorConverter.ConvertFromString(couleur);

            

            if (brush is SolidColorBrush solidBrush)
            {
                solidBrush = solidBrush.CloneCurrentValue();
                bouton.Foreground = solidBrush;
                var couleurDepart = solidBrush.Color;

                animationBtnDemarrer.From = couleurDepart;
                animationBtnDemarrer.To = couleurFinale;
                animationBtnDemarrer.Duration = new Duration(TimeSpan.FromSeconds(0.25));

                solidBrush.BeginAnimation(SolidColorBrush.ColorProperty, animationBtnDemarrer, HandoffBehavior.SnapshotAndReplace);
            }
            

        }
        public static void AnimationBtnOpacityProperty(double opaciteFinale, Button bouton)
        {

            double opaciteActuelle = (double)(bouton.GetValue(Button.OpacityProperty));

            DoubleAnimation animation = new DoubleAnimation();
            animation.From = opaciteActuelle;
            animation.To = opaciteFinale;
            animation.Duration = new Duration(TimeSpan.FromSeconds(0.25));

            bouton.BeginAnimation(Button.OpacityProperty, animation, HandoffBehavior.SnapshotAndReplace);

        }


        //Label

        public static void AnimationLblFRGProperty(Label Actualites, Color couleur, bool duration0)
        {
            SolidColorBrush couleurFinale = new SolidColorBrush(couleur);
            object brush = Actualites.GetValue(Label.ForegroundProperty);

            ColorAnimation AnimationlblActu = new ColorAnimation();

            if (brush is SolidColorBrush couleurDepart)
            {
                couleurDepart = couleurDepart.CloneCurrentValue();
                Actualites.Foreground = couleurDepart;

                AnimationlblActu.From = couleurDepart.Color;
                AnimationlblActu.To = couleurFinale.Color;

                if(duration0)
                {
                    AnimationlblActu.Duration = new Duration(TimeSpan.FromSeconds(0));
                }
                else
                {
                    AnimationlblActu.Duration = new Duration(TimeSpan.FromSeconds(0.25));
                }

                couleurDepart.BeginAnimation(SolidColorBrush.ColorProperty, AnimationlblActu, HandoffBehavior.SnapshotAndReplace);

            }

        }

        //Ligne

        public static void AnimationLgnStrokeProperty(Line ligne, Color couleur)
        {
            SolidColorBrush couleurFinale = new SolidColorBrush(couleur);
            object brush = ligne.GetValue(Line.StrokeProperty);

            ColorAnimation AnimationlblActu = new ColorAnimation();

            if (brush is SolidColorBrush couleurDepart)
            {
                couleurDepart = couleurDepart.CloneCurrentValue();
                ligne.Stroke = couleurDepart;

                AnimationlblActu.From = couleurDepart.Color;
                AnimationlblActu.To = couleurFinale.Color;
                AnimationlblActu.Duration = new Duration(TimeSpan.FromSeconds(0.25));

                couleurDepart.BeginAnimation(SolidColorBrush.ColorProperty, AnimationlblActu, HandoffBehavior.SnapshotAndReplace);

            }

        }

        //Image

        public static void ChangementImageDesinstaller(string? lien, Color couleur)
        {
            BitmapImage myBitMapImage = new BitmapImage();

            myBitMapImage.BeginInit();
            myBitMapImage.UriSource = new Uri(lien, UriKind.RelativeOrAbsolute);
            myBitMapImage.EndInit();

            SettingsandInfos.Instance.imgDesinstaller.Source = myBitMapImage;

            AnimationLblFRGProperty(SettingsandInfos.Instance.lblDesinstaller, couleur, true);

        }

        public static void ChangementImageDossier(string? lien, Color couleur)
        {
            BitmapImage myBitMapImage = new BitmapImage();

            myBitMapImage.BeginInit();
            myBitMapImage.UriSource = new Uri(lien, UriKind.RelativeOrAbsolute);
            myBitMapImage.EndInit();

            SettingsandInfos.Instance.imgDossier.Source = myBitMapImage;

            AnimationLblFRGProperty(SettingsandInfos.Instance.lblOuvrirDossier, couleur, true);

        }

        //Audio

            
        public static void JouerAudio(string chemin)
        {
            Uri uri = new Uri(chemin, UriKind.RelativeOrAbsolute);
            audio.MediaOpened += (sender, e) =>
            {

                audio.Volume = 1;
                audio.Play();
            };
            audio.Open(uri);

            
        }
    }
}
