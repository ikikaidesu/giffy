using giffy.models;
using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        private ObservableCollection<e_gif> _gifs;
        public ObservableCollection<e_gif> gifs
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

        private e_gif _gifInteractWith;
        public e_gif gifInteractWith
        {
            get { return _gifInteractWith; }
            set
            {
                _gifInteractWith = value;
                OnPropertyChanged(nameof(gifInteractWith));
            }
        }

        public ICommand openDeleteGifCommand { get; set; }
        public ICommand closeDeleteGifCommand { get; set; }
        public ICommand deleteGifCommand { get; set; }
        public ICommand openAddEditGifCommand { get; set; }
        public ICommand closeAddEditGifCommand { get; set; }
        public ICommand saveAddEditGifCommand { get; set; }

        public vm_gifs(vm_navigation navigation)
        {
            this.navigation = navigation;

            openDeleteGifCommand = new relayCommand(openDeleteGif);
            closeDeleteGifCommand = new relayCommand(closeDeleteGif);
            deleteGifCommand = new relayCommand(deleteGif);

            openAddEditGifCommand = new relayCommand(openAddEditGif);
            closeAddEditGifCommand = new relayCommand(closeAddEditGif);
            saveAddEditGifCommand = new relayCommand(saveAddEditGif);


            initializeData();
        }

        private void initializeData()
        {
            deleteGifVisibility = false;
            addEditGifVisibility = false;

            model = new m_gifs();

            fillGifs();

            addEditDataContext = new vm_addEditGif(navigation, saveAddEditGifCommand);

            _gifInteractWith = null;
        }

        private void fillGifs()
        {
            gifs = new ObservableCollection<e_gif>();
            foreach (var i in model.getGifs())
            {
                gifs.Add(i);
            }
        }


        private void openDeleteGif(object obj)
        {
            if (obj.GetType() == typeof(e_gif))
            {
                gifInteractWith = (e_gif)obj;
            }
            deleteGifVisibility = true;
        }

        private void closeDeleteGif(object obj)
        {
            deleteGifVisibility = false;
        }

        private void openAddEditGif(object obj)
        {
            if (obj != null && obj.GetType() == typeof(e_gif))
            {
                gifInteractWith = (e_gif)obj;
            }
            else
            {
                gifInteractWith = null;
            }

            string[] usedBinds = gifs.Select(ch => ch.bind).ToArray();

            addEditDataContext.updateData(gifInteractWith, usedBinds);

            addEditGifVisibility = true;
        }

        private void closeAddEditGif(object obj)
        {
            addEditGifVisibility = false;
            gifInteractWith = null;
        }

        private void saveAddEditGif(object obj)
        {
            if (obj.GetType() == typeof(e_gif))
            {
                e_gif gif = (e_gif)obj;
                if (gif.id == -1)
                {
                    e_gif newGif = model.addGif(gif);
                    gifs.Add(newGif);
                }
                else
                {
                    e_gif gifFromList = gifs.First(ch => ch.id == gif.id);
                    int ind = gifs.IndexOf(gifFromList);
                    gifs[ind] = gif;

                    model.editGif(gif);
                }
            }

            closeAddEditGif(null);
        }

        private void deleteGif(object obj)
        {
            if (gifInteractWith != null)
            {
                model.deleteGif(gifInteractWith);

                gifs.Remove(gifInteractWith);
                gifInteractWith = null;
            }

            closeDeleteGif(null);
        }
    }
}
