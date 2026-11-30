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

        public void fillData()
        {
            initializeData();
        }

        private async void initializeData()
        {
            gifs = dbService.dataService.gifService.GetAllData().Select(ch => (e_gif)ch).ToList();
            binds = gifs.Select(ch => ch.bind).ToList();
        }
        public Vector getDefaultWindow() => defaultWindow;
        public List<e_gif> getGifs() => gifs;
        public e_gif getGifByBind(string bind)
        {
            e_gif gif = gifs.First(ch => ch.bind == bind);
            return gif;
        }
        public void addGif(e_gif gif)
        {
            gifs.Add(gif);
            addBind(gif.bind);
        }
        public void deleteGif(e_gif gif)
        {
            gifs.Remove(gif);
            deleteBind(gif.bind);
        }
        public void editGif(e_gif gif)
        {
            e_gif gifToEdit = gifs.First(ch => ch.id == gif.id);
            deleteBind(gifToEdit.bind);
            int ind = gifs.IndexOf(gifToEdit);
            gifs[ind] = gif;
            addBind(gifToEdit.bind);
        }

        public List<e_gif> getPopularGifs() => popularGifs;
        public void setPopularGifs(List<e_gif> gifs)
        {
            popularGifs = gifs;
        }


        public List<string> getBinds() => binds;
        public void addBind(string bind)
        {
            binds.Add(bind);
            serviceLocator.serviceLocator.instance.bindService.registerKey(bind);
        }
        public void deleteBind(string bind)
        {
            binds.Remove(bind);
            serviceLocator.serviceLocator.instance.bindService.disposeKey(bind);
        }
    }
}
