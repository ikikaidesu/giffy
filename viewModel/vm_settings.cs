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

        /// <summary>
        /// Метод инициализации данных.
        /// </summary>
        private void initializeData()
        {
            e_settings settings = model.getSettings();
            volume = settings.volume;
            isStartWithSystem = settings.isStartWithSystem;
            // 500 мс = 0.5 с.
            _timerTimeMax = 500;
        }

        /// <summary>
        /// Метод изменения громкости использующий технику дебаунса.
        /// <br/>
        /// Суть в том, что мы ждем 0.5с(произвольное число) прежде чем окончательно понять, что это выбор пользователя и меняем настройки.
        /// </summary>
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

        /// <summary>
        /// Метод вызова изменения настроек
        /// </summary>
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
