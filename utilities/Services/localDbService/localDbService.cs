using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.localDbService
{
    public class localDbService : localDbAbstractService
    {
        public DbDataService dataService { get; private set; }
        public static localDbService instance { get; private set; }
        public localDbService(IDirectoryService dirService, IFileService fileService)  : base(dirService, fileService)
        {
            dataService = new DbDataService(dirService, fileService);
            instance = this;
        }
    }
}
