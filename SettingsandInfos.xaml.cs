using Microsoft.Win32;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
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
        public static double? LauncherLog;

        List<string> ListeDesLOG = new List<string>();

        string PapInkWorldexe;

        string dossierChemin, dossierNom;

        string[] Fichiers;

        public static int SQLReturnValueInt;
        public static string SQLReturnValueString;

        public static SettingsandInfos Instance;
        public SettingsandInfos()
        {
            InitializeComponent();
            Instance = this;

            cbxLangue.SelectedIndex = 0;

            Modules.AnimationBtnFRGProperty(btnInfoPrincipales, "#FFF");

            bdrInfosPrincipales.Visibility = Visibility.Visible;

            DataBaseManager.SQLQueriesSelect("OpenStart", "Settings", 1, true);
            DataBaseManager.SQLQueriesSelect("Location", "GameFilesLocation", 1, false);

            if (SQLReturnValueInt == 0)
            {
                cbxDemarrage.SelectedIndex = 1;
            }
            else
            {
                cbxDemarrage.SelectedIndex = 0;
            }

            if (SQLReturnValueString != null && SQLReturnValueString.Contains("PapInkWorld.exe"))
            {
                PapInkWorldexe = SQLReturnValueString;
                FileInfo fichier = new FileInfo(PapInkWorldexe);

                dossierChemin = fichier.DirectoryName;
                
                if (Fichiers is not null)
                {
                    Array.Clear(Fichiers);
                }

                Fichiers = Directory.GetFiles(dossierChemin);

                PapInkWorldInfos();
                Modules.AnimationBdrBBrushProperty(bdrLocaliserJeu, Colors.Lime);
                Modules.AnimationBdrBBrushProperty(bdrCheminDossier, Colors.Lime);
                lblDesinstaller.IsEnabled = true;
                lblOuvrirDossier.IsEnabled = true;
                cbxDemarrage.IsEnabled = true;
            }
            else
            {
                PapInkWorldInfosNone();
            }




        }


        private void ShowSection()
        {
            if (indice.Equals(1))
            {
                bdrInfosPrincipales.Visibility = Visibility.Visible;
                bdrAPropos.Visibility = Visibility.Hidden;
                bdrParamAvances.Visibility = Visibility.Hidden;
            }
            else if (indice.Equals(2))
            {
                bdrParamAvances.Visibility = Visibility.Visible;
                bdrAPropos.Visibility = Visibility.Hidden;
                bdrInfosPrincipales.Visibility = Visibility.Hidden;
            }
            else if (indice.Equals(3))
            {
                bdrAPropos.Visibility = Visibility.Visible;
                bdrInfosPrincipales.Visibility = Visibility.Hidden;
                bdrParamAvances.Visibility = Visibility.Hidden;
            }
        }

        

        private void SelectionnerDossier()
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

                    if (Fichiers is not null)
                    {
                        Array.Clear(Fichiers);
                    }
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
                                Modules.JouerAudio("Ressource/sergequadrado-announcement-sound-4-21464.mp3");
                                lblDesinstaller.IsEnabled = true;
                                lblOuvrirDossier.IsEnabled = true;
                                cbxDemarrage.IsEnabled = true;

                                DataBaseManager.SQLQueriesUpdate("Location", null, PapInkWorldexe, "GameFilesLocation", 1);

                            }

                        }
                    }

                    if (!dossierNom.Contains("Nurezee Studios"))
                    {
                        lblDesinstaller.IsEnabled = false;
                        lblOuvrirDossier.IsEnabled = false;
                        cbxDemarrage.IsEnabled = false;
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
            API.RecupererVersionDisponible(1);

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

                    Modules.JouerAudio("Ressource/sergequadrado-announcement-sound-4-21464.mp3");
                    dialogResultWindow.ShowDialog();

                    lblDesinstaller.IsEnabled = false;
                    lblOuvrirDossier.IsEnabled = false;

                    PapInkWorldInfosNone();
                    Modules.AnimationBdrBBrushProperty(bdrCheminDossier, Colors.DarkGray);
                    Modules.AnimationBdrBBrushProperty(bdrLocaliserJeu, Colors.DarkGray);

                }
            }
        
        }

        private void key(bool AutomaticisActivated)
        {
            if (PapInkWorldexe != null && AutomaticisActivated)
            {
                RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
                
                if (key != null)
                {
                    key.SetValue("Nurezee_Studios", PapInkWorldexe);
                    key.Dispose();

                }
            }
            else if (PapInkWorldexe != null && !AutomaticisActivated)
            {
                RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
                
                if (key != null)
                {
                    try
                    {      
                        key.DeleteValue("Nurezee_Studios");
                        key.Dispose();
                    }
                    catch
                    {
                        var DialogWindow = new Dialog("Error", Colors.Red, $"> There is not any activation key{Environment.NewLine}for this current user.", false);
                        DialogWindow.Owner = this;
                        DialogWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                        DialogWindow.ShowDialog();
                    }
                    
                }
            }
            else if (PapInkWorldexe == null)
            {
                if (this.IsLoaded)
                {
                    var DialogWindow = new Dialog("Error", Colors.Red, $"> You need to locate the folder first{Environment.NewLine}in the 'Main Informations' section.", false);
                    DialogWindow.Owner = this;
                    DialogWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                    DialogWindow.ShowDialog();

                }
            }

        }

        private void OuvrirDossier()
        {
            if (dossierChemin != null)
            {
                var uri = (dossierChemin);

                API.LiensdeRedirection(uri);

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

        

        private void lblDesinstaller_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Desinstaller();
        }

        private void lblOuvrirDossier_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OuvrirDossier();
        }
        private void btnInfoPrincipales_Click(object sender, RoutedEventArgs e)
        {
            Modules.AnimationBtnFRGProperty(btnInfoPrincipales, "#FFF");
            Modules.AnimationBtnFRGProperty(btnInfoAvances, "#FFC3C3C3");
            Modules.AnimationBtnFRGProperty(btnInfoAPropos, "#FFC3C3C3");
            indice = 1;
            ShowSection();
        }

        private void btnInfoAvances_Click(object sender, RoutedEventArgs e)
        {
            Modules.AnimationBtnFRGProperty(btnInfoAvances, "#FFF");
            Modules.AnimationBtnFRGProperty(btnInfoPrincipales, "#FFC3C3C3");
            Modules.AnimationBtnFRGProperty(btnInfoAPropos, "#FFC3C3C3");
            indice = 2;
            ShowSection();
        }

        private void btnInfoAPropos_Click(object sender, RoutedEventArgs e)
        {
            Modules.AnimationBtnFRGProperty(btnInfoAPropos, "#FFF");
            Modules.AnimationBtnFRGProperty(btnInfoAvances, "#FFC3C3C3");
            Modules.AnimationBtnFRGProperty(btnInfoPrincipales, "#FFC3C3C3");
            indice = 3;
            ShowSection();
        }

        private void cbxDemarrage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbxDemarrage.SelectedIndex.Equals(0))
            {
                key(true);
                DataBaseManager.SQLQueriesUpdate("OpenStart", 1, null, "Settings", 1);
            }
            else if (cbxDemarrage.SelectedIndex.Equals(1))
            {
                key(false);
                DataBaseManager.SQLQueriesUpdate("OpenStart", 0, null, "Settings", 1);
            }
        }

        private async void lblViewLog_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            await API.RecupererVersionDisponible(2);

            string FinalLog =  $"Release {LauncherLog:0.00} : First release available for the Launcher.{ Environment.NewLine}This contains all the features developed before 12/25/2026";
            
            if (!ListeDesLOG.Contains(FinalLog))
            {
                ListeDesLOG.Add(FinalLog);
            }

            var DialogWindow = new ScrollViewerDialog("Update log", Colors.LightPink, null, ListeDesLOG, false);
            DialogWindow.Owner = this;
            DialogWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            Modules.JouerAudio("Ressource/sergequadrado-announcement-sound-4-21464.mp3");
            DialogWindow.ShowDialog();
        }
        private void lblViewLog_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblViewLog_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }

        private void lblPolicyPriacy_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            API.LiensdeRedirection("https://papinkworld.nurezee.com/html/termsofuse-privacypolicylauncher/");
        }

        private void lblPolicyPriacy_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblPolicyPriacy_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }

        private void lblUserAg_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblUserAg_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }

        private void lblUserAg_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            API.LiensdeRedirection("https://papinkworld.nurezee.com/html/useragreementlauncher/");
        }


        private void bdrLocaliserJeu_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Modules.AnimationBdrBBrushProperty(bdrCheminDossier, Colors.DarkGray);
            Modules.AnimationBdrBBrushProperty(bdrLocaliserJeu, Colors.DarkGray);
            SelectionnerDossier();
        }
        private void bdrLocaliserJeu_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void bdrLocaliserJeu_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }
    }
}
