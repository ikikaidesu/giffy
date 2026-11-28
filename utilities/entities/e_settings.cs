using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.entities
{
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
