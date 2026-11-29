using giffy.utilities.Services.directoryService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.fileService
{
    public abstract class fileServiceAbsctract : IFileService
    {

        public fileServiceAbsctract()
        {
            
        }

        public bool isFileExist(string path)
        {
            return File.Exists(path);
        }

        public bool isFileExistInGifDir(string name)
        {
            string gifDir = serviceLocator.serviceLocator.instance.directoryService.getGifsDirectory();
            string fullGifPath = Path.Combine(gifDir, name);
            return isFileExist(fullGifPath);
        }


        public void createFile(string path)
        {
            using (FileStream fs = File.Create(path))
            {

            }
        }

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

        public string readAllFileText(string path)
        {
            return File.ReadAllText(path);
        }
        public void writeFileText(string path, string text)
        {
            File.WriteAllText(path, text);
        }

        public void deleteFile(string path)
        {
            if (isFileExist(path) == true)
            {
                File.Delete(path);
            }
        }
    }
}
