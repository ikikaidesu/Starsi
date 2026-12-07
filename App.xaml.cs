using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace steamParser
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        // основное окно
        vm_navigation mainVM;
        Window mainWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            // при запуске
            base.OnStartup(e);

            // создаем окошко основное
            mainWindow = new MainWindow();
            mainVM = new vm_navigation();
            mainWindow.DataContext = mainVM;
            mainWindow.Show();
        }
    }
}
