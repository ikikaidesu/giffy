using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using dataServ = giffy.utilities.Services.dataService.dataService;

namespace giffy.utilities.Services.bindService
{
    public class bindService : bindServiceAbstract
    {
        public bindService(dataServ dataService, Window window) : base(dataService, window)
        {

        }
    }
}
