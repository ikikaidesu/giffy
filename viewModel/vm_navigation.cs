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
                    _currentErrorTime = 0;
                }
            }
        }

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

        public void showInfo(string infoText)
        {
            if (isInfoWindowVisible == false)
            {
                this.infoText = infoText;

                infoTimer();
            }
            else
            {
                if (this.infoText.Contains(infoText) == false)
                {
                    this.infoText += "\n" + infoText;
                    _currentInfoTime = 0;
                }
            }
        }
        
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
