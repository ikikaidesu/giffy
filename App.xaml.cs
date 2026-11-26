using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using giffy.utilities.Services.localDbService;
using giffy.utilities.Services.serviceLocator;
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
        vm_navigation mainVM;
        protected override void OnStartup(StartupEventArgs e)
        {
            // при запуске
            base.OnStartup(e);

            // запуск сервисов
            // сервис папок
            directoryService dirService = new directoryService();
            dirService.createIfNotExist();
            // сервис файлов
            fileService fileService = new fileService();
            // сервис бд
            localDbService dbService = new localDbService(dirService, fileService);
            dbService.createDbIfNotExist();


            // сервис локатор
            serviceLocator serviceLocator = new serviceLocator(dirService, fileService, dbService);

            mainVM = new vm_navigation();
            new MainWindow() { DataContext = mainVM }.Show();
        }
    }
}
