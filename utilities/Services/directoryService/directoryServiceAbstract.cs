using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.directoryService
{
    public abstract class directoryServiceAbstract : IDirectoryService
    {
        private string mainDirectory = Path.Combine(
                                         Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                         "ikikaidesu",
                                         "giffy");
        public bool isDirectoryExist(string path)
        {
            return Directory.Exists(path);
        }

        public void createProjectDirectory()
        {
            Directory.CreateDirectory(mainDirectory);
        }

        public string getProjectDirectory()
        {
            return mainDirectory;
        }

        public void createIfNotExist()
        {
            if (isDirectoryExist(mainDirectory) == false)
            {
                createProjectDirectory();
            }
        }
    }
}
