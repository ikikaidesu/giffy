using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace giffy.viewModel
{
    public class vm_addEditGif : mainViewModel
    {
        private bool _bindGifVisibility;
        public bool bindGifVisibility
        {
            get { return _bindGifVisibility; }
            set
            {
                _bindGifVisibility = value;
                OnPropertyChanged(nameof(bindGifVisibility));
            }
        }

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

        public ICommand openBindGifCommand { get; set; }
        public ICommand closeBindGifCommand { get; set; }
        public ICommand moveGifCommand { get; set; }

        public vm_addEditGif(e_gif gifToEdit = null)
        {
            if (gifToEdit == null)
            {
                currentGif = new e_gif();
            }
            bindGifVisibility = false;
            currentGif.name = "agasgasg";
            currentGif.bind = "F10";
            currentGif.path = "E:\\бебра 2\\giffy\\utilities\\data\\images\\cat-yes-sir.gif";
            Vector pos = new Vector()
            {
                X = 100,
                Y = 100
            };
            currentGif.pos = pos;
            Vector size = new Vector()
            {
                X = 250,
                Y = 350
            };
            currentGif.size = size;

            openBindGifCommand = new relayCommand(openBindGif);
            closeBindGifCommand = new relayCommand(closeBindGif);
            moveGifCommand = new relayCommand(moveGif);
        }

        private void openBindGif(object obj)
        {
            bindGifVisibility = true;
        }

        private void closeBindGif(object obj)
        {
            if (obj.GetType() == typeof(string))
            {
                currentGif.bind = obj.ToString();
            }

            bindGifVisibility = false;
        }

        private void moveGif(object obj)
        {
            if (obj.GetType() == typeof(Vector))
            {
                currentGif.pos = (Vector)obj;
            }
        }

    }
}
