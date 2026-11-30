using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.viewModel
{
    public class vm_showGif : mainViewModel
    {
        private e_gif _gif;
        public e_gif gif
        {
            get { return _gif; }
            set
            {
                _gif = value;
                OnPropertyChanged(nameof(gif));
            }
        }

        public void updateData(e_gif gif)
        {
            this.gif = gif;
        }
    }
}
