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
    /// <summary>
    /// Сервис создания приложения в трее
    /// </summary>
    public abstract class trayServiceAbstract : ITrayService
    {

        private NotifyIcon _notifyIcon;
        private ContextMenuStrip _contextMenu;
        private Window _mainWindow;

        public trayServiceAbstract(Window window)
        {
            _mainWindow = window;
        }

        /// <summary>
        /// Метод инициализации данных.
        /// </summary>
        public void initializeData()
        {
            // создаем контекстное меню в трее
            _contextMenu = new System.Windows.Forms.ContextMenuStrip();
            // добавляем кнопки туда и прописываем что они делают при нажатии
            _contextMenu.Items.Add("Открыть", null, (_, a) => openWindow());
            _contextMenu.Items.Add("Выход", null, (_, a) => closeProgram());

            // заполняем данные нашего приложения в трее
            if (_notifyIcon == null)
            {
                _notifyIcon = new NotifyIcon();
                _notifyIcon.Icon = new Icon("resources/logo.ico");
                _notifyIcon.Visible = true;
                _notifyIcon.Text = "Giffy";
                _notifyIcon.ContextMenuStrip = _contextMenu;
            }

            _notifyIcon.DoubleClick += (_, a) => openWindow();
        }

        /// <summary>
        /// Метод открытия окна из трея
        /// </summary>
        public void openWindow()
        {
            _mainWindow.Show();
            _mainWindow.WindowState = WindowState.Normal;
            _mainWindow.Activate();
        }

        /// <summary>
        /// Метод закрытия окна
        /// </summary>
        public void hideWindow()
        {
            _mainWindow.Hide();
            _mainWindow.WindowState = WindowState.Minimized;
        }

        /// <summary>
        /// Метод завершения работы программы
        /// </summary>
        public void closeProgram()
        {
            hideTrayIcon();
            _contextMenu.Dispose();
            System.Windows.Application.Current.Shutdown();
        }

        public void hideTrayIcon()
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _notifyIcon = null;
        }
    }
}
