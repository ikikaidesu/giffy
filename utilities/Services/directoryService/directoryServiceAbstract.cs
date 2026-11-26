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
        private string gifsDirectory = Path.Combine(
                                 Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                 "ikikaidesu",
                                 "giffy",
                                 "gifs");
        public bool isDirectoryExist(string path)
        {
            return Directory.Exists(path);
        }

        public void createProjectDirectory()
        {
            Directory.CreateDirectory(mainDirectory);
        }

        public void createGifsDirectory()
        {
            Directory.CreateDirectory(gifsDirectory);
        }

        public string getProjectDirectory()
        {
            return mainDirectory;
        }

        public string getGifsDirectory()
        {
            return gifsDirectory;
        }

        public void createIfNotExist()
        {
            if (isDirectoryExist(mainDirectory) == false)
            {
                createProjectDirectory();
                createGifsDirectory();
            }
        }

        public string getDirPathByPath(string path)
        {
            return Path.GetDirectoryName(path);
        }
    }
}
