using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using giffy.utilities.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LocalDb = giffy.utilities.Services.localDbService.localDbService;
using FileServ = giffy.utilities.Services.fileService.fileService;
using dirService = giffy.utilities.Services.directoryService.directoryService;
using giffy.utilities.Services.localDbService;

namespace giffy.utilities.Services.serviceLocator
{
    public class serviceLocator
    {
        public dirService directoryService { get; private set; }
        public FileServ fileService { get; private set; }
        public LocalDb dbService { get; private set; }
        public static serviceLocator instance { get; private set; }
        public serviceLocator(dirService dirService, FileServ fileService, LocalDb localDbService)
        {
            directoryService = dirService;
            this.fileService = fileService;
            dbService = localDbService;
            instance = this;
        }
    }
}
