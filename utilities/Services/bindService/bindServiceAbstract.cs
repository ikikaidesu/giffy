using giffy.utilities.entities;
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
    /// <summary>
    /// Сервис для создания действующих биндов и отслеживания их нажатий.
    /// </summary>
    public abstract class bindServiceAbstract : IBindService
    {
        private List<string> bindStrings;
        private HotKey hk;
        private dataServ dataService;

        public bindServiceAbstract(dataServ dataService)
        {
            this.dataService = dataService;
            updateBindsData();
        }

        /// <summary>
        /// Метод создания хоткеев для отслеживания.
        /// Саму регистрацию смотреть нужно в классе <see cref="HotKey"/>
        /// </summary>
        /// <param name="window"></param>
        public void initializeKeyBinds(Window window)
        {
            hk = new HotKey(window);
            hk.HotKeyPressed += onBindKeyPressed;
            foreach (var i in bindStrings)
            {
                registerKey(i);
            }

        }

        /// <summary>
        /// Метод получения всех биндов из бд
        /// </summary>
        public void updateBindsData()
        {
            bindStrings = dataService.getBinds();
        }

        /// <summary>
        /// Метод регистрации бинда
        /// </summary>
        /// <param name="keyString"></param>
        public void registerKey(string keyString)
        {
            Enum.TryParse(keyString, true, out Key key);
            hk.Register(key);
        }

        /// <summary>
        /// Метод удаления бинда
        /// </summary>
        /// <param name="keyString"></param>
        public void disposeKey(string keyString)
        {
            hk.DisposeBind(keyString);
        }

        /// <summary>
        /// Метод который вызывается при нажатии на бинд.
        /// Тут получается гиф и передается в сервис вывода гиф на экран
        /// </summary>
        /// <param name="key"></param>
        public void onBindKeyPressed(Key key)
        {
            string bind = key.ToString();
            e_gif gif = serviceLocator.serviceLocator.instance.dataService.getGifByBind(bind);
            serviceLocator.serviceLocator.instance.showGifService.prepareDataBeforeShow(gif);
        }
    }
}
