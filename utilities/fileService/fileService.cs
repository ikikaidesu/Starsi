using MS.WindowsAPICodePack.Internal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.utilities.fileService
{
    public class fileService
    {
        /// <summary>
        /// Метод определяющий существует ли файл по указанному пути
        /// </summary>
        /// <param name="path">полный путь файла</param>
        /// <returns>булево означающее существует или нет такой файл</returns>
        public bool isFileExist(string path)
        {
            return File.Exists(path);
        }

        /// <summary>
        /// Метод создания файла
        /// </summary>
        /// <param name="path">полный путь создаваемого файла</param>
        public void createFile(string path)
        {
            if (isFileExist(path) == false)
            {
                using (FileStream fs = File.Create(path))
                {

                }
            }
        }

        public async Task createFile(Stream file, string path)
        {
            if (isFileExist(path) == false)
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 81920, useAsync: true))
                {
                    await file.CopyToAsync(fileStream);
                }
            }
        }

        /// <summary>
        /// Метод читки всего файла
        /// </summary>
        /// <param name="path">Полный путь к файлу</param>
        /// <returns>Весь текст</returns>
        public string readAllFileText(string path)
        {
            return File.ReadAllText(path);
        }

        /// <summary>
        /// Метод записи текста в файл. Старый текст стирается
        /// </summary>
        /// <param name="path">Полный путь к файлу</param>
        /// <param name="text">Новый текст</param>
        public void writeFileText(string path, string text)
        {
            File.WriteAllText(path, text);
        }
    }
}
