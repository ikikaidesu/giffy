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
using dataServ = giffy.utilities.Services.dataService.dataService;
using bindServ = giffy.utilities.Services.bindService.bindService;
using showGifServ = giffy.utilities.Services.showGifService.showGifService;
using trayServ = giffy.utilities.Services.trayService.trayService;
using startUpServ = giffy.utilities.Services.startUpService.startUpService;

using giffy.utilities.Services.localDbService;
using giffy.utilities.Services.apiService;

namespace giffy.utilities.Services.serviceLocator
{
    /// <summary>
    /// Сервис реализующий частично синглтон для удобного обращения к любому из сервисов в любой точке проекта
    /// </summary>
    public class serviceLocator
    {
        public dirService directoryService { get; private set; }
        public FileServ fileService { get; private set; }
        public txtServ txtService { get; private set; }
        public ymlServ yamlService { get; private set; }
        public LocalDb dbService { get; private set; }
        public dataServ dataService { get; private set; } 
        public apiServ apiService { get; private set; }
        public bindServ bindService { get; private set; }
        public showGifServ showGifService { get; private set; }
        public trayServ trayService { get; private set; }
        public startUpServ startUpService { get; private set; }
        public static serviceLocator instance { get; private set; }
        public serviceLocator(dirService dirService, FileServ fileService, txtServ txtService, ymlServ yamlService, LocalDb dbService, 
                              dataServ dataService, apiServ apiService, bindServ bindService, showGifServ showGifService,
                              trayServ trayService, startUpServ startUpService)
        {
            directoryService = dirService;
            this.fileService = fileService;
            this.txtService = txtService;
            this.yamlService = yamlService;
            this.dbService = dbService;
            this.dataService = dataService;
            this.apiService = apiService;
            this.bindService = bindService;
            this.showGifService = showGifService;
            this.trayService = trayService;
            this.startUpService = startUpService;
            instance = this;
        }
    }
}
