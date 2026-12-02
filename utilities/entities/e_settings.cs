using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.entities
{
    /// <summary>
    /// Сущность для передачи данных настроек.
    /// <br/>
    /// Содержит:
    /// <br/>
    /// volume - громкость(В итоговом варианте видео с звуком решил не добавлять),
    /// <br/>
    /// isStartWithSystem - запускать ли приложение с системой(автозагрузка),
    /// </summary>
    public class e_settings : mainViewModel
    {
        private int _volume;
        public int volume
        { 
            get { return _volume; }
            set
            {
                _volume = value;
                OnPropertyChanged(nameof(volume));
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
            }
        }
    }
}
