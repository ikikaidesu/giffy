using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.localDbService
{
    /// <summary>
    /// Сервис для взаимодействия с файлом базы данных программы
    /// </summary>
    public abstract class localDbAbstractService : ILocalDbService
    {
        protected string _dbPath;
        protected string _dbFileName = "db.sqlite";
        protected string _connectionString;

        private IDirectoryService _dirService;
        private IFileService _fileService;


        public localDbAbstractService(IDirectoryService dirService, IFileService fileService)
        {
            _dirService = dirService;
            _fileService = fileService;
            _dbPath = Path.Combine(dirService.getProjectDirectory(), _dbFileName);
            _connectionString = $"Data Source={_dbPath};Foreign Keys=True";
        }

        /// <summary>
        /// Метод проверки существует ли база данных
        /// </summary>
        /// <returns></returns>
        public bool isDbExist()
        {
            return _fileService.isFileExist(_dbPath);
        }

        /// <summary>
        /// Метод создания файла базы данных
        /// </summary>
        public void createDb()
        {
            // создания файла бдшки
            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

            }
        }

        /// <summary>
        ///  Метод создания таблиц базы данных в файле
        /// </summary>
        public void createTables()
        {
            string sqlGifs = @"CREATE TABLE IF NOT EXISTS gifs (
                                id INTEGER PRIMARY KEY AUTOINCREMENT,
                                path TEXT NOT NULL,
                                name TEXT NOT NULL,
                                bind TEXT NOT NULL,
                                createDate DATE NOT NULL,
                                posX INTEGER NOT NULL,
                                posY INTEGER NOT NULL,
                                sizeX INTEGER NOT NULL,
                                sizeY INTEGER NOT NULL);";

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using(SqliteCommand command = new SqliteCommand(sqlGifs, connection))
                {
                    command.ExecuteNonQuery();
                }
            }

        }

        /// <summary>
        /// Метод создания и заполнения базы данных если ее нет
        /// </summary>
        public void createDbIfNotExist()
        {
            if (isDbExist() == false)
            {
                createDb();
                createTables();
            }
        }
    }
}
