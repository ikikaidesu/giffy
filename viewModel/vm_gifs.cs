using giffy.models;
using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace giffy.viewModel
{
    public  class vm_gifs : mainViewModel
    {
        private vm_navigation navigation;
        private m_gifs model;

        private List<e_gif> _gifs;
        public List<e_gif> gifs
        {
            get { return _gifs; }
            set
            {
                _gifs = value;
                OnPropertyChanged(nameof(gifs));
            }
        }

        private bool _deleteGifVisibility;
        public bool deleteGifVisibility
        {
            get { return _deleteGifVisibility; }
            set
            {
                _deleteGifVisibility = value;
                OnPropertyChanged(nameof(deleteGifVisibility));
            }
        }


        public ICommand openDeleteGifCommand { get; set; }
        public ICommand closeDeleteGidCommand { get; set; }

        public vm_gifs(vm_navigation navigation)
        {
            this.navigation = navigation;

            model = new m_gifs();
            gifs = model.getGifs();

            openDeleteGifCommand = new relayCommand(openDeleteGif);
            closeDeleteGidCommand = new relayCommand(closeDeleteGif);
        }


        private void openDeleteGif(object obj)
        {
            deleteGifVisibility = true;
        }

        private void closeDeleteGif(object obj)
        {
            deleteGifVisibility = false;
        }
    }
}
