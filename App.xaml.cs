using giffy.utilities.Services.apiService;
using giffy.utilities.Services.bindService;
using giffy.utilities.Services.dataService;
using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using giffy.utilities.Services.localDbService;
using giffy.utilities.Services.serviceLocator;
using giffy.utilities.Services.showGifService;
using giffy.utilities.Services.startUpService;
using giffy.utilities.Services.trayService;
using giffy.utilities.Services.txtService;
using giffy.utilities.Services.ymlService;
using giffy.view.elements;
using giffy.viewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace giffy
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        // основное окно
        vm_navigation mainVM;
        Window mainWindow;

        // отображение гиф
        Window showGifWindow;
        vm_showGif showGifVM;
        protected override void OnStartup(StartupEventArgs e)
        {
            // при запуске
            base.OnStartup(e);
            try
            {
                // создаем окошко основное
                mainWindow = new MainWindow();
                // создаем окно и вм для отображения гиф
                showGifWindow = new showGifWindow();
                showGifVM = new vm_showGif();
                showGifWindow.DataContext = showGifVM;

                // запуск сервисов
                // сервис папок
                directoryService dirService = new directoryService();
                dirService.createIfNotExist();
                // сервис файлов
                fileService fileService = new fileService();
                // сервис текстовых файлов
                txtService txtService = new txtService(dirService, fileService);
                txtService.createIfNotExist();
                // сервис yaml файлов
                ymlService yamlService = new ymlService(dirService, fileService);
                yamlService.createIfNotExist();
                // сервис бд
                localDbService dbService = new localDbService(dirService, fileService);
                dbService.createDbIfNotExist();
                // сервис данных
                dataService dataService = new dataService(dbService);
                // сервис апи
                apiService apiService = new apiService();
                // сервис отслеживания нажатия биндов
                bindService bindService = new bindService(dataService);
                // сервис вывода гифок
                showGifService showGifService = new showGifService(showGifWindow, showGifVM);
                // сервис создания трея
                trayService trayService = new trayService(mainWindow);
                // сервис стартапа
                startUpService startUpService = new startUpService();

                // сервис локатор
                serviceLocator serviceLocator = new serviceLocator(dirService, fileService, txtService, yamlService, dbService, dataService, apiService, bindService, showGifService, trayService, startUpService);
                // апи сама себе ключ получает
                apiService.getApiKey();
                // бинд сервис регистрирует бинды для отслежки
                bindService.initializeKeyBinds(mainWindow);
                // трей сервис создает иконку в трее
                trayService.initializeData();

                // наконец само окно настраиваем и показываем
                mainVM = new vm_navigation();
                mainWindow.DataContext = mainVM;
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при запуске приложения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }
    }
}
