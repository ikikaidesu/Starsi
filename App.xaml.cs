using steamParser.utilities;
using steamParser.utilities.dirService;
using steamParser.utilities.fileService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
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
        // Основная директория для хранения данных
        private readonly string mainDirectory = Path.Combine(
                                         Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                         "ikikaidesu",
                                         "Starsi");
        private readonly string apiKeyFileName = "apiKey.txt";
        private string apiKeyFilePath;

        protected override void OnStartup(StartupEventArgs e)
        {
            // при запуске
            base.OnStartup(e);

            // сервисы
            // создание папочки нашей
            dirService dirService = new dirService();
            dirService.createGifsDirectory(mainDirectory);
            // создание текстового файла где апи ключ
            apiKeyFilePath = Path.Combine(mainDirectory, apiKeyFileName);
            fileService fileService = new fileService();
            fileService.createFile(apiKeyFilePath);
            // дата сервис
            dataService.dirService = dirService;
            dataService.fileService = fileService;
            dataService.apiKeyFilePath = apiKeyFilePath;


            // создаем окошко основное
            mainWindow = new MainWindow();
            mainVM = new vm_navigation();
            mainWindow.DataContext = mainVM;
            mainWindow.Show();
        }
    }
}
