using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dbServ = giffy.utilities.Services.localDbService.localDbService;

namespace giffy.utilities.Services.dataService
{
    public class dataService : dataServiceAbstract
    {
        public dataService(dbServ dbService) : base(dbService)
        {

        }
    }
}
