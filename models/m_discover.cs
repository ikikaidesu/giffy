using giffy.utilities.entities;
using giffy.utilities.Services.serviceLocator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.models
{
    public class m_discover
    {
        private List<e_gif> gifs;
        private List<string> usedBinds;

        public m_discover()
        {
            
        }

        /// <summary>
        /// Получает популярные гифки и заполняет список биндов которые используются
        /// </summary>
        /// <returns></returns>
        public async Task initializeData()
        {
            gifs = new List<e_gif>();
            usedBinds =new List<string>();

            gifs = await getPopularGifs();
            usedBinds = fillUsedBinds();
        }
        /// <summary>
        /// Получить гифки
        /// </summary>
        /// <returns>Список из <see cref="e_gif"/></returns>
        public List<e_gif> getGifs() => gifs;
        /// <summary>
        /// Получить бинды которые уже используются
        /// </summary>
        /// <returns>Список из биндов</returns>
        public List<string> getUsedBinds() => usedBinds;


        /// <summary>
        /// Проверяет есть ли в дата сервисе данные и если нет(а их и не будет при первой проверке), 
        /// то получает,добавляет в сервис и принимает себе эти данные
        /// </summary>
        /// <returns>Список из гифок </returns>
        public async Task<List<e_gif>> getPopularGifs()
        {
            List<e_gif> result = new List<e_gif>();

            if (serviceLocator.instance.dataService.getPopularGifs() == null)
            {
                List<e_gif> gifs = await serviceLocator.instance.apiService.getPopularGifsAsync();
                serviceLocator.instance.dataService.setPopularGifs(gifs);
            }
            result = serviceLocator.instance.dataService.getPopularGifs();

            return result;
        }

        /// <summary>
        /// Метод получающий гифки по запросу
        /// </summary>
        /// <param name="search">запрос</param>
        /// <returns>Список из гифок</returns>
        public async Task<List<e_gif>> getSearchGifs(string search)
        {
            List<e_gif> result = new List<e_gif>();

            result = await serviceLocator.instance.apiService.getGifsBySearchAsync(search);

            return result;
        }
        
        /// <summary>
        /// Метод добавления гиф в библиотеку из страницы discovery
        /// </summary>
        /// <param name="newGif">Выбранная гифка</param>
        /// <returns>Булево отвечающее за успешность операции</returns>
        public async Task<bool> addGifAsync(e_gif newGif)
        {
            try
            {
                await createGifInGifDir(newGif);

                if (serviceLocator.instance.fileService.isFileExist(newGif.path))
                {
                    newGif.createDate = DateTime.Now;
                    usedBinds.Add(newGif.bind);
                    serviceLocator.instance.dbService.dataService.gifService.AddData(newGif);
                    serviceLocator.instance.dataService.addGif(newGif);
                }

                return true;
            }
            catch (Exception ex) 
            {
                return false;
            }
        }

        /// <summary>
        /// Метод для скачки гифки из интернета.
        /// Гифка скачивается в папку с гифками/>
        /// </summary>
        /// <param name="newGif">Выбранная гифка</param>
        /// <returns></returns>
        private async Task createGifInGifDir(e_gif newGif)
        {
            // тут мы скачиваем гифку в виде потока
            using (e_downloadedFile gifFileHttp = await serviceLocator.instance.apiService.downloadFileAsync(newGif.path))
            {
                // а тут уже создаем файл в папке с гифками
                string gifsDir = serviceLocator.instance.directoryService.getGifsDirectory();
                string gifName = newGif.name + ".gif";

                string downloadedGifPath = await serviceLocator.instance.fileService.createFile(gifFileHttp.stream, gifsDir, gifName);
                newGif.path = downloadedGifPath;
            }    
        }

        /// <summary>
        /// Метод возвращающий все действующие бинды которые уже используются
        /// </summary>
        /// <returns>Список из биндов</returns>
        private List<string> fillUsedBinds()
        {
            return serviceLocator.instance.dataService.getBinds();
        }
    }
}
