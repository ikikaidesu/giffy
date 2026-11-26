using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.fileService
{
    public interface IFileService
    {
        bool isFileExist(string path);
        bool isFileExistInGifDir(string name);
        void createFile(string path);
        string moveFile(string filePath, string newPath);
    }
}
