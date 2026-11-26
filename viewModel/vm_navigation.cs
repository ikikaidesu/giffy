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

        private int _timerTimeMax;
        private int _currentTimerTime;

        public ICommand goToGifPageCommand { get; set; }
        public ICommand goToDiscoverPageCommand { get; set; }
        public ICommand goToSettingsCommand { get; set; }

        public vm_navigation()
        {
            currentView = new vm_gifs(this);

            isErrorWindowVisible = false;
            _timerTimeMax = 5;
            _currentTimerTime = 0;

            goToGifPageCommand = new relayCommand(goToGifPage);
            goToDiscoverPageCommand = new relayCommand(goToDiscoverPage);
            goToSettingsCommand = new relayCommand(goToSettingsPage);
        }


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


        private void goToGifPage(object obj)
        {
            navigateTo(e_pages.gifs);
        }

        private void goToDiscoverPage(object obj)
        {
            navigateTo(e_pages.discover);
        }

        private void goToSettingsPage(object obj)
        {
            navigateTo(e_pages.settings);
        }


        public void showError(string errorText)
        {
            if (isErrorWindowVisible == false)
            {
                this.errorText = errorText;

                errorTimer();
            }
            else
            {
                if (this.errorText.Contains(errorText) == false)
                {
                    this.errorText += "\n" + errorText;
                    _currentTimerTime = 0;
                }
            }
        }

        private async void errorTimer()
        {
            isErrorWindowVisible = true;

            while (_currentTimerTime <= _timerTimeMax)
            {
                _currentTimerTime++;
                await Task.Delay(1000);
            }

            _currentTimerTime = 0;
            isErrorWindowVisible = false;
        }
    }
}
