using giffy.models;
using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace giffy.viewModel
{
    public class vm_settings : mainViewModel
    {
        private vm_navigation navigation;
        private m_settings model;

        private int _volume;
        public int volume
        {
            get { return _volume; }
            set
            {
                _volume = value;
                OnPropertyChanged(nameof(volume));
                debounceVolume();
            }
        }

        private bool _isStartWithSystem;
        public bool isStartWithSystem
        {
            get { return _isStartWithSystem; }
            set
            {
                _isStartWithSystem = value;
                OnPropertyChanged(nameof(isStartWithSystem));
                changeSettings();
            }
        }

        private double _timerTimeMax;
        private CancellationTokenSource _searchTokenSource;


        public vm_settings(vm_navigation navigation)
        {
            this.navigation = navigation;
            model = new m_settings();
            initializeData();
        }

        private void initializeData()
        {
            e_settings settings = model.getSettings();
            volume = settings.volume;
            isStartWithSystem = settings.isStartWithSystem;
            _timerTimeMax = 500;
        }

        private async void debounceVolume()
        {
            _searchTokenSource?.Cancel();
            _searchTokenSource?.Dispose();
            _searchTokenSource = new CancellationTokenSource();
            CancellationToken token = _searchTokenSource.Token;
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(_timerTimeMax), token);

                changeSettings();
            }
            catch (OperationCanceledException)
            {

            }

        }

        private void changeSettings()
        {
            e_settings settings = new e_settings()
            {
                volume = volume,
                isStartWithSystem = isStartWithSystem
            };
            model.changeSettings(settings);
        }
    }
}
