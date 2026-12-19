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

        public static string? info1Actualites;
        public static string? info2Actualites;

        public static string? info1Annonces;
        public static string? info2Annonces;

        public static string fichierAppDate;

        bool continuer;

        public static MainWindow Instance;
        public MainWindow()
        {
            InitializeComponent();

            Instance = this;
      
            Uri iconUri = new Uri("pack://application:,,,/Ressource/papinkworld_new_ic.ico", UriKind.RelativeOrAbsolute);
            this.Icon = BitmapFrame.Create(iconUri);

            fondVideo.Play();

            API.RecupActualites();
            API.RecupAnnonces();
            RecupVersion();

            lblAnnonces_MouseDoubleClick(null, null);

            BeforeSlideImage();

            continuer = true;
            SlideAuto();

            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dossierAppData = System.IO.Path.Combine(appData, "Nurezee Studios");
            Directory.CreateDirectory(dossierAppData);
            string dossierDBAppData = System.IO.Path.Combine(dossierAppData, "DataBaseManager");
            Directory.CreateDirectory(dossierDBAppData);
            fichierAppDate = System.IO.Path.Combine(dossierDBAppData, "papinkworld_launcher.db");

            if (!System.IO.File.Exists(fichierAppDate))
            {
                System.IO.File.Copy(@"DataBaseManager\papinkworld_launcher.db", fichierAppDate);
            }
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
                Modules.AnimationBdrOpacity(BordureGrdFermer, 1.0);
            }
            else
            {
                Modules.AnimationBdrOpacity(BordureGrdFermer, 0.0);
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
                Modules.AnimationBdrOpacity(BordureGrdLiens, 1.0);
            }
            else
            {
                Modules.AnimationBdrOpacity(BordureGrdLiens, 0.0);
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
                Modules.AnimationBdrOpacity(BordureBtnAfficherPlus, 1.0);
            }
            else
            {
                Modules.AnimationBdrOpacity(BordureBtnAfficherPlus, 0.0);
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

        private async void RecupVersion()
        {
            await API.RecupererVersionDisponible(3);
        }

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
            this.Cursor = Cursors.Hand;
            
        }

        private void btnYoutube_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(false, 63, 58, Colors.Red, grdLiens, 0, 0);
            this.Cursor = Cursors.Arrow;

        }

        private void btnPixiv_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(true, 63, 58, Colors.DeepSkyBlue, grdLiens, 0, 1);
            this.Cursor = Cursors.Hand;
        }

        private void btnPixiv_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(false, 63, 58, Colors.DeepSkyBlue, grdLiens, 0, 1);
            this.Cursor = Cursors.Arrow;
        }

        private void btnDiscord_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(true, 63, 58, Colors.Blue, grdLiens, 0, 2);
            this.Cursor = Cursors.Hand;
        }

        private void btnDiscord_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureLiens(false, 63, 58, Colors.Blue, grdLiens, 0, 2);
            this.Cursor = Cursors.Arrow;
        }

        private void fondVideo_MediaEnded(object sender, RoutedEventArgs e)
        {
            fondVideo.Position = TimeSpan.Zero;
            fondVideo.Play();
        }

        private void btnAfficherPlus_MouseEnter(object sender, MouseEventArgs e)
        {
            EffetBordureAfficherPlus(true, 66, 66, "#FFDC8A7C", grdDemarrer, 1, 0);
            this.Cursor = Cursors.Hand;
        }

        private void btnAfficherPlus_MouseLeave(object sender, MouseEventArgs e)
        {
            EffetBordureAfficherPlus(false, 66, 66, "#FFDC8A7C", grdDemarrer, 1, 0);
            this.Cursor = Cursors.Arrow;
        }

        private void btnDemarrer_MouseEnter(object sender, MouseEventArgs e)
        {
            Modules.AnimationBdrBGProperty(bdrDemarrer, "#212429");
            Modules.AnimationBtnFRGProperty(btnDemarrer, "#FFDC8A7C");
            this.Cursor = Cursors.Hand;
        }

        private void btnDemarrer_MouseLeave(object sender, MouseEventArgs e)
        {
            Modules.AnimationBdrBGProperty(bdrDemarrer, "#FFDC8A7C");
            Modules.AnimationBtnFRGProperty(btnDemarrer, "#212429");
            this.Cursor = Cursors.Arrow;
        }

        private void lblAnnonces_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Modules.AnimationLblFRGProperty(lblAnnonces, Colors.White, false);
            Modules.AnimationLblFRGProperty(lblActualites, Colors.DarkGray, false);
            lblInfo1.Content = "Info : " + info1Annonces;
            lblInfo2.Content = "Info : " + info2Annonces;
        }

        private void lblActualites_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Modules.AnimationLblFRGProperty(lblActualites, Colors.White, false);
            Modules.AnimationLblFRGProperty(lblAnnonces, Colors.DarkGray, false);
            lblInfo1.Content = "Info : " + info1Actualites;
            lblInfo2.Content = "Info : " + info2Actualites;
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
            this.Cursor = Cursors.Hand;
        }

        private void btnLFleche_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationFlecheOff(btnLFleche);
            this.Cursor = Cursors.Arrow;
        }
        private void btnRFleche_MouseEnter(object sender, MouseEventArgs e)
        {
            AnimationFlecheOn(btnRFleche);
            this.Cursor = Cursors.Hand;
        }

        private void btnRFleche_MouseLeave(object sender, MouseEventArgs e)
        {
            AnimationFlecheOff(btnRFleche);
            this.Cursor = Cursors.Arrow;
        }

        private void btnAfficherPlus_Click(object sender, RoutedEventArgs e)
        {
            var window = new SettingsandInfos();
            window.Owner = this;
            
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            
            window.ShowDialog();

            
        }

        private void btnYoutube_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://www.youtube.com/@nrezee");

            API.LiensdeRedirection(url);
        }

        private void btnPixiv_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://www.pixiv.net/en/artworks/139788544");

            API.LiensdeRedirection(url);
        }

        private void btnDiscord_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://discord.gg/eSqbtXdZ6");


            API.LiensdeRedirection(url);
        }

        private void BtnPFP_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://github.com/Nurezee");

            API.LiensdeRedirection(url);
        }

        private void btnDemarrer_Click(object sender, RoutedEventArgs e)
        {
            var url = ("https://papinkworld.nurezee.com/html/info.html");

            API.LiensdeRedirection(url);
        }
        private void imgActuelle_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var url = ("https://papinkworld.nurezee.com/");

            API.LiensdeRedirection(url);
        }
        private void imgActuelle_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }
        private void imgActuelle_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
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

    }
}

