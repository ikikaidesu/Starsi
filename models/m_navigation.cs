using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;
using steamParser.entities;
using steamParser.utilities;
using steamParser.utilities.entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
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
        /// Метод установки данных в формате .json
        /// </summary>
        /// <param name="games"></param>
        public void downloadJson(List<SteamGameEntity> games)
        {
            // получаем полный путь файла
            string fileFullPath = getFullDownloadPath(".json");

            // проверяем его
            if (string.IsNullOrEmpty(fileFullPath) == false)
            {
                // создаем класс где игры в списке свойства дабы json выглядел красивее
                steamGameJsonDataEntity gameJsonData = new steamGameJsonDataEntity();
                gameJsonData.games = games.ToArray();

                // сериализуем все данные в строку json формата
                string gameJsonStringData = JsonSerializer.Serialize<steamGameJsonDataEntity>(gameJsonData);

                // создаем файлик
                dataService.fileService.createFile(fileFullPath);
                // записываем все данные
                dataService.fileService.writeFileText(fileFullPath, gameJsonStringData);
            }
        }

        /// <summary>
        /// Метод получения полного пути до файла который мы будем создавать.
        /// </summary>
        /// <param name="fileFormat">Расширение/формат файла</param>
        /// <returns></returns>
        private string getFullDownloadPath(string fileFormat)
        {
            string result = "";

            // открываем диалоговое окно
            var folderDialog = new CommonOpenFileDialog()
            {
                Title = "Выберите директорию",
                IsFolderPicker = true
            };

            // если юзер нажал выбрать/ок
            if (folderDialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                // получаем путь выбранный
                string dirPath = folderDialog.FileName;
                // создаем название файла
                string fileName = $"starsi data " + DateTime.Now.ToString("MM/dd/yyyy HH-mm-ss") + fileFormat;
                // комбинируем
                result = Path.Combine(dirPath, fileName);
            }

            return result;
        }

        /// <summary>
        /// Метод установки данных в формате .csv
        /// </summary>
        /// <param name="games"></param>
        public void downloadCsv(List<SteamGameEntity> games)
        {
            // получаем полный путь файла
            string fileFullPath = getFullDownloadPath(".csv");

            // проверяем его
            if (string.IsNullOrEmpty(fileFullPath) == false)
            {
                string gameСsvStringData = serializeStringToCsv(games);
                
                dataService.fileService.createFile(fileFullPath);
                dataService.fileService.writeFileText(fileFullPath, gameСsvStringData.ToString());
            }
        }


        /// <summary>
        /// Метод сериализации массива игр в csv формат данных.
        /// </summary>
        /// <param name="games">массив игр</param>
        /// <returns>Csv формат строки</returns>
        private string serializeStringToCsv(List<SteamGameEntity> games)
        {
            // результат для записи в файл
            StringBuilder gameСsvStringData = new StringBuilder();

            // свойства нашей игры
            PropertyInfo[] properties = typeof(SteamGameEntity).GetProperties()
                                                               .Where(ch => Attribute.IsDefined(ch, typeof(JsonIgnoreAttribute), true) == false).ToArray();

                // в начало файла записываем за что отвечает колонна
            foreach (var property in properties)
            {
                gameСsvStringData.Append(property.Name);
                gameСsvStringData.Append(';');
            }
            // переходим на новую строку 
            gameСsvStringData.AppendLine();

            // начинаем обход каждой игры
            foreach (var game in games)
            {
                // строка формата csv которая будет хранить все данные текущей игры
                string csvRow = "";

                // обходим свойства класса игры
                foreach (var property in properties)
                {
                    // получаем значение
                    object propertyVal = property.GetValue(game, null);

                    // строка в которой будет храниться csv строка свойства текущего
                    string value;

                    Type type = property.PropertyType;
                    // проверяем не массив ли
                    if (type.IsArray || (type.IsClass == true && type != typeof(string)))
                    {
                        // если массив, то в его данные записываем json формат данных
                        value = JsonSerializer.Serialize(propertyVal);
                    }
                    else
                    {
                        // если не массив, то просто записываем в виде строки
                        value = propertyVal?.ToString() ?? "";
                    }

                    csvRow += value + ";";
                }

                // удаляем последний не нужный ;
                if (csvRow.Length > 0)
                {
                    csvRow = csvRow.Remove(csvRow.Length - 1, 1);
                }

                gameСsvStringData.AppendLine(csvRow);
            }

            return gameСsvStringData.ToString();
        }
    }
}
