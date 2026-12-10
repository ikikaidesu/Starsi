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
        public void createGifsDirectory(string path)
        {
            if (isDirectoryExist(path) == false)
            {
                Directory.CreateDirectory(path);
            }
        }
    }
}
