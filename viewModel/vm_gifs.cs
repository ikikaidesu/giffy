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

        private bool _addEditGifVisibility;
        public bool addEditGifVisibility
        {
            get { return _addEditGifVisibility; }
            set
            {
                _addEditGifVisibility = value;
                OnPropertyChanged(nameof(addEditGifVisibility));
            }
        }

        private vm_addEditGif _addEditDataContext;
        public vm_addEditGif addEditDataContext
        {
            get { return _addEditDataContext; }
            set
            {
                _addEditDataContext = value;
                OnPropertyChanged(nameof(addEditDataContext));
            }
        }


        public ICommand openDeleteGifCommand { get; set; }
        public ICommand closeDeleteGidCommand { get; set; }
        public ICommand openAddEditGifCommand { get; set; }
        public ICommand closeAddEditGifCommand { get; set; }

        public vm_gifs(vm_navigation navigation)
        {
            this.navigation = navigation;

            deleteGifVisibility = false;
            addEditGifVisibility = false;
            addEditDataContext = new vm_addEditGif();

            model = new m_gifs();
            gifs = model.getGifs();

            openDeleteGifCommand = new relayCommand(openDeleteGif);
            closeDeleteGidCommand = new relayCommand(closeDeleteGif);

            openAddEditGifCommand = new relayCommand(openAddEditGif);
            closeAddEditGifCommand = new relayCommand(closeAddEditGif);
        }


        private void openDeleteGif(object obj)
        {
            deleteGifVisibility = true;
        }

        private void closeDeleteGif(object obj)
        {
            deleteGifVisibility = false;
        }

        private void openAddEditGif(object obj)
        {
            addEditGifVisibility = true;
        }

        private void closeAddEditGif(object obj)
        {
            addEditGifVisibility = false;
        }
    }
}
