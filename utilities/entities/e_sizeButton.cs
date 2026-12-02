using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.utilities.entities
{
    /// <summary>
    /// Сущность для передачи данных кнопки.
    /// <br/>
    /// Содержит:
    /// <br/>
    /// pos - позиция (Х - left, Y - top),
    /// <br/>
    /// size - размер (Х - width, Y - height),
    /// </summary>
    public class e_sizeButton : mainViewModel
    {
        private Vector _pos;
        public Vector pos
        {
            get { return _pos; }
            set
            {
                _pos = value;
                OnPropertyChanged(nameof(pos));
            }
        }

        private Vector _size;
        public Vector size
        {
            get { return _size; }
            set
            {
                _size = value;
                OnPropertyChanged(nameof(size));
            }
        }
    }
}
