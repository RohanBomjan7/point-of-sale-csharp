using System.Configuration;
using System.Data;
using System.Windows;

namespace SubHero.PointOfSale
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// star
        /// </summary>
        /// <param name="e">a</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            new MainWindow().Show();
        }
    }

}
