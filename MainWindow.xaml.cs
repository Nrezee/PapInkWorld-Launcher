using System.Drawing;
using System.Drawing.Printing;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Effects;
using System.Diagnostics;

namespace Launcher
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private Border BordureGrdFermer = new Border();
        private Border BordureGrdLiens = new Border();

        private Border BordureBtnAfficherPlus = new Border();

        string? info1Actualites;
        string? info2Actualites;

        string? info1Annonces;
        string? info2Annonces;

        bool continuer;

        public MainWindow()
        {
            InitializeComponent();
      
            Uri iconUri = new Uri("pack://application:,,,/Ressource/launcher_icon.ico", UriKind.RelativeOrAbsolute);
            this.Icon = BitmapFrame.Create(iconUri);

            fondVideo.Play();

            RecupActualites();
            RecupAnnonces();

            lblAnnonces_MouseDoubleClick(null, null);


            BeforeSlideImage();

            continuer = true;
            SlideAuto();
        }

        private void AnimationBordureOn(Border bordure)
        {
            
            DoubleAnimation animationBodrureOn = new DoubleAnimation();

            double debut = (double)(bordure.GetValue(UIElement.OpacityProperty));
            animationBodrureOn.From = debut;
            animationBodrureOn.To = 1.0;
            animationBodrureOn.Duration = new Duration(TimeSpan.FromSeconds(0.5));
            animationBodrureOn.AutoReverse = false;

            Storyboard laStoryBoardOn = new Storyboard();

            laStoryBoardOn.Children.Add(animationBodrureOn);

            Storyboard.SetTarget(animationBodrureOn, bordure);
            Storyboard.SetTargetProperty(animationBodrureOn, new PropertyPath("Opacity"));

            laStoryBoardOn.Begin(this);
        }

        private void AnimationBordureOff(Border bordure)
        {
            DoubleAnimation animationBordureOff = new DoubleAnimation();

            double debut = (double)(bordure.GetValue(UIElement.OpacityProperty));
            animationBordureOff.From = debut;
            animationBordureOff.To = 0;
            animationBordureOff.Duration = new Duration(TimeSpan.FromSeconds(0.5));
            animationBordureOff.AutoReverse = false;

            Storyboard laStoryBoardOff = new Storyboard();

            laStoryBoardOff.Children.Add(animationBordureOff);

            Storyboard.SetTarget(animationBordureOff, bordure);
            Storyboard.SetTargetProperty(animationBordureOff, new PropertyPath("Opacity"));

            laStoryBoardOff.Begin(this);

        }

        private void AnimationOnBdrDemarrer(Border bordure, string couleur)
        {
            ColorAnimation animationBtnDemarrer = new ColorAnimation();
            object brush = bordure.GetValue(Border.BackgroundProperty);
            var couleurFinale = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(couleur);

            try
            {

                if (brush is SolidColorBrush solidBrush)
                {
                    solidBrush = solidBrush.CloneCurrentValue();
                    bordure.Background = solidBrush;
                    var couleurDepart = solidBrush.Color;
                    
                    animationBtnDemarrer.From = couleurDepart;
                    animationBtnDemarrer.To = couleurFinale;
                    animationBtnDemarrer.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                    solidBrush.BeginAnimation(SolidColorBrush.ColorProperty, animationBtnDemarrer, HandoffBehavior.SnapshotAndReplace);
                }
            }
            catch { };

        }

        private void AnimationOutBdrDemarrer(Border bordure, string couleur)
        {
            ColorAnimation animationBtnDemarrer = new ColorAnimation();
            object brush = bordure.GetValue(Border.BackgroundProperty);
            var couleurFinale = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(couleur);

            try
            {

                if (brush is SolidColorBrush solidBrush)
                {
                    solidBrush = solidBrush.CloneCurrentValue();
                    bordure.Background = solidBrush;
                    var couleurDepart = solidBrush.Color;

                    animationBtnDemarrer.From = couleurDepart;
                    animationBtnDemarrer.To = couleurFinale;
                    animationBtnDemarrer.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                    solidBrush.BeginAnimation(SolidColorBrush.ColorProperty, animationBtnDemarrer, HandoffBehavior.SnapshotAndReplace);
                }
            }
            catch { }
            ;

        }

        private void AnimationOnBtnDemarrer(Button bouton, string couleur)
        {
            ColorAnimation animationBtnDemarrer = new ColorAnimation();
            object brush = bouton.GetValue(Button.ForegroundProperty);
            var couleurFinale = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(couleur);

            try
            {

                if (brush is SolidColorBrush solidBrush)
                {
                    solidBrush = solidBrush.CloneCurrentValue();
                    bouton.Foreground = solidBrush;
                    var couleurDepart = solidBrush.Color;

                    animationBtnDemarrer.From = couleurDepart;
                    animationBtnDemarrer.To = couleurFinale;
                    animationBtnDemarrer.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                    solidBrush.BeginAnimation(SolidColorBrush.ColorProperty, animationBtnDemarrer, HandoffBehavior.SnapshotAndReplace);
                }
            }
            catch { }
            ;

        }

        private void AnimationOutBtnDemarrer(Button bouton, string couleur)
        {
            ColorAnimation animationBtnDemarrer = new ColorAnimation();
            object brush = bouton.GetValue(Button.ForegroundProperty);
            var couleurFinale = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(couleur);

            try
            {

                if (brush is SolidColorBrush solidBrush)
                {
                    solidBrush = solidBrush.CloneCurrentValue();
                    bouton.Foreground = solidBrush;
                    var couleurDepart = solidBrush.Color;

                    animationBtnDemarrer.From = couleurDepart;
                    animationBtnDemarrer.To = couleurFinale;
                    animationBtnDemarrer.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                    solidBrush.BeginAnimation(SolidColorBrush.ColorProperty, animationBtnDemarrer, HandoffBehavior.SnapshotAndReplace);
                }
            }
            catch { }
            ;

        }


        private void EffetBordureFermer(bool correct, int width, int height, System.Windows.Media.Color couleur,  Grid laGrid, int? colonne, int? ligne)
        {

            BordureGrdFermer.Width = width;
            BordureGrdFermer.Height = height;
            BordureGrdFermer.BorderThickness = new Thickness(1);
            BordureGrdFermer.CornerRadius = new CornerRadius(5);
            BordureGrdFermer.BorderBrush = new SolidColorBrush(couleur);
            BordureGrdFermer.Opacity = 0;
            Panel.SetZIndex(BordureGrdFermer, -1);

            

            try
            {
                if (laGrid != null && colonne != null && colonne >= 0 && ligne != null && ligne >= 0)
                {
                    if (!laGrid.Children.Contains(BordureGrdFermer))
                    {
                        laGrid.Children.Add(BordureGrdFermer);
                    }
                        
                    int column = colonne ?? 0;
                    int row = ligne ?? 0;

                    Grid.SetColumn(BordureGrdFermer, column);
                    Grid.SetRow(BordureGrdFermer, row);


                    this.RegisterName(BordureGrdFermer.Name, BordureGrdFermer);

                }
            }
            catch { }

            if(correct)
            {
                AnimationBordureOn(BordureGrdFermer);
            }
            else
            {
                AnimationBordureOff(BordureGrdFermer);
            }
        }

        private void EffetBordureLiens(bool correct, int width, int height, System.Windows.Media.Color couleur, Grid laGrid, int? colonne, int? ligne)
        {

            BordureGrdLiens.Width = width;
            BordureGrdLiens.Height = height;
            BordureGrdLiens.BorderThickness = new Thickness(1);
            BordureGrdLiens.CornerRadius = new CornerRadius(5);
            BordureGrdLiens.BorderBrush = new SolidColorBrush(couleur);
            BordureGrdLiens.Opacity = 0;
            Panel.SetZIndex(BordureGrdLiens, -1);



            try
            {
                if (laGrid != null && colonne != null && colonne >= 0 && ligne != null && ligne >= 0)
                {
                    if (!laGrid.Children.Contains(BordureGrdLiens))
                    {
                        laGrid.Children.Add(BordureGrdLiens);
                    }

                    int column = colonne ?? 0;
                    int row = ligne ?? 0;

                    Grid.SetColumn(BordureGrdLiens, column);
                    Grid.SetRow(BordureGrdLiens, row);


                    this.RegisterName(BordureGrdLiens.Name, BordureGrdLiens);


                }
            }
            catch { }

            if (correct)
            {
                AnimationBordureOn(BordureGrdLiens);
            }
            else
            {
                AnimationBordureOff(BordureGrdLiens);
            }
        }

        private void EffetBordureAfficherPlus(bool correct, int width, int height, string couleur, Grid laGrid, int? colonne, int? ligne)
        {
            var brush = (System.Windows.Media.Color)(System.Windows.Media.ColorConverter.ConvertFromString(couleur));

            BordureBtnAfficherPlus.Width = width;
            BordureBtnAfficherPlus.Height = height;
            BordureBtnAfficherPlus.BorderThickness = new Thickness(2);
            BordureBtnAfficherPlus.BorderBrush = new SolidColorBrush(brush);
            BordureBtnAfficherPlus.Opacity = 0;
            BordureBtnAfficherPlus.Margin = new Thickness(30, 0, 0, 0);
            BordureBtnAfficherPlus.CornerRadius = new CornerRadius(10.0);
            Panel.SetZIndex(BordureBtnAfficherPlus, -1);



            try
            {
                if (laGrid != null && colonne != null && colonne >= 0 && ligne != null && ligne >= 0)
                {
                    if (!laGrid.Children.Contains(BordureBtnAfficherPlus))
                    {
                        laGrid.Children.Add(BordureBtnAfficherPlus);
                    }

                    int column = colonne ?? 0;
                    int row = ligne ?? 0;

                    Grid.SetColumn(BordureBtnAfficherPlus, column);
                    Grid.SetRow(BordureBtnAfficherPlus, row);


                    this.RegisterName(BordureBtnAfficherPlus.Name, BordureBtnAfficherPlus);


                }
            }
            catch { }

            if (correct)
            {
                AnimationBordureOn(BordureBtnAfficherPlus);
            }
            else
            {
                AnimationBordureOff(BordureBtnAfficherPlus);
            }
        }

        private void RecupActualites()
        {
            string jsonActualites = File.ReadAllText("json/Actualites.json");

            JsonDocument docActualites = JsonDocument.Parse(jsonActualites);

            JsonElement racine = docActualites.RootElement;

            info1Actualites = racine.GetProperty("Info_1").GetString();
            info2Actualites = racine.GetProperty("Info_2").GetString();
        }

        private void RecupAnnonces()
        {
            string jsonAnnonces = File.ReadAllText("json/Annonces.json");

            JsonDocument docAnnonces = JsonDocument.Parse(jsonAnnonces);

            JsonElement racine = docAnnonces.RootElement;

            info1Annonces = racine.GetProperty("Info_1").GetString();
            info2Annonces = racine.GetProperty("Info_2").GetString();
        }

        private void AfficherActualites(Label Actualites)
        {
            SolidColorBrush couleurFinale = new SolidColorBrush(Colors.White);
            object brush = Actualites.GetValue(Label.ForegroundProperty);

            ColorAnimation AnimationlblActu = new ColorAnimation();

            if (brush is SolidColorBrush couleurDepart)
            {
                couleurDepart = couleurDepart.CloneCurrentValue();
                Actualites.Foreground = couleurDepart;

                AnimationlblActu.From = couleurDepart.Color;
                AnimationlblActu.To = couleurFinale.Color;
                AnimationlblActu.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                couleurDepart.BeginAnimation(SolidColorBrush.ColorProperty, AnimationlblActu, HandoffBehavior.SnapshotAndReplace);
                
            }

            lblInfo1.Content = "Info : " + info1Actualites;
            lblInfo2.Content = "Info : " + info2Actualites;
        }

        private void AfficherAnnonces(Label Annonces)
        {
            SolidColorBrush couleurFinale = new SolidColorBrush(Colors.White);
            object brush = Annonces.GetValue(Label.ForegroundProperty);

            ColorAnimation AnimationlblActu = new ColorAnimation();

            if (brush is SolidColorBrush couleurDepart)
            {
                couleurDepart = couleurDepart.CloneCurrentValue();
                Annonces.Foreground = couleurDepart;

                AnimationlblActu.From = couleurDepart.Color;
                AnimationlblActu.To = couleurFinale.Color;
                AnimationlblActu.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                couleurDepart.BeginAnimation(SolidColorBrush.ColorProperty, AnimationlblActu, HandoffBehavior.SnapshotAndReplace);

            }

            lblInfo1.Content = "Info : " + info1Annonces;
            lblInfo2.Content = "Info : " + info2Annonces;
        }

        private void MasquerActualites(Label Annonces)
        {
            System.Windows.Media.Color couleurFinale  = Colors.DarkGray;
            object brush = Annonces.GetValue(Label.ForegroundProperty);

            ColorAnimation AnimationlblActu = new ColorAnimation();

            if (brush is SolidColorBrush couleurDepart)
            {
                couleurDepart = couleurDepart.CloneCurrentValue();
                Annonces.Foreground = couleurDepart;

                AnimationlblActu.From = couleurDepart.Color;
                AnimationlblActu.To = couleurFinale;
                AnimationlblActu.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                couleurDepart.BeginAnimation(SolidColorBrush.ColorProperty, AnimationlblActu, HandoffBehavior.SnapshotAndReplace);

            }

        }

        private void MasquerAnnonces(Label Annonces)
        {
            System.Windows.Media.Color couleurFinale = Colors.DarkGray;
            object brush = Annonces.GetValue(Label.ForegroundProperty);

            ColorAnimation AnimationlblActu = new ColorAnimation();

            if (brush is SolidColorBrush couleurDepart)
            {
                couleurDepart = couleurDepart.CloneCurrentValue();
                Annonces.Foreground = couleurDepart;

                AnimationlblActu.From = couleurDepart.Color;
                AnimationlblActu.To = couleurFinale;
                AnimationlblActu.Duration = new Duration(TimeSpan.FromSeconds(0.35));

                couleurDepart.BeginAnimation(SolidColorBrush.ColorProperty, AnimationlblActu, HandoffBehavior.SnapshotAndReplace);

            }

        }

        private void BeforeSlideImage()
        {
            
            imgSuivante.Effect = new BlurEffect { Radius = 0 };
            imgActuelle.Effect = new BlurEffect { Radius = 0 };
            imgPrecedente.Effect = new BlurEffect { Radius = 0 };

            imgSuivante.RenderTransform = new TranslateTransform(400, 0);
            imgActuelle.RenderTransform = new TranslateTransform(0, 0);
            imgPrecedente.RenderTransform = new TranslateTransform(-400, 0);

            imgSuivante.Source = new BitmapImage(new Uri("pack://application:,,,/Ressource/dev_preview_copy.png"));
            imgPrecedente.Source = new BitmapImage(new Uri("pack://application:,,,/Ressource/studio_gold.png"));
   
        }

        private void SlideImagesAnimationL()
        {
            TranslateTransform slideSuivante = (TranslateTransform)imgSuivante.RenderTransform;
            TranslateTransform slideActuelle = (TranslateTransform)imgActuelle.RenderTransform;

            BlurEffect blurActuelle = (BlurEffect)imgActuelle.Effect;
            BlurEffect blurSuivante = (BlurEffect)imgSuivante.Effect;
            BlurEffect blurPrecedente = (BlurEffect)imgPrecedente.Effect;

            DoubleAnimation AnimationActuelle = new DoubleAnimation();
            AnimationActuelle.From = 0;
            AnimationActuelle.To = -400;
            AnimationActuelle.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            DoubleAnimation AnimationSuivante = new DoubleAnimation();
            AnimationSuivante.From = 400;
            AnimationSuivante.To = 0;
            AnimationSuivante.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            DoubleAnimation AnimationBlur = new DoubleAnimation();
            AnimationBlur.From = 0;
            AnimationBlur.To = 15;
            AnimationBlur.Duration = new Duration(TimeSpan.FromSeconds(0.10));
            AnimationBlur.AutoReverse = true;


            blurActuelle.BeginAnimation(BlurEffect.RadiusProperty, AnimationBlur, HandoffBehavior.SnapshotAndReplace);
            blurSuivante.BeginAnimation(BlurEffect.RadiusProperty, AnimationBlur, HandoffBehavior.SnapshotAndReplace);
            blurPrecedente.BeginAnimation(BlurEffect.RadiusProperty, AnimationBlur, HandoffBehavior.SnapshotAndReplace);

            slideActuelle.BeginAnimation(TranslateTransform.XProperty, AnimationActuelle, HandoffBehavior.SnapshotAndReplace);
            slideSuivante.BeginAnimation(TranslateTransform.XProperty, AnimationSuivante, HandoffBehavior.SnapshotAndReplace);

            //Permutation

            var temp = imgPrecedente;
            imgPrecedente = imgActuelle;
            imgActuelle = imgSuivante;
            imgSuivante = temp;
        }

        private void SlideImagesAnimationR()
        {
            TranslateTransform slidePrecedente = (TranslateTransform)imgPrecedente.RenderTransform;
            TranslateTransform slideActuelle = (TranslateTransform)imgActuelle.RenderTransform;


            DoubleAnimation AnimationActuelle = new DoubleAnimation();
            AnimationActuelle.From = 0;
            AnimationActuelle.To = 400;
            AnimationActuelle.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            DoubleAnimation AnimationPrecedente = new DoubleAnimation();
            AnimationPrecedente.From = -400;
            AnimationPrecedente.To = 0;
            AnimationPrecedente.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            BlurEffect blurActuelle = (BlurEffect)imgActuelle.Effect;
            BlurEffect blurSuivante = (BlurEffect)imgSuivante.Effect;
            BlurEffect blurPrecedente = (BlurEffect)imgPrecedente.Effect;

            DoubleAnimation AnimationBlur = new DoubleAnimation();
            AnimationBlur.From = 0;
            AnimationBlur.To = 15;
            AnimationBlur.Duration = new Duration(TimeSpan.FromSeconds(0.10));
            AnimationBlur.AutoReverse = true;


            blurActuelle.BeginAnimation(BlurEffect.RadiusProperty, AnimationBlur, HandoffBehavior.SnapshotAndReplace);
            blurSuivante.BeginAnimation(BlurEffect.RadiusProperty, AnimationBlur, HandoffBehavior.SnapshotAndReplace);
            blurPrecedente.BeginAnimation(BlurEffect.RadiusProperty, AnimationBlur, HandoffBehavior.SnapshotAndReplace);

            slideActuelle.BeginAnimation(TranslateTransform.XProperty, AnimationActuelle, HandoffBehavior.SnapshotAndReplace);
            slidePrecedente.BeginAnimation(TranslateTransform.XProperty, AnimationPrecedente, HandoffBehavior.SnapshotAndReplace);

            //Permutation

            var temp = imgSuivante;
            imgSuivante = imgActuelle;
            imgActuelle = imgPrecedente;
            imgPrecedente = temp;
        }

        private void AnimationFlecheOn(Button fleche)
        {
            double debut = (double)(fleche.GetValue(UIElement.OpacityProperty));

            DoubleAnimation Animation = new DoubleAnimation();
            Animation.From = debut;
            Animation.To = 1.0;
            Animation.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            fleche.BeginAnimation(OpacityProperty, Animation, HandoffBehavior.SnapshotAndReplace);
        }

        private void AnimationFlecheOff(Button fleche)
        {
            double debut = (double)(fleche.GetValue(UIElement.OpacityProperty));

            DoubleAnimation Animation = new DoubleAnimation();
            Animation.From = debut;
            Animation.To = 0.3;
            Animation.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            fleche.BeginAnimation(OpacityProperty, Animation, HandoffBehavior.SnapshotAndReplace);
        }

        private async void SlideAuto()
        {
           
            while (continuer)
            {
                await Task.Delay(5000);

                if (continuer)
                {
                    SlideImagesAnimationL();
                }
            }
        }

        /*private void EffetBordureDemarrer(bool correct, int width, int height, System.Windows.Media.Color couleur, Grid laGrid, int? colonne, int? ligne)
        {

            BordureBtnDemarrer.Width = width;
            BordureBtnDemarrer.Height = height;
            BordureBtnDemarrer.BorderThickness = new Thickness(2);
            BordureBtnDemarrer.BorderBrush = new SolidColorBrush(couleur);
            BordureBtnDemarrer.Background = new SolidColorBrush(couleur);
            BordureBtnDemarrer.Opacity = 0;
            BordureBtnDemarrer.Margin = new Thickness(30, 0, 0, 0);
            BordureBtnDemarrer.CornerRadius = new CornerRadius(20.0);
            Panel.SetZIndex(BordureBtnDemarrer, -1);



            try
            {
                if (laGrid != null && colonne != null && colonne >= 0 && ligne != null && ligne >= 0)
                {
                    if (!laGrid.Children.Contains(BordureBtnDemarrer))
                    {
                        laGrid.Children.Add(BordureBtnDemarrer);
                    }

                    int column = colonne ?? 0;
                    int row = ligne ?? 0;

                    Grid.SetColumn(BordureBtnDemarrer, column);
                    Grid.SetRow(BordureBtnDemarrer, row);


                    this.RegisterName(BordureBtnDemarrer.Name, BordureBtnDemarrer);


                }
            }
            catch { }

            if (correct)
            {
                AnimationBordureOn(BordureBtnDemarrer);
            }
            else
            {
                AnimationBordureOff(BordureBtnDemarrer);
            }
        } */

        private void btnReduire_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureFermer(true, 40, 40, Colors.White, grdBarreFermer, 0, 0);
            
        }

        private void btnReduire_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureFermer(false, 40, 40, Colors.White, grdBarreFermer, 0, 0);
            
        }

        private void btnFermer_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureFermer(true, 40, 40, Colors.White, grdBarreFermer, 1, 0);
            
        }

        private void btnFermer_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureFermer(false, 40, 40, Colors.White, grdBarreFermer, 1, 0);
            
        }

        private void btnYoutube_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(true, 63, 58, Colors.Red, grdLiens, 0, 0);
            
        }

        private void btnYoutube_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(false, 63, 58, Colors.Red, grdLiens, 0, 0);
            
        }

        private void btnPixiv_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(true, 63, 58, Colors.DeepSkyBlue, grdLiens, 0, 1);
        }

        private void btnPixiv_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(false, 63, 58, Colors.DeepSkyBlue, grdLiens, 0, 1);
        }

        private void btnDiscord_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(true, 63, 58, Colors.Blue, grdLiens, 0, 2);
        }

        private void btnDiscord_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(false, 63, 58, Colors.Blue, grdLiens, 0, 2);
        }

        private void fondVideo_MediaEnded(object sender, RoutedEventArgs e)
        {
            fondVideo.Position = TimeSpan.Zero;
            fondVideo.Play();
        }

        private void btnAfficherPlus_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureAfficherPlus(true, 66, 66, "#FFDC8A7C", grdDemarrer, 1, 0);
        }

        private void btnAfficherPlus_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureAfficherPlus(false, 66, 66, "#FFDC8A7C", grdDemarrer, 1, 0);
        }

        private void btnDemarrer_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationOnBdrDemarrer(bdrDemarrer, "#212429");
            AnimationOnBtnDemarrer(btnDemarrer, "#FFDC8A7C");
        }

        private void btnDemarrer_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationOutBdrDemarrer(bdrDemarrer, "#FFDC8A7C");
            AnimationOutBtnDemarrer(btnDemarrer, "#212429");
        }

        private void lblAnnonces_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AfficherAnnonces(lblAnnonces);
            MasquerActualites(lblActualites);
        }

        private void lblActualites_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AfficherActualites(lblActualites);
            MasquerAnnonces(lblAnnonces);
        }

        private void btnLFleche_Click(object sender, RoutedEventArgs e)
        {
            SlideImagesAnimationL();
        }

        private void btnRFleche_Click(object sender, RoutedEventArgs e)
        {
            SlideImagesAnimationR();
        }

        private void btnLFleche_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationFlecheOn(btnLFleche);
        }

        private void btnLFleche_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationFlecheOff(btnLFleche);
        }
        private void btnRFleche_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationFlecheOn(btnRFleche);
        }

        private void btnRFleche_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationFlecheOff(btnRFleche);
        }

        private void btnAfficherPlus_Click(object sender, RoutedEventArgs e)
        {
            var window = new BarsWindow();
            window.Owner = this;
            
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            window.ShowDialog();
        }

        private void btnYoutube_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://www.youtube.com/@nrezee");

            ProcessStartInfo infos = new ProcessStartInfo();
            infos.FileName = url;
            infos.UseShellExecute = true;

            Process lancer = Process.Start(infos);
        }

        private void btnPixiv_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://www.pixiv.net/en/artworks/139788544");

            ProcessStartInfo infos = new ProcessStartInfo();

            infos.FileName = url;
            infos.UseShellExecute = true;

            Process lancer = Process.Start(infos);
        }

        private void btnDiscord_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://discord.gg/eSqbtXdZ6");

            ProcessStartInfo infos = new ProcessStartInfo();

            infos.FileName = url;
            infos.UseShellExecute = true;

            Process lancer = Process.Start(infos);
        }

        private void imgActuelle_MouseEnter(object sender, MouseEventArgs e)
        {
            imgActuelle.Cursor = Cursors.Hand;
        }

        private void imgActuelle_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var url = ("https://nurezee.github.io/PapInkWorld/");

            ProcessStartInfo infos = new ProcessStartInfo();

            infos.FileName = url;
            infos.UseShellExecute = true;

            Process lancer = Process.Start(infos);
        }

        private void btnReduire_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
            
        }

        private void btnFermer_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Viewbox_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://github.com/Nurezee");

            ProcessStartInfo infos = new ProcessStartInfo();
            infos.FileName = url;
            infos.UseShellExecute = true;

            Process lancer = Process.Start(infos);
        }

        private void btnDemarrer_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://nurezee.github.io/PapInkWorld/html/info.html");

            ProcessStartInfo infos = new ProcessStartInfo();

            infos.FileName = url;
            infos.UseShellExecute = true;

            Process lancer = Process.Start(infos);
        }
    }
}

