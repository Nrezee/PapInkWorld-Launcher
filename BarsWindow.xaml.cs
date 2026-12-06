using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Launcher
{
    /// <summary>
    /// Logique d'interaction pour BarsWindow.xaml
    /// </summary>
    public partial class BarsWindow : Window
    {

        int indice;

        string PapInkWorldexe;

        string dossierChemin, dossierNom;

        string[] Fichiers;
        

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

        private void AnimationCouleur(Border section)
        {
            Color couleurFinale = Color.FromRgb(236, 33, 33); ;
            couleurFinale = Colors.Red;

            var couleur = section.GetValue(Border.BorderBrushProperty);

            ColorAnimation animation = new ColorAnimation();
            animation.Duration = new Duration(TimeSpan.FromSeconds(0.20));

            if (couleur is SolidColorBrush brush)
            {
                brush = brush.CloneCurrentValue();
                section.BorderBrush = brush;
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

        private async void RecupererVersionDisponible()
        {
            HttpClient client = new HttpClient();

            string url = "https://nurezee.github.io/PapInkWorld/json/main_infos.json";

            string reponse = await client.GetStringAsync(url);

            JsonDocument document = JsonDocument.Parse(reponse);
            JsonElement racine = document.RootElement;

            double? version = racine.GetProperty("version").GetDouble();

            if (version != null)
            {
                lblVersionDuJeu.Content = $"Game release : {version}";
            }
        }

        private void OuvrirDossier()
        {
            try
            {
                OpenFolderDialog dialog = new OpenFolderDialog();

                dialog.Multiselect = false;
                dialog.Title = "Select a folder";

                bool? result = dialog.ShowDialog();

                if (result == true)
                {
                    dossierChemin = dialog.FolderName;
                    dossierNom = dialog.SafeFolderName;

                    Fichiers = Directory.GetFiles(dossierChemin);

                    foreach (string fichier in Fichiers)
                    {
                        if (fichier.Contains("PapInkWorld"))
                        {    
                            string extension = System.IO.Path.GetExtension(fichier);
                        
                            if (extension == ".exe")
                            {
                                PapInkWorldexe = fichier;
                                PapInkWorldInfos();
                                AnimationLocaliserJeu("#48ff00", bdrLocaliserJeu);
                                AnimationLocaliserJeu("#48ff00", bdrCheminDossier);
                                lblDesinstaller.IsEnabled = true;
                            }

                        }
                    }

                    if (!dossierNom.Contains("Nurezee Studios"))
                    {
                        lblDesinstaller.IsEnabled = false;
                        PapInkWorldInfosNone();
                        AnimationCouleur(bdrLocaliserJeu);
                        AnimationCouleur(bdrCheminDossier);
                    }
                }

            }
            catch
            {

            }
        }

        private void PapInkWorldInfos()
        {
            RecupererVersionDisponible();

            FileInfo fichier = new FileInfo(PapInkWorldexe);

            double tailleMB = Math.Round(fichier.Length / (1024.0 * 1024.0), 2);
            double tailleGB = Math.Round(fichier.Length / (1024.0 * 1024.0 * 1024.0), 2);

            DateTime date = fichier.CreationTime.Date;

            string? version = FileVersionInfo.GetVersionInfo(PapInkWorldexe).FileVersion;
            string? publisher = FileVersionInfo.GetVersionInfo(PapInkWorldexe).CompanyName;

            lblTaille.Content = $"Size : {tailleMB} MB / {tailleGB} GB";
            lblDate.Content = $"Installation date : {date}";
            lblVersion.Content = "Game file version : " + version;
            lblAuteur.Content = "Publishier : " + publisher;
            lblCheminDuJeu.Content = PapInkWorldexe;

        }

        private void PapInkWorldInfosNone()
        {
            lblTaille.Content = "Size :";
            lblDate.Content = $"Installation date : ";
            lblVersion.Content = "Game file version : ";
            lblAuteur.Content = "Publishier : ";
            lblCheminDuJeu.Content = "Path : None";
        }

        private async void Desinstaller()
        {
            var dialogWindow = new Dialog("Uninstall confirmation ?", null, $"> Do you want to uninstall the game folder{Environment.NewLine}and all the files that it contains ?");
            dialogWindow.Owner = this;
            dialogWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            

            bool? resultat = dialogWindow.ShowDialog();

            if (resultat == true)
            {
                ProgressBar progression = new ProgressBar();
                progression.Width = 400;
                progression.Height = 20;
                progression.Minimum = 0;
                progression.Maximum = 100;
                progression.Value = 0;
                progression.Orientation = Orientation.Horizontal;
                MainGrid.Children.Add(progression);
                Grid.SetZIndex(progression, 100);
                progression.HorizontalAlignment = HorizontalAlignment.Center;
                progression.VerticalAlignment = VerticalAlignment.Center;
                

                IProgress<int> progress = new Progress<int>();
                
                ((Progress<int>)progress).ProgressChanged += (sender, value) =>
                {
                    progression.Value = value;
                };

                int totalFichiers = Fichiers.Count();
                int i = 1;
                bool completed = false;
                

                await Task.Run(() =>
                {
                    foreach (string fichier in Fichiers)
                    {
                        FileInfo temp = new FileInfo(fichier);

                        temp.Delete();

                        int valeur = (int)(i * 100.0 / totalFichiers);

                        i++;

                        progress.Report(valeur);
                    }

                    List<string> lesFichiers = new List<string>(Fichiers);
                    lesFichiers.Clear();



                    if (lesFichiers.Count() == 0)
                    {
                        Directory.Delete(dossierChemin, true);
                        completed = true;
                    }
                });

                if (completed)
                {
                    MainGrid.Children.Remove(progression);
                    var dialogResultWindow = new Dialog("Completed", "#48ff00", $"> Uninstallation done !{Environment.NewLine}You are still able to download the game again.");
                    dialogResultWindow.Owner = this;
                    dialogResultWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    dialogResultWindow.ShowDialog();
                    lblDesinstaller.IsEnabled = false;

                }
            }
        
        }

        
        private void AnimationLocaliserJeu(string couleur, Border bordure)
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
            
        }

        private void lblDesinstaller_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Desinstaller();
        }

        private void bdrLocaliserJeu_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            AnimationLocaliserJeu("#A9A9A9", bdrLocaliserJeu);
            AnimationLocaliserJeu("#A9A9A9", bdrCheminDossier);
            OuvrirDossier();
        }
    }
}
