using giffy.utilities.Services.txtService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dirService = giffy.utilities.Services.directoryService.directoryService;
using fileServ = giffy.utilities.Services.fileService.fileService;

namespace giffy.utilities.Services.txtService
{
    public class txtService : txtServiceAbstract
    {
        public txtService(dirService dirService, fileServ fileService) : base(dirService, fileService)
        {

        }
    }
}
