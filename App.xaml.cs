using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using giffy.utilities.Services.txtService;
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
using giffy.utilities.Services.apiService;
using giffy.utilities.Services.ymlService;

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
            // сервис текстовых файлов
            txtService txtService = new txtService(dirService, fileService);
            txtService.createIfNotExist();
            // сервис yaml файлов
            ymlService yamlService = new ymlService(dirService, fileService);
            yamlService.createIfNotExist();
            // сервис бд
            localDbService dbService = new localDbService(dirService, fileService);
            dbService.createDbIfNotExist();
            // сервис апи
            apiService apiService = new apiService();


            // сервис локатор
            serviceLocator serviceLocator = new serviceLocator(dirService, fileService, txtService, yamlService, dbService, apiService);
            // апи сама себе ключ получает
            apiService.getApiKey();

            mainVM = new vm_navigation();
            new MainWindow() { DataContext = mainVM }.Show();
        }
    }
}
