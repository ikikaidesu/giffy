using giffy.utilities.entities;
using giffy.utilities.Services.localDbService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using dbServ = giffy.utilities.Services.localDbService.localDbService;

namespace giffy.utilities.Services.dataService
{
    /// <summary>
    /// Сервис для централизованного хранения общих данных которые нужны в разных местах программы
    /// </summary>
    public abstract class dataServiceAbstract : IDataService
    {
        private List<e_gif> gifs;
        private List<e_gif> popularGifs;
        private List<string> binds;
        private dbServ dbService;
        private Vector defaultWindow = new Vector()
        {
            X = 1920,
            Y = 1080
        };

        public dataServiceAbstract(dbServ dbService)
        {
            this.dbService = dbService;
            fillData();
        }

        /// <summary>
        /// Метод заполнения данных вызывающих метод с заполнением данных
        /// </summary>
        public void fillData()
        {
            initializeData();
        }

        private async void initializeData()
        {
            gifs = dbService.dataService.gifService.GetAllData().Select(ch => (e_gif)ch).ToList();
            binds = gifs.Select(ch => ch.bind).ToList();
        }

        /// <summary>
        /// Метод получения размеров стандартного окна в рамках программы 
        /// </summary>
        /// <returns>Размеры окна(width - X, height - Y)</returns>
        public Vector getDefaultWindow() => defaultWindow;

        /// <summary>
        /// Метод получения гифок из бд
        /// </summary>
        /// <returns>список гифок из бд</returns>
        public List<e_gif> getGifs() => gifs;

        /// <summary>
        /// Метод получения гифки по бинду.
        /// </summary>
        /// <param name="bind">бинд</param>
        /// <returns>гифка этого бинда</returns>
        public e_gif getGifByBind(string bind)
        {
            e_gif gif = gifs.First(ch => ch.bind == bind);
            return gif;
        }

        /// <summary>
        /// Метод добавления гифки в данные
        /// </summary>
        /// <param name="gif">новая гифка</param>
        public void addGif(e_gif gif)
        {
            gifs.Add(gif);
            addBind(gif.bind);
        }

        /// <summary>
        /// Метод удаления гифки из данных
        /// </summary>
        /// <param name="gif">гифка которую нужно удалить</param>
        public void deleteGif(e_gif gif)
        {
            gifs.Remove(gif);
            deleteBind(gif.bind);
        }

        /// <summary>
        /// Метод редактирования гифки.
        /// </summary>
        /// <param name="gif">гифка отредактированная уже</param>
        public void editGif(e_gif gif)
        {
            e_gif gifToEdit = gifs.First(ch => ch.id == gif.id);
            deleteBind(gifToEdit.bind);
            int ind = gifs.IndexOf(gifToEdit);
            gifs[ind] = gif;
            addBind(gifToEdit.bind);
        }

        /// <summary>
        /// Метод получения популярных гифок из инета
        /// </summary>
        /// <returns>список с популярными гифками</returns>
        public List<e_gif> getPopularGifs() => popularGifs;
        public void setPopularGifs(List<e_gif> gifs)
        {
            popularGifs = gifs;
        }

        /// <summary>
        /// Метод получения действующих биндов
        /// </summary>
        /// <returns></returns>
        public List<string> getBinds() => binds;

        /// <summary>
        /// Метод добавления бинда в действующий список
        /// </summary>
        /// <param name="bind">название бинда который нужно добавить</param>
        public void addBind(string bind)
        {
            binds.Add(bind);
            serviceLocator.serviceLocator.instance.bindService.registerKey(bind);
        }

        /// <summary>
        /// Метод удаления бинда из действующего списка
        /// </summary>
        /// <param name="bind">название бинда который нужно удалить</param>
        public void deleteBind(string bind)
        {
            binds.Remove(bind);
            serviceLocator.serviceLocator.instance.bindService.disposeKey(bind);
        }
    }
}
