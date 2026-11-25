using giffy.utilities.entities;
using giffy.utilities.Services.localDbService;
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

            foreach (var i in localDbService.instance.dataService.gifService.GetAllData())
            {
                var gif = i as e_gif;
                gifs.Add(gif);
            }
        }

        public List<e_gif> getGifs() => gifs;

        public e_gif addGif(e_gif newGif)
        {
            int id = localDbService.instance.dataService.gifService.AddData(newGif);
            newGif.id = id;
            gifs.Add(newGif);

            return newGif;
        }

        public void editGif(e_gif gif)
        {

        }

        public void deleteGif(int id)
        {
            localDbService.instance.dataService.gifService.DeleteDataById(id);
        }
    }
}
