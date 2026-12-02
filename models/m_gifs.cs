using giffy.utilities.entities;
using giffy.utilities.Services.localDbService;
using giffy.utilities.Services.serviceLocator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.models
{
    public class m_gifs
    {
        private List<e_gif> gifs;


        public m_gifs()
        {
            initializeData();
        }

        /// <summary>
        /// Метод инициализации данных. 
        /// Гиф - получает все гифки из бд
        /// </summary>
        private void initializeData()
        {
            gifs = new List<e_gif>();

            foreach (var i in serviceLocator.instance.dataService.getGifs())
            {
                gifs.Add(i);
            }
        }

        /// <summary>
        /// Метод получения гифрк
        /// </summary>
        /// <returns>Список из гифок</returns>
        public List<e_gif> getGifs() => gifs;

        /// <summary>
        /// Метод добавления новой гифки в бд.
        /// Получая новую гифку она добавляется в бд, а также в список гифок.
        /// </summary>
        /// <param name="newGif">Данные новой гифки</param>
        /// <returns>Та же гифка, но уже целостностная(с айди)</returns>
        public e_gif addGif(e_gif newGif)
        {
            createGifInGifDir(newGif);

            int id = serviceLocator.instance.dbService.dataService.gifService.AddData(newGif);
            newGif.id = id;
            gifs.Add(newGif);

            serviceLocator.instance.dataService.addGif(newGif);

            return newGif;
        }

        /// <summary>
        /// Создание копии выбранной гифки в кеше приложения для обращения в дальнейшем к ней.
        /// </summary>
        /// <param name="gif">Гифка которую нужно создать</param>
        private void createGifInGifDir(e_gif gif)
        {
            string gifsDirPath = serviceLocator.instance.directoryService.getGifsDirectory();
            string currentGifDir = serviceLocator.instance.directoryService.getDirPathByPath(gif.path);
            if (currentGifDir == gifsDirPath) return;

            string newGifPath = serviceLocator.instance.fileService.moveFile(gif.path, gifsDirPath);
            gif.path = newGifPath;
        }

        /// <summary>
        /// Метод изменения существующей гиф.
        /// Сначала происходит создание нового файла для гиф, а потом изменение ее данных
        /// </summary>
        /// <param name="gif">Уже измененная гиф</param>
        public void editGif(e_gif gif)
        {
            createGifInGifDir(gif);

            serviceLocator.instance.dbService.dataService.gifService.UpdateData(gif);
            serviceLocator.instance.dataService.editGif(gif);
        }

        /// <summary>
        /// Метод удаления гиф.
        /// Сначала она удаляется из данных, а после и ее файл.
        /// </summary>
        /// <param name="gif"></param>
        public void deleteGif(e_gif gif)
        {
            serviceLocator.instance.dbService.dataService.gifService.DeleteDataById(gif.id);
            serviceLocator.instance.dataService.deleteGif(gif);
            serviceLocator.instance.fileService.deleteFile(gif.path);
        }
    }
}
