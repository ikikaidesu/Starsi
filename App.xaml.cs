using steamParser.utilities;
using steamParser.utilities.dbService;
using steamParser.utilities.dirService;
using steamParser.utilities.fileService;
using steamParser.utilities.mediaService;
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
        private readonly string tempDirName = "temp";
        private string tempDir;
        private readonly string steamApiKeyFileName = "steamApiKey.txt";
        private string steamApiKeyFilePath;
        private readonly string steamgridApiKeyFileName = "steamgridApiKey.txt";
        private string steamgridApiKeyFilePath;
        // бд
        private string dbFileName = "db.sqlite";
        private string dbPath;

        protected override void OnStartup(StartupEventArgs e)
        {
            // при запуске
            base.OnStartup(e);

            // сервисы
            // создание папочки нашей
            dirService dirService = new dirService();
            dirService.createDirectory(mainDirectory);

            tempDir = Path.Combine(mainDirectory, tempDirName);
            dirService.createDirectory(tempDir);
            dataService.tempDir = tempDir;

            // сервис работы с файлами
            fileService fileService = new fileService();
            // создание текстового файла где апи ключ стима
            steamApiKeyFilePath = Path.Combine(mainDirectory, steamApiKeyFileName);
            fileService.createFile(steamApiKeyFilePath);
            // создание текстового файла где апи ключ стимгрид
            steamgridApiKeyFilePath = Path.Combine(mainDirectory, steamgridApiKeyFileName);
            fileService.createFile(steamgridApiKeyFilePath);
            // Сервис работы с бд
            dbPath = Path.Combine(mainDirectory, dbFileName);
            dbService dbService = new dbService(dbPath);
            if (fileService.isFileExist(dbPath) == false)
            {
                fileService.createFile(dbPath);
                dbService.createDBTables();
            }

            // медиа сервис
            mediaServiceSteam mediaSteam = new mediaServiceSteam();

            // дата сервис
            dataService.dirService = dirService;
            dataService.fileService = fileService;
            dataService.dbService = dbService;
            dataService.mediaSteam = mediaSteam;
            dataService.projectDir = mainDirectory;
            dataService.steamApiKeyFilePath = steamApiKeyFilePath;
            dataService.steamgridApiKeyFilePath = steamgridApiKeyFilePath;
            dataService.dbPath = dbPath;

            // инициализация данных
            mediaSteam.initializeData();

            // создаем окошко основное
            mainWindow = new MainWindow();
            mainVM = new vm_navigation();
            mainWindow.DataContext = mainVM;
            mainWindow.Show();
        }
    }
}
