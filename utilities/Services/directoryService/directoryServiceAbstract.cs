using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.directoryService
{
    /// <summary>
    /// Сервис для работы с директориями
    /// </summary>
    public abstract class directoryServiceAbstract : IDirectoryService
    {

        // Основная директория для хранения данных
        private string mainDirectory = Path.Combine(
                                         Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                         "ikikaidesu",
                                         "giffy");

        // директория для хранения гифок
        private string gifsDirectory = Path.Combine(
                                 Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                 "ikikaidesu",
                                 "giffy",
                                 "gifs");

        // директория быстрого запуска
        private string startUpDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                                                       @"Microsoft\Windows\Start Menu\Programs\Startup");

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
        /// Метод создающий основную директорию
        /// </summary>
        public void createProjectDirectory()
        {
            Directory.CreateDirectory(mainDirectory);
        }

        /// <summary>
        /// Метод создающий директорию для хранения гифок
        /// </summary>
        public void createGifsDirectory()
        {
            Directory.CreateDirectory(gifsDirectory);
        }

        /// <summary>
        /// Метод получения основной директории
        /// </summary>
        /// <returns>Путь к основной директории</returns>
        public string getProjectDirectory() =>   mainDirectory;

        /// <summary>
        /// Метод получения директории с гифками
        /// </summary>
        /// <returns>Путь директории с гифками</returns>
        public string getGifsDirectory() => gifsDirectory;

        /// <summary>
        /// Метод получения директории быстрого запуска
        /// </summary>
        /// <returns>Путь к директории быстрого запуска</returns>
        public string getStartUpDirectory() => startUpDirectory;

        /// <summary>
        /// Метод создания основных директорий программы в случае если их нет
        /// </summary>
        public void createIfNotExist()
        {
            if (isDirectoryExist(mainDirectory) == false)
            {
                createProjectDirectory();
                createGifsDirectory();
            }
        }

        /// <summary>
        /// Метод получения директории файла по полному пути файла
        /// </summary>
        /// <param name="path">полный путь файла</param>
        /// <returns>директория в которой находится файл</returns>
        public string getDirPathByPath(string path)
        {
            return Path.GetDirectoryName(path);
        }
    }
}
