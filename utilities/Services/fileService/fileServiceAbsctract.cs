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
    }
}
