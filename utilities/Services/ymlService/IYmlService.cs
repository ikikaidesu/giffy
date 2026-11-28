using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.ymlService
{
    public interface IYmlService
    {
        bool checkIfFileExists();
        void createFile();
        void setDefaultDataFile();
        void createIfNotExist();
        e_settings getSettings();
        void setSettings(e_settings newSettings);
    }
}
