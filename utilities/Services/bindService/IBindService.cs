using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace giffy.utilities.Services.bindService
{
    public interface IBindService
    {
        void updateBindsData(); 
        void initializeKeyBinds(Window window);
        void registerKey(string keyString);
        void disposeKey(string keyString);
        void onBindKeyPressed(Key key);
    }
}
