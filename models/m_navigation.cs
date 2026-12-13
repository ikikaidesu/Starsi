using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;
using steamParser.entities;
using steamParser.utilities;
using steamParser.utilities.entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace steamParser.models
{
    public class m_navigation
    {
        public void clearDbData()
        {
            dataService.dbService.clearTableGames();
        }

        /// <summary>
        /// Метод открытия диалогового окна для выбора места для создания файла .json с данными парсинга
        /// </summary>
        /// <param name="games"></param>
        public void downloadJson(List<SteamGameEntity> games)
        {
            var folderDialog = new CommonOpenFileDialog()
            {
                Title = "Выберите директорию",
                IsFolderPicker = true
            };

            if (folderDialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                string dirPath = folderDialog.FileName;
                createAndFillJsonFile(games, dirPath);
            }
        }

        /// <summary>
        /// Метод создания и заполнениялроммавуцйфывккеош
        /// ааааааааццццццццлрууегшщзждбльорпавыывапролджданными файла .json
        /// </summary>
        private void createAndFillJsonFile(List<SteamGameEntity> games, string dirPath)
        {
            string fileName = $"starsi data " + DateTime.Now.ToString("MM/dd/yyyy") + ".json";
            string fileFullPath = Path.Combine(dirPath, fileName);

            steamGameJsonDataEntity gameJsonData = new steamGameJsonDataEntity();
            gameJsonData.games = games.ToArray();

            string gameJsonStringData = JsonSerializer.Serialize<steamGameJsonDataEntity>(gameJsonData);

            dataService.fileService.createFile(fileFullPath);
            dataService.fileService.writeFileText(fileFullPath, gameJsonStringData);
        }

        public void downloadCsv(List<SteamGameEntity> games)
        {
            test1 test1 = new test1()
            {
                languages = games.First().languages,
                controller = games.First().controllers
            };

            string result = csvService.serialize(test1);
        }
    }

    public class test1
    {
        public steamGameLanguage[] languages { get; set; }
        public steamGameControllers controller { get; set; }
    }
}
