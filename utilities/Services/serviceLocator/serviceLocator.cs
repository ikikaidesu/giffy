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
using txtServ = giffy.utilities.Services.txtService.txtService;
using ymlServ = giffy.utilities.Services.ymlService.ymlService;
using apiServ = giffy.utilities.Services.apiService.apiService;
using giffy.utilities.Services.localDbService;
using giffy.utilities.Services.apiService;

namespace giffy.utilities.Services.serviceLocator
{
    public class serviceLocator
    {
        public dirService directoryService { get; private set; }
        public FileServ fileService { get; private set; }
        public txtServ txtService { get; private set; }
        public ymlServ yamlService { get; private set; }
        public LocalDb dbService { get; private set; }
        public apiServ apiService { get; private set; }
        public static serviceLocator instance { get; private set; }
        public serviceLocator(dirService dirService, FileServ fileService, txtServ txtService, ymlServ yamlService, LocalDb localDbService, apiServ apiService)
        {
            directoryService = dirService;
            this.fileService = fileService;
            this.txtService = txtService;
            this.yamlService = yamlService;
            dbService = localDbService;
            this.apiService = apiService;
            instance = this;
        }
    }
}
