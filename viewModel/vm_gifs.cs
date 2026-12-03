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

        /// <summary>
        /// Метод инициализации данных.
        /// </summary>
        private void initializeData()
        {
            deleteGifVisibility = false;
            addEditGifVisibility = false;

            model = new m_gifs();

            fillGifs();

            addEditDataContext = new vm_addEditGif(navigation, saveAddEditGifCommand);

            _gifInteractWith = null;
        }

        /// <summary>
        /// Метод получения гифок из бд из модели
        /// </summary>
        private void fillGifs()
        {
            gifs = new ObservableCollection<e_gif>();
            foreach (var i in model.getGifs())
            {
                gifs.Add(i);
            }
        }

        /// <summary>
        /// Метод открытия окна удаления гифки
        /// </summary>
        /// <param name="obj"></param>
        private void openDeleteGif(object obj)
        {
            if (obj.GetType() == typeof(e_gif))
            {
                // Все окна работают по принципу при котором открывая окно я получаю гифку из которой окно вызывается
                // и присваиваю ее в свойство gifInteractWith для того чтобы удобно с ней взаимодействовать.
                // так как в моменте можно открыть только одно конкретное окно, то такой способ идеально подходит
                gifInteractWith = (e_gif)obj;
            }
            deleteGifVisibility = true;
        }

        /// <summary>
        /// Метод закрытия окна удаления гифки
        /// </summary>
        /// <param name="obj"></param>
        private void closeDeleteGif(object obj)
        {
            deleteGifVisibility = false;
        }

        /// <summary>
        /// Метод открытия окна добавления/изменения гифки
        /// </summary>
        /// <param name="obj"></param>
        private void openAddEditGif(object obj)
        {
            if (obj != null && obj.GetType() == typeof(e_gif))
            {
                // Все окна работают по принципу при котором открывая окно я получаю гифку из которой окно вызывается
                // и присваиваю ее в свойство gifInteractWith для того чтобы удобно с ней взаимодействовать.
                // так как в моменте можно открыть только одно конкретное окно, то такой способ идеально подходит
                gifInteractWith = (e_gif)obj;
            }
            else
            {
                // В данном случае мы проверяем передаваемый объект на то, передает ли он гифку или нет
                // Если гиф не передана - пользователь хочет создать новую гиф
                // Если передана - пользователь хочет изменить существующую
                gifInteractWith = null;
            }

            string[] usedBinds = gifs.Select(ch => ch.bind).ToArray();

            addEditDataContext.updateData(gifInteractWith, usedBinds);

            addEditGifVisibility = true;
        }

        /// <summary>
        /// Метод закрытия окна добавления/изменения гифки
        /// </summary>
        /// <param name="obj"></param>
        private void closeAddEditGif(object obj)
        {
            addEditGifVisibility = false;
            gifInteractWith = null;
        }

        /// <summary>
        /// Метод сохранения результата в окне добавления/изменения гифки
        /// </summary>
        /// <param name="obj"></param>
        private void saveAddEditGif(object obj)
        {
            if (obj.GetType() == typeof(e_gif))
            {
                e_gif gif = (e_gif)obj;
                // Если нет айди - новая гифка
                if (gif.id == -1)
                {
                    e_gif newGif = model.addGif(gif);
                    gifs.Add(newGif);
                }
                // Если айди есть - существующая гифка
                else
                {
                    e_gif gifFromList = gifs.First(ch => ch.id == gif.id);
                    int ind = gifs.IndexOf(gifFromList);
                    gifs[ind] = gif;

                    model.editGif(gif);
                }
            }
            addEditDataContext.updateData(null, null);
            closeAddEditGif(null);
        }

        /// <summary>
        /// Метод удаления гифки.
        /// </summary>
        /// <param name="obj"></param>
        private void deleteGif(object obj)
        {
            if (gifInteractWith != null)
            {
                // принудительно убираем путь потому что иначе путь к гиф будет храниться в кеше и не даст удалить файл
                gifs.First(ch => ch.id == gifInteractWith.id).path = "";
                gifs.Remove(gifInteractWith);
                model.deleteGif(gifInteractWith);
                gifInteractWith = null;
            }

            closeDeleteGif(null);
        }
    }
}
