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

        public async Task initializeData()
        {
            gifs = new List<e_gif>();
            usedBinds =new List<string>();

            gifs = await getPopularGifs();
            usedBinds = fillUsedBinds();
        }

        public List<e_gif> getGifs() => gifs;
        public List<string> getUsedBinds() => usedBinds;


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

        public async Task<List<e_gif>> getSearchGifs(string search)
        {
            List<e_gif> result = new List<e_gif>();

            result = await serviceLocator.instance.apiService.getGifsBySearchAsync(search);

            return result;
        }
        
        public void addGif(e_gif newGif)
        {
            usedBinds.Add(newGif.bind);
            addGifAsync(newGif);
            serviceLocator.instance.dataService.addGif(newGif);
        }

        public async void addGifAsync(e_gif newGif)
        {
            await createGifInGifDir(newGif);

            if (serviceLocator.instance.fileService.isFileExist(newGif.path))
            {
                newGif.createDate = DateTime.Now;
                serviceLocator.instance.dbService.dataService.gifService.AddData(newGif);
            }
        }

        private async Task createGifInGifDir(e_gif newGif)
        {
            using (e_downloadedFile gifFileHttp = await serviceLocator.instance.apiService.downloadFileAsync(newGif.path))
            {
                string gifsDir = serviceLocator.instance.directoryService.getGifsDirectory();
                string gifName = newGif.name + ".gif";

                string downloadedGifPath = await serviceLocator.instance.fileService.createFile(gifFileHttp.stream, gifsDir, gifName);
                newGif.path = downloadedGifPath;
            }    
        }

        private List<string> fillUsedBinds()
        {
            return serviceLocator.instance.dataService.getBinds();
        }
    }
}
