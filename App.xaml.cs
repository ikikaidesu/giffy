using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using giffy.utilities.Services.localDbService;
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
            IFileService fileService = new fileService();
            // сервис бд
            ILocalDbService dbSerice = new localDbService(dirService, fileService);
            dbSerice.createDbIfNotExist();

            mainVM = new vm_navigation();
            new MainWindow() { DataContext = mainVM }.Show();
        }
    }
}
