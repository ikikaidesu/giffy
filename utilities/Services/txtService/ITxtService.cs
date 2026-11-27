using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.txtService
{
    public interface ITxtService
    {
        bool checkIfFileExists();
        void createFile();
        void createIfNotExist();
        string getFileContent();
    }
}
