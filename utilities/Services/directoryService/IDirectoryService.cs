using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.directoryService
{
    public interface IDirectoryService
    {
        bool isDirectoryExist(string path);
        void createProjectDirectory();
        string getProjectDirectory();
        void createIfNotExist();
    }
}
