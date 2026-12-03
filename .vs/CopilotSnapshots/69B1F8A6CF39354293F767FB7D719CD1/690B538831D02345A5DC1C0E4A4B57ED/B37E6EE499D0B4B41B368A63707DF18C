using giffy.utilities.Services.directoryService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.fileService
{

    /// <summary>
    /// Сервис для основной работы с файлами
    /// </summary>
    public abstract class fileServiceAbsctract : IFileService
    {

        public fileServiceAbsctract()
        {
            
        }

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
        /// Метод определяющий существует ли файл в директории гифок
        /// </summary>
        /// <param name="name">полный путь файла</param>
        /// <returns>булево означающее существует или нет такой файл</returns>
        public bool isFileExistInGifDir(string name)
        {
            string gifDir = serviceLocator.serviceLocator.instance.directoryService.getGifsDirectory();
            string fullGifPath = Path.Combine(gifDir, name);
            return isFileExist(fullGifPath);
        }

        /// <summary>
        /// Метод создания файла
        /// </summary>
        /// <param name="path">полный путь создаваемого файла</param>
        public void createFile(string path)
        {
            using (FileStream fs = File.Create(path))
            {

            }
        }

        /// <summary>
        /// Метод передвижения файла через его копию в новую директорию.
        /// </summary>
        /// <param name="filePath">Полный путь файла для передвижения</param>
        /// <param name="newDirectoryPath">Новая директория файла</param>
        /// <returns>Новый полный путь файла</returns>
        public string moveFile(string filePath, string newDirectoryPath)
        {
            string result = null;
            if (isFileExist(filePath) == true)
            {
                string fileName = Path.GetFileName(filePath);
                string fullPath = Path.Combine(newDirectoryPath, fileName);
                if (isFileExist(fullPath) == false)
                {
                    File.Copy(filePath, fullPath);
                }
                result = fullPath;
            }

            return result;
        }

        /// <summary>
        /// Асихнронный метод копирования файла в указанную директорию с указанным именем
        /// </summary>
        /// <param name="file">Поток файла для копирования</param>
        /// <param name="filePath">Новая директория</param>
        /// <param name="name">Название с расширением</param>
        /// <returns></returns>
        public async Task<string> createFile(Stream file, string filePath, string name)
        {
            string result = "";
            string fullPath = Path.Combine(filePath, name);

            if (isFileExist(fullPath) == false)
            {
                using (FileStream fileStream = new FileStream(fullPath,FileMode.Create,FileAccess.Write,FileShare.None,bufferSize: 81920,useAsync: true))
                {
                    await file.CopyToAsync(fileStream);
                }
                result = fullPath;
            }

            return result;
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

        /// <summary>
        /// Метод удаления файла
        /// </summary>
        /// <param name="path">Полный путь к файлу</param>
        public void deleteFile(string path)
        {
            if (isFileExist(path) == true)
            {
                File.Delete(path);
            }
        }

        /// <summary>
        ///  Метод создания ярлыка в указанной директиве
        /// </summary>
        /// <param name="dir">Директива</param>
        /// <param name="fileName">Название файла без расширения</param>
        public void createShortCut(string dir, string fileName)
        {
            using (StreamWriter writer = new StreamWriter(dir + "\\" + fileName + ".url"))
            {
                string app = System.Reflection.Assembly.GetExecutingAssembly().Location;
                writer.WriteLine("[InternetShortcut]");
                writer.WriteLine("URL=file:///" + app);
                writer.WriteLine("IconIndex=0");
                string icon = app.Replace('\\', '/');
                writer.WriteLine("IconFile=" + icon);
            }
        }
    }
}
