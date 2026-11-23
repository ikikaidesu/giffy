using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.viewModel
{
    public class vm_test : mainViewModel
    {
        private e_gif _currentGif;
        public e_gif currentGif
        {
            get { return _currentGif; }
            set
            {
                _currentGif = value;
                OnPropertyChanged(nameof(currentGif));
            }
        }

        public vm_test()
        {
            currentGif = new e_gif();
            currentGif.name = "asgasgsagaasg";
        }
    }
}
