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

        private void initializeData()
        {
            gifs = new List<e_gif>();

            foreach (var i in serviceLocator.instance.dataService.getGifs())
            {
                gifs.Add(i);
            }
        }

        public List<e_gif> getGifs() => gifs;

        public e_gif addGif(e_gif newGif)
        {
            createGifInGifDir(newGif);

            int id = serviceLocator.instance.dbService.dataService.gifService.AddData(newGif);
            newGif.id = id;
            gifs.Add(newGif);

            serviceLocator.instance.dataService.addGif(newGif);

            return newGif;
        }

        private void createGifInGifDir(e_gif gif)
        {
            string gifsDirPath = serviceLocator.instance.directoryService.getGifsDirectory();
            string currentGifDir = serviceLocator.instance.directoryService.getDirPathByPath(gif.path);
            if (currentGifDir == gifsDirPath) return;

            string newGifPath = serviceLocator.instance.fileService.moveFile(gif.path, gifsDirPath);
            gif.path = newGifPath;
        }

        public void editGif(e_gif gif)
        {
            createGifInGifDir(gif);

            serviceLocator.instance.dbService.dataService.gifService.UpdateData(gif);
            serviceLocator.instance.dataService.editGif(gif);
        }

        public void deleteGif(e_gif gif)
        {
            serviceLocator.instance.dbService.dataService.gifService.DeleteDataById(gif.id);
            serviceLocator.instance.fileService.deleteFile(gif.path);
            serviceLocator.instance.dataService.deleteGif(gif);
        }
    }
}
