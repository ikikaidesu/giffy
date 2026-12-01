using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace giffy.utilities.Services.trayService
{
    public abstract class trayServiceAbstract : ITrayService
    {
        private NotifyIcon _notifyIcon;
        private ContextMenuStrip _contextMenu;
        private Window _mainWindow;

        public trayServiceAbstract(Window window)
        { 
            _mainWindow = window;
        }

        public void initializeData()
        {
            // создаем контекстное меню в трее
            _contextMenu = new System.Windows.Forms.ContextMenuStrip();
            // добавляем кнопки туда и прописываем что они делают при нажатии
            _contextMenu.Items.Add("Открыть", null, (_, a) => openWindow());
            _contextMenu.Items.Add("Выход", null, (_, a) => closeProgram());

            _notifyIcon = new System.Windows.Forms.NotifyIcon
            {
                Icon = new Icon("resources/logo.ico"),
                Text = "Giffy",
                Visible = true,
                ContextMenuStrip = _contextMenu
            };

            _notifyIcon.DoubleClick += (_, a) => openWindow();
        }

        public void openWindow()
        {
            _mainWindow.Show();
            _mainWindow.WindowState = WindowState.Normal;
            _mainWindow.Activate();
        }
        public void hideWindow()
        {
            _mainWindow.Hide();
            _mainWindow.WindowState = WindowState.Minimized;
        }
        public void closeProgram()
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _contextMenu.Dispose();
            System.Windows.Application.Current.Shutdown();
        }
    }
}
