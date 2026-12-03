using giffy.utilities.Services.directoryService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Resources;
using dirService = giffy.utilities.Services.directoryService.directoryService;
using fileServ = giffy.utilities.Services.fileService.fileService;

namespace giffy.utilities.Services.txtService
{
    /// <summary>
    /// Сервис для взаимодействия с файлами типа .txt
    /// </summary>
    public abstract class txtServiceAbstract : ITxtService
    {
        private dirService dirService;
        private fileServ fileService;
        private string FileName = "apiKey.txt";
        private string fulllPathFile;
        public txtServiceAbstract(dirService dirService, fileServ fileService)
        {
            this.dirService = dirService;
            this.fileService = fileService;
            string projectDir = dirService.getProjectDirectory();
            fulllPathFile = Path.Combine(projectDir, FileName);
        }

        /// <summary>
        /// Метод проверки существует ли файл
        /// </summary>
        /// <returns></returns>
        public bool checkIfFileExists()
        {
            return fileService.isFileExist(fulllPathFile);
        }

        /// <summary>
        /// Метод создания файла apiKey.txt
        /// </summary>
        public void createFile()
        {
            fileService.createFile(fulllPathFile);
        }

        /// <summary>
        /// Метод создания файла apiKey.txt если его нет
        /// </summary>
        public void createIfNotExist()
        {
            if (checkIfFileExists() == false)
            {
                createFile();
            }
        }

        /// <summary>
        /// Метод получения данных из файла apiKey.txt
        /// </summary>
        /// <returns></returns>
        public string getFileContent()
        {
            string result = "";

            if (checkIfFileExists())
            {
                using (StreamReader reader = new StreamReader(fulllPathFile, Encoding.UTF8))
                {
                    result = reader.ReadToEnd();
                }
            }
            return result;
        }
    }
}
