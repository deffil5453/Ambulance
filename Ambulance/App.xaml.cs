using Ambulance.AmbulanceDbContext;
using Ambulance.View.Main;
using Ambulance.ViewModel.Main;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Ambulance
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void StartApp(object sender, StartupEventArgs e)
        {
            //ShutdownMode = ShutdownMode.OnExplicitShutdown;
            
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.DataContext = new LoginViewModel();
            loginWindow.Show();
        }
    }

}
