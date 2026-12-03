using giffy.utilities.entities;
using giffy.utilities.Services.directoryService;
using giffy.utilities.Services.fileService;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.utilities.Services.localDbService
{
    /// <summary>
    /// Сервис для взаимодействия с таблицой gifs из базы данных
    /// </summary>
    public class dbDataGifService : localDbAbstractService, IDbDataService
    {
        public static dbDataGifService instance { get; private set; }

        public dbDataGifService(IDirectoryService dirService, IFileService fileService) : base(dirService, fileService)
        {
            instance = this;
        }

        /// <summary>
        /// Метод получения всех данных из таблицы
        /// </summary>
        /// <returns>Список гифок</returns>
        public List<e_IDbEntity> GetAllData() 
        {
            List<e_IDbEntity> result = new List<e_IDbEntity>();

            string sqlGif = $@"SELECT id,path,name,bind,createDate,posX,posY,sizeX,sizeY FROM gifs";
            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGif, connection))
                {
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            e_gif gif = MapGif(reader);

                            result.Add(gif);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Метод получения данных с таким айди
        /// </summary>
        /// <param name="id">Айди сущности которую нужно получить</param>
        /// <returns>Сущность с таким айди</returns>
        public e_IDbEntity getDataById(int id)
        {
            e_gif result = new e_gif();
            string sqlGif = $@"SELECT id,path,name,bind,createDate,posX,posY,sizeX,sizeY FROM gifs where id = @id";
            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGif, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MapGif(reader);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Метод заполнения данных гифки из бд
        /// </summary>
        /// <param name="reader">Полученные данные из бд в виде потока чтения</param>
        /// <returns>Гифка с заполненными данными</returns>
        private e_gif MapGif(SqliteDataReader reader)
        {
            e_gif result;

            Vector pos = new Vector()
            {
                X = reader.GetInt32(reader.GetOrdinal("posX")),
                Y = reader.GetInt32(reader.GetOrdinal("posY"))
            };
            Vector size = new Vector()
            {
                X = reader.GetInt32(reader.GetOrdinal("sizeX")),
                Y = reader.GetInt32(reader.GetOrdinal("sizeY"))
            };

            result = new e_gif
            {
                id = reader.GetInt32(reader.GetOrdinal("id")),
                path = reader.GetString(reader.GetOrdinal("path")),
                name = reader.GetString(reader.GetOrdinal("name")),
                bind = reader.GetString(reader.GetOrdinal("bind")),
                createDate = reader.GetDateTime(reader.GetOrdinal("createDate")),
                pos = pos,
                size = size
            };

            return result;
        }


        /// <summary>
        /// Метод добавления данных в таблицу
        /// </summary>
        /// <param name="data">Новая гифка</param>
        /// <returns>Айди новой гифки для присваивания</returns>
        public int AddData(e_IDbEntity data)
        {
            int result = -1;
            e_gif gifData = data as e_gif;
            string sqlGif = $@"INSERT INTO gifs (path,name,bind,createDate,posX,posY,sizeX,sizeY)
                                VALUES 
                                (
                                @path,
                                @name,
                                @bind,
                                @createDate,
                                @posX,
                                @posY,
                                @sizeX,
                                @sizeY
                                )
                                RETURNING id";

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGif, connection))
                {
                    command.Parameters.AddWithValue("@path", gifData.path);
                    command.Parameters.AddWithValue("@name", gifData.name);
                    command.Parameters.AddWithValue("@bind", gifData.bind);
                    command.Parameters.AddWithValue("@createDate", gifData.createDate);
                    command.Parameters.AddWithValue("@posX", gifData.pos.X);
                    command.Parameters.AddWithValue("@posY", gifData.pos.Y);
                    command.Parameters.AddWithValue("@sizeX", gifData.size.X);
                    command.Parameters.AddWithValue("@sizeY", gifData.size.Y);

                    result = Convert.ToInt32(command.ExecuteScalar());
                }
            }

            return result;
        }


        /// <summary>
        /// Метод удаления данных из таблицы по айди
        /// </summary>
        /// <param name="id">Айди сущности которую нужно удалить</param>
        public void DeleteDataById(int id)
        {
            string sqlGif = $@"DELETE FROM gifs WHERE id = @id";

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGif, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Метод обновления данных в таблице 
        /// </summary>
        /// <param name="newData">Сущность с уже обновленными данными</param>
        public void UpdateData(e_IDbEntity newData) 
        {
            e_gif gifData = newData as e_gif;
            string sqlGif = $@"UPDATE gifs SET 
                                path = @path,
                                name = @name,
                                bind = @bind,
                                createDate = @createDate,
                                posX = @posX,
                                posY = @posY,
                                sizeX = @sizeX,
                                sizeY = @sizeY
                              WHERE id = @id";
            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sqlGif, connection))
                {
                    command.Parameters.AddWithValue("@path", gifData.path);
                    command.Parameters.AddWithValue("@name", gifData.name);
                    command.Parameters.AddWithValue("@bind", gifData.bind);
                    command.Parameters.AddWithValue("@createDate", gifData.createDate);
                    command.Parameters.AddWithValue("@posX", gifData.pos.X);
                    command.Parameters.AddWithValue("@posY", gifData.pos.Y);
                    command.Parameters.AddWithValue("@sizeX", gifData.size.X);
                    command.Parameters.AddWithValue("@sizeY", gifData.size.Y);
                    command.Parameters.AddWithValue("@id", gifData.id);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
