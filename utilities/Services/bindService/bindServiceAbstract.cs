using giffy.utilities.Services.dataService;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using dataServ = giffy.utilities.Services.dataService.dataService;

namespace giffy.utilities.Services.bindService
{
    public abstract class bindServiceAbstract : IBindService
    {
        private List<string> bindStrings;
        private HotKey hk;
        private dataServ dataService;

        public bindServiceAbstract(dataServ dataService, Window window)
        {
            this.dataService = dataService;
            updateBindsData();
            initializeKeyBinds(window);
        }

        public void initializeKeyBinds(Window window)
        {
            hk = new HotKey(window);
            hk.HotKeyPressed += onBindKeyPressed;
            foreach (var i in bindStrings)
            {
                registerKey(i);
            }

        }
        public void updateBindsData()
        {
            bindStrings = dataService.getBinds();
        }
        public void registerKey(string keyString)
        {
            Enum.TryParse(keyString, true, out Key key);
            hk.Register(key);
        }
        public void disposeKey(string keyString)
        {
            hk.DisposeBind(keyString);
        }
        public void onBindKeyPressed(Key key)
        {
            MessageBox.Show(key.ToString());
        }
    }
}
