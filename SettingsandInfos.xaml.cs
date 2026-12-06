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
    public partial class SettingsandInfos : Window
    {

        public static int indice;

        string PapInkWorldexe;

        string dossierChemin, dossierNom;

        string[] Fichiers;

        public static SettingsandInfos Instance;
        public SettingsandInfos()
        {
            InitializeComponent();
            Instance = this;

            cbxLangue.SelectedIndex = 0;

            Modules.AnimationBtnFRGProperty(btnInfoPrincipales, "#FFF");
            bdrInfosPrincipales.Visibility = Visibility.Visible;

            
        }


        private void ShowSection()
        {
            if (indice.Equals(1))
            {
                bdrInfosPrincipales.Visibility = Visibility.Visible;
            }
            else if (indice.Equals(2))
            {
                
            }else if (indice.Equals(3))
            {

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
                                Modules.AnimationBdrBBrushProperty(bdrLocaliserJeu, Colors.Lime);
                                Modules.AnimationBdrBBrushProperty(bdrCheminDossier, Colors.Lime);
                                lblDesinstaller.IsEnabled = true;
                            }

                        }
                    }

                    if (!dossierNom.Contains("Nurezee Studios"))
                    {
                        lblDesinstaller.IsEnabled = false;
                        PapInkWorldInfosNone();
                        Modules.AnimationBdrBBrushProperty(bdrLocaliserJeu, Colors.Red);
                        Modules.AnimationBdrBBrushProperty(bdrCheminDossier, Colors.Red);
                    }
                }

            }
            catch
            {

            }
        }

        private void PapInkWorldInfos()
        {
            API.RecupererVersionDisponible();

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
            var dialogWindow = new Dialog("Uninstall confirmation ?", Colors.DarkGray, $"> Do you want to uninstall the game folder{Environment.NewLine}and all the files that it contains ?", true);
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

                    var dialogResultWindow = new Dialog("Completed", Colors.Lime, $"> Uninstallation done !{Environment.NewLine}You are still able to download the game again.", false);
                 
                    dialogResultWindow.Owner = this;
                    dialogResultWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                    dialogResultWindow.ShowDialog();

                    lblDesinstaller.IsEnabled = false;

                    PapInkWorldInfosNone();
                    Modules.AnimationBdrBBrushProperty(bdrCheminDossier, Colors.DarkGray);
                    Modules.AnimationBdrBBrushProperty(bdrLocaliserJeu, Colors.DarkGray);

                }
            }
        
        }


        private void btnFermer_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

       

        private void btnFermer_MouseEnter(object sender, MouseEventArgs e)
        {
            Modules.AnimationBdrOpacity(bdrBarreFermer, 1.0);
        }

        private void btnFermer_MouseLeave(object sender, MouseEventArgs e)
        {
            Modules.AnimationBdrOpacity(bdrBarreFermer, 0.0);
        }

        private void btnInfoPrincipales_Click(object sender, RoutedEventArgs e)
        {
            Modules.AnimationBtnFRGProperty(btnInfoPrincipales, "#FFF");
            indice = 1;
            ShowSection();
        }

        private void lblDesinstaller_MouseEnter(object sender, MouseEventArgs e)
        {
            Modules.ChangementImageDesinstaller("pack://application:,,,/Ressource/trash-can-solid_red.png", Colors.Red);
        }

        private void lblDesinstaller_MouseLeave(object sender, MouseEventArgs e)
        {
            Modules.ChangementImageDesinstaller("pack://application:,,,/Ressource/trash-can-solid_white.png", Colors.White);
        }

        private void lblOuvrirDossier_MouseEnter(object sender, MouseEventArgs e)
        {
            Modules.ChangementImageDossier("pack://application:,,,/Ressource/folder-open-solid_yellow.png", Colors.Yellow);
        }

        private void lblOuvrirDossier_MouseLeave(object sender, MouseEventArgs e)
        {
            Modules.ChangementImageDossier("pack://application:,,,/Ressource/folder-open-solid_white.png", Colors.White);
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
            Modules.AnimationBdrBBrushProperty(bdrCheminDossier, Colors.DarkGray);
            Modules.AnimationBdrBBrushProperty(bdrLocaliserJeu, Colors.DarkGray);
            OuvrirDossier();
        }
    }
}
