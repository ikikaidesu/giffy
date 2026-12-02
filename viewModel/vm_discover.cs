using giffy.models;
using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace giffy.viewModel
{
    public class vm_discover : mainViewModel
    {
        private m_discover model;
        private vm_navigation navigation;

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
        private ObservableCollection<e_gif> _trendingGifs;
        public ObservableCollection<e_gif> trendingGifs
        {
            get { return _trendingGifs; }
            set
            {
                _trendingGifs = value;
                OnPropertyChanged(nameof(trendingGifs));
            }
        }

        private string _searchText;
        public string searchText
        {
            get { return _searchText; }
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(searchText));
                searchGif();
            }
        }
        private double _timerTimeMax;
        private CancellationTokenSource _searchTokenSource;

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

        private string gifIsDownloaded = "Ваша gif из интернета успешно установилась!";
        private string gifDownloadError= "В ходе установки gif из интернета произошла ошибка, попробуйте еще раз и проверьте свое соединение с интернетом.";

        public ICommand openAddEditGifCommand { get; set; }
        public ICommand closeAddEditGifCommand { get; set; }
        public ICommand saveAddEditGifCommand { get; set; }

        public vm_discover(vm_navigation navigation)
        {
            model = new m_discover();
            this.navigation = navigation;

            openAddEditGifCommand = new relayCommand(openAddEditGif);
            closeAddEditGifCommand = new relayCommand(closeAddEditGif);
            saveAddEditGifCommand = new relayCommand(saveAddEditGif);

            initializeData();
        }

        private void initializeData()
        {
            gifs = new ObservableCollection<e_gif>();
            trendingGifs = new ObservableCollection<e_gif>();
            searchText = "";
            _timerTimeMax = 1500;
            addEditGifVisibility = false;
            addEditDataContext = new vm_addEditGif(navigation, saveAddEditGifCommand);


            fillGifsAsync();
        }

        private async void fillGifsAsync()
        {

            await model.initializeData();

            foreach (var i in model.getGifs())
            {
                gifs.Add(i);
                trendingGifs.Add(i);
            }
        }

        private void searchGif()
        {
            if (string.IsNullOrEmpty(searchText) == true)
            {
                releaseSearchToken();

                gifs.Clear();
                foreach (var i in trendingGifs)
                {
                    gifs.Add(i);
                }
            }
            else
            {
                debounceSearch();
            }
        }

        private void releaseSearchToken()
        {
            _searchTokenSource?.Cancel();
            _searchTokenSource?.Dispose();
        }

        private async void debounceSearch()
        {
            releaseSearchToken();
            _searchTokenSource = new CancellationTokenSource();
            CancellationToken token = _searchTokenSource.Token;

            // трай нужен ведь в случае отмены операции
            // ниже ожидание таймера выдаст ошибку
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(_timerTimeMax), token);

                await getSearchGifs();
            }
            catch (OperationCanceledException)
            {

            }
        }

        private async Task getSearchGifs()
        {
            gifs.Clear();
            List<e_gif> searchGifs = await model.getSearchGifs(searchText);
            foreach (var i in searchGifs)
            {
                gifs.Add(i);
            }
        }

        private void openAddEditGif(object obj)
        {
            if (obj.GetType() == typeof(e_gif))
            {
                e_gif selectedGif = (e_gif)obj;

                List<string> usedBinds = model.getUsedBinds();
                addEditDataContext.updateData(selectedGif, usedBinds.ToArray());
            }
            addEditGifVisibility = true;
        }

        private void closeAddEditGif(object obj)
        {
            addEditGifVisibility = false;
        }

        private void saveAddEditGif(object obj)
        {
            if (obj.GetType() == typeof(e_gif))
            {
                e_gif gif = (e_gif)obj;
                addGifAsync(gif);
            }    
            addEditGifVisibility = false;
        }

        private async void addGifAsync(e_gif gif)
        {
            bool result = await model.addGifAsync(gif);
            switch (result)
            {
                case true:
                    navigation.showInfo(gifIsDownloaded);
                    break;
                case false:
                    navigation.showError(gifDownloadError);
                    break;
            }
        }
    }
}
