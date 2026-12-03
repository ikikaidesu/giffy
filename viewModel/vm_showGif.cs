using giffy.utilities;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.viewModel
{
    public class vm_showGif : mainViewModel
    {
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

        private double _width;
        public double width
        {
            get { return _width; }
            set
            {
                _width = value;
                OnPropertyChanged(nameof(width));
            }
        }

        private double _height;
        public double height
        {
            get { return _height; }
            set
            {
                _height = value;
                OnPropertyChanged(nameof(height));
            }
        }

        private double _left;
        public double left
        {
            get { return _left; }
            set
            {
                _left = value;
                OnPropertyChanged(nameof(left));
            }
        }

        private double _top;
        public double top
        {
            get { return _top; }
            set
            {
                _top = value;
                OnPropertyChanged(nameof(top));
            }
        }

        /// <summary>
        /// Метод для обновления даных в окне вывода гифки.
        /// Данные сначала обнуляются, а потом ставятся новые
        /// </summary>
        /// <param name="gif">Новая гифка</param>
        public void updateData(e_gif gif)
        {
            resetData();
            if (gif == null)
            {
                gif = new e_gif();
            }
            path = gif.path;
            width = gif.size.X;
            height = gif.size.Y;
            left = gif.pos.X;
            top = gif.pos.Y;
        }


        /// <summary>
        /// Метод для сброса данных гифки которая выводится
        /// </summary>
        public void resetData()
        {
            path = null;
            width = 0;
            height = 0;
            top = 0;
            left = 0;
        }
    }
}
