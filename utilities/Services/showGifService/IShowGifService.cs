using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.utilities.Services.showGifService
{
    public interface IShowGifService
    {
        void prepareDataBeforeShow(e_gif gifToShow);
        void showGif(TimeSpan gifTime);
        Vector scalingGif();
    }
}
