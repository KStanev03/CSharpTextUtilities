using System.Configuration;
using System.Data;
using System.Windows;


namespace LibraryApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            new LoginWindow().Show();
        }
    }
}
