using System;
using System.Collections.Generic;
using System.IO;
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
        Task<string> createFile(Stream file, string filePath, string name);
        string moveFile(string filePath, string newPath);
        string readAllFileText(string path);
        void writeFileText(string path, string text);
        void deleteFile(string path);
        void createShortCut(string dir, string fileName);
    }
}
