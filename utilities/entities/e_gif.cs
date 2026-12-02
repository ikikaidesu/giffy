using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.utilities.entities
{
    /// <summary>
    /// Сущность для передачи данных гифки.
    /// <br/>
    /// Содержит:
    /// <br/>
    /// id - айди в бд гифки,
    /// <br/>
    /// path - полный путь до файла гиф,
    /// <br/>
    /// name - название гифки,
    /// <br/>
    /// bind - привязанная клавиша для активации вывода,
    /// <br/>
    /// createDate - дата создания гифки,
    /// <br/>
    /// pos - позиция гифки на экране(Х - left, Y - top),
    /// <br/>
    /// size - размер гифки на экране(Х - width, Y - height),
    /// <br/>
    /// minSize - минимальный размер гифки на экране(Х - width, Y - height),
    /// </summary>
    public class e_gif : mainViewModel, e_IDbEntity
    {
        private int _id;
        public int id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(id));
            }
        }

        private string _path;
        public string path
        {
            get { return _path; }
            set
            {
                _path = value;
                OnPropertyChanged(nameof(path));
            }
        }

        private string _name;
        public string name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(name));
            }
        }

        private string _bind;
        public string bind
        {
            get { return _bind; }
            set
            {
                _bind = value;
                OnPropertyChanged(nameof(bind));
            }
        }

        private DateTime _createDate;
        public DateTime createDate
        {
            get { return _createDate; }
            set
            {
                _createDate = value;
                OnPropertyChanged(nameof(createDate));
            }
        }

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
        private Vector _minSize;
        public Vector minSize
        {
            get { return _minSize; }
            set
            {
                _minSize = value;
                OnPropertyChanged(nameof(minSize));
            }
        }
    }
}
