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
        public void createFile(string path)
        {
            FileStream fs = File.Create(path);
        }

        public string moveFile(string filePath, string newDirectoryPath)
        {
            string result = null;
            if (isFileExist(filePath) == true)
            {
                string fileName = Path.GetFileName(filePath);
                string fullPath = Path.Combine(newDirectoryPath, fileName);
                File.Copy(filePath, fullPath);
                result = fullPath;
            }

            return result;
        }
    }
}
