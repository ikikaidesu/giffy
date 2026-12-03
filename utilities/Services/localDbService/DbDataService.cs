using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.localDbService
{
    /// <summary>
    /// Сервис для взаимодействия со всеми сервисами отвечающими за какую-то из таблиц баз данных
    /// </summary>
    public class DbDataService
    {
        private IDirectoryService _dirService;
        private IFileService _fileService;
        public IDbDataService gifService { get; private set; }

        public DbDataService(IDirectoryService dirService, IFileService fileService)
        {
            _dirService = dirService;
            _fileService = fileService;

            gifService = new dbDataGifService(_dirService, _fileService);
        }

    }
}
