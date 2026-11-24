using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.localDbService
{
    public interface ILocalDbService
    {
        bool isDbExist();
        void createDb();
        void createTables();
        void createDbIfNotExist();
    }
}
