using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace steamParser.utilities.dirService
{
    /// <summary>
    /// Сервис для работы с директориями.
    /// </summary>
    public class dirService
    {
        /// <summary>
        /// Метод определяющий существует ли директория
        /// </summary>
        /// <param name="path">путь к директории</param>
        /// <returns></returns>
        public bool isDirectoryExist(string path)
        {
            return Directory.Exists(path);
        }

        /// <summary>
        /// Метод создающий директории
        /// </summary>
        public void createDirectory(string path)
        {
            if (isDirectoryExist(path) == false)
            {
                Directory.CreateDirectory(path);
            }
        }

        /// <summary>
        /// Метод удаления директории
        /// </summary>
        /// <param name="path">Путь директории для удаления</param>
        public void deleteDirectory(string path)
        {
            if (isDirectoryExist(path) == true)
            {
                Directory.Delete(path, true);
            }
        }

        /// <summary>
        /// Метод получения путей всех файлов внутри директории
        /// </summary>
        /// <param name="path">путь директории из которой нужно получить все директории</param>
        /// <returns></returns>
        public string[] getAllDirPathsInDir(string path)
        {
            List<string> result = new List<string>();

            foreach (var dirPath in Directory.GetDirectories(path))
            {
                result.Add(dirPath);
            }

            return result.ToArray();
        }
    }
}
