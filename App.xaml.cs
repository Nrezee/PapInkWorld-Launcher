using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;

namespace Launcher
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Force l'application à chercher ses fichiers dans son propre dossier
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
            base.OnStartup(e);
        }

    }

}
