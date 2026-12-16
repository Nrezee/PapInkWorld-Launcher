using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Launcher
{
    public class API
    {

        //API REST GET
        public static void RecupActualites()
        {
            string jsonActualites = File.ReadAllText("json/Actualites.json");

            JsonDocument docActualites = JsonDocument.Parse(jsonActualites);

            JsonElement racine = docActualites.RootElement;

            MainWindow.info1Actualites = racine.GetProperty("Info_1").GetString();
            MainWindow.info2Actualites = racine.GetProperty("Info_2").GetString();

            
        }

        public static void RecupAnnonces()
        {
            string jsonAnnonces = File.ReadAllText("json/Annonces.json");

            JsonDocument docAnnonces = JsonDocument.Parse(jsonAnnonces);

            JsonElement racine = docAnnonces.RootElement;

            MainWindow.info1Annonces = racine.GetProperty("Info_1").GetString();
            MainWindow.info2Annonces = racine.GetProperty("Info_2").GetString();
        }

        public static async Task RecupererVersionDisponible(int choice)
        {
            HttpClient client = new HttpClient();

            string url = "https://papinkworld.nurezee.com/json/main_infos.json";

            string reponse = await client.GetStringAsync(url);

            JsonDocument document = JsonDocument.Parse(reponse);
            JsonElement racine = document.RootElement;

            double? version = racine.GetProperty("version").GetDouble();
            double? LauncherLog = racine.GetProperty("log").GetDouble();

            if (version != null && choice == 1)
            {
                SettingsandInfos.Instance.lblVersionDuJeu.Content = $"PapInkWorld Available Version : {version}";
            }


            if (LauncherLog != null && choice == 2)
            {
                SettingsandInfos.LauncherLog = LauncherLog;
            }

            if (version != null && choice == 3)
            {
                MainWindow.Instance.lblVersion.Content = $"PapInkWorld Available Version : {version}";
            }
        }

        


        //Liens de redirection

        public static void LiensdeRedirection(string lien)
        {
            var url = lien;

            ProcessStartInfo infos = new ProcessStartInfo();
            infos.FileName = url;
            infos.UseShellExecute = true;

            Process.Start(infos);
        }
    }
}
