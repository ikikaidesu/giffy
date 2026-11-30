using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.utilities.Services.dataService
{
    public interface IDataService
    {
        void fillData();
        Vector getDefaultWindow();
        List<e_gif> getGifs();
        e_gif getGifByBind(string bind);
        void addGif(e_gif gif);
        void deleteGif(e_gif gif);
        void editGif(e_gif gif);
        List<e_gif> getPopularGifs();
        void setPopularGifs(List<e_gif> gifs);
        List<string> getBinds();
        void addBind(string bind);
        void deleteBind(string bind);
    }
}
