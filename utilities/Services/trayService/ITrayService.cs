using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.trayService
{
    public interface ITrayService
    {
        void initializeData();
        void openWindow();
        void hideWindow();
        void closeProgram();
    }
}
