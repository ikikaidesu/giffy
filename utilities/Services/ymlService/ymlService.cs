using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dirServ = giffy.utilities.Services.directoryService.directoryService;
using fileServ = giffy.utilities.Services.fileService.fileService;

namespace giffy.utilities.Services.ymlService
{
    public class ymlService : ymlServiceAbstract
    {
        public ymlService(dirServ dirService, fileServ fileService) : base(dirService, fileService)
        {

        }
    }
}
