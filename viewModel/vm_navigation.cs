using giffy.utilities;
using giffy.utilities.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace giffy.viewModel
{
    public class vm_navigation : mainViewModel
    {
        private object _currentView;
        public object currentView
        {
            get { return _currentView; }
            set
            {
                if (value != _currentView)
                {
                    _currentView = value;
                    OnPropertyChanged(nameof(currentView));
                }
            }
        }

        private bool _isErrorWindowVisible;
        public bool isErrorWindowVisible
        { 
            get { return _isErrorWindowVisible; }
            set
            {
                _isErrorWindowVisible = value;
                OnPropertyChanged(nameof(isErrorWindowVisible));
            }
        }

        private string _errorText;
        public string errorText
        {
            get { return _errorText; }
            set
            {
                _errorText = value;
                OnPropertyChanged(nameof(errorText));
            }
        }


        private bool _isInfoWindowVisible;
        public bool isInfoWindowVisible
        {
            get { return _isInfoWindowVisible; }
            set
            {
                _isInfoWindowVisible = value;
                OnPropertyChanged(nameof(isInfoWindowVisible));
            }
        }

        private string _infoText;
        public string infoText
        {
            get { return _infoText; }
            set
            {
                _infoText = value;
                OnPropertyChanged(nameof(infoText));
            }
        }





        private int _timerTimeMax;
        private int _currentErrorTime;
        private int _currentInfoTime;

        public ICommand goToGifPageCommand { get; set; }
        public ICommand goToDiscoverPageCommand { get; set; }
        public ICommand goToSettingsCommand { get; set; }

        public vm_navigation()
        {
            currentView = new vm_gifs(this);

            isErrorWindowVisible = false;
            _timerTimeMax = 5;
            _currentErrorTime = 0;

            goToGifPageCommand = new relayCommand(goToGifPage);
            goToDiscoverPageCommand = new relayCommand(goToDiscoverPage);
            goToSettingsCommand = new relayCommand(goToSettingsPage);
        }


        /// <summary>
        /// Метод навигации между страницами.
        /// </summary>
        /// <param name="page">Новая страница</param>
        public void navigateTo(e_pages page)
        {
            switch (page)
            {
                case e_pages.gifs:
                    currentView = new vm_gifs(this);
                    break;
                case e_pages.discover:
                    currentView = new vm_discover(this);
                    break;
                case e_pages.settings:
                    currentView = new vm_settings(this);
                    break;
            }    
        }


        /// <summary>
        /// Метод перехода на страницу домашнюю с гифками
        /// </summary>
        /// <param name="obj"></param>
        private void goToGifPage(object obj)
        {
            navigateTo(e_pages.gifs);
        }

        /// <summary>
        /// Метод перехода на страницу обзора гифок с инета
        /// </summary>
        /// <param name="obj"></param>
        private void goToDiscoverPage(object obj)
        {
            navigateTo(e_pages.discover);
        }

        /// <summary>
        /// Метод перехода на страницу настроек
        /// </summary>
        /// <param name="obj"></param>
        private void goToSettingsPage(object obj)
        {
            navigateTo(e_pages.settings);
        }


        /// <summary>
        /// Метод отображения окошка с ошибкой.
        /// </summary>
        /// <param name="obj"></param>
        public void showError(string errorText)
        {
            // Если окно скрыто, то показываем и запускаем таймер
            if (isErrorWindowVisible == false)
            {
                this.errorText = errorText;

                errorTimer();
            }
            // если же окно уже открыто, то добавляем текст новый к ошибке, а также обнуляем таймер
            else
            {
                if (this.errorText.Contains(errorText) == false)
                {
                    this.errorText += "\n" + errorText;
                    _currentErrorTime = 0;
                }
            }
        }

        /// <summary>
        /// Метод таймера окна ошибки
        /// </summary>
        private async void errorTimer()
        {
            isErrorWindowVisible = true;

            while (_currentErrorTime <= _timerTimeMax)
            {
                _currentErrorTime++;
                await Task.Delay(1000);
            }

            _currentErrorTime = 0;
            isErrorWindowVisible = false;
        }

        /// <summary>
        /// Метод отображения окошка с информацией.
        /// </summary>
        /// <param name="obj"></param>
        public void showInfo(string infoText)
        {
            // Если окно скрыто, то показываем и запускаем таймер
            if (isInfoWindowVisible == false)
            {
                this.infoText = infoText;

                infoTimer();
            }
            // если же окно уже открыто, то добавляем текст новый к информации, а также обнуляем таймер
            else
            {
                if (this.infoText.Contains(infoText) == false)
                {
                    this.infoText += "\n" + infoText;
                    _currentInfoTime = 0;
                }
            }
        }
        
        /// <summary>
        /// Метод таймера и информацией
        /// </summary>
        public async void infoTimer()
        {
            isInfoWindowVisible = true;

            while (_currentInfoTime <= _timerTimeMax)
            {
                _currentInfoTime++;
                await Task.Delay(1000);
            }

            _currentInfoTime = 0;
            isInfoWindowVisible = false;
        }
    }
}
