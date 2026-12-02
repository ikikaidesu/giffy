using giffy.utilities.entities;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.models
{
    public class m_addEditGif
    {
        private e_sizeButton _widthButton;

        private e_sizeButton _heightButton;
        private Vector minGifSize;
        private Vector startGifPos;

        public m_addEditGif()
        {
            initializeData();
        }

        /// <summary>
        /// Получить данные кнопки отвечающую за ширину
        /// </summary>
        /// <returns>Класс <see cref="e_sizeButton"/> где поле size содержит размеры кнопки</returns>
        public e_sizeButton getWidthButton() => _widthButton;
        /// <summary>
        /// Получить данные кнопки отвечающую за высоту
        /// </summary>
        /// <returns>Класс <see cref="e_sizeButton"/> где поле size содержит размеры кнопки</returns>
        public e_sizeButton getHeightButton() => _heightButton;
        /// <summary>
        /// Получить данные стандартного размера гифки
        /// </summary>
        /// <returns><see cref="System.Windows.Vector"/> с размером</returns>
        public Vector getMinGifSize() => minGifSize;
        /// <summary>
        /// Получить данные стандартного положения гифки
        /// </summary>
        /// <returns><see cref="System.Windows.Vector"/> с координатами left и top</returns>
        public Vector getStartGifPos() => startGifPos;

        /// <summary>
        /// Метод инициализации данных. Создает стандартный размер и позицию гифки, а также кнопки изменения размера
        /// </summary>
        private void initializeData()
        {
             minGifSize = new Vector()
             {
                 X = 100,
                 Y = 100
             };
            startGifPos = new Vector()
            {
                X = 100,
                Y = 100
            };

            _widthButton = new e_sizeButton()
            {
                size = new Vector()
                {
                    X = 24,
                    Y = 24,
                }
            };

            _heightButton = new e_sizeButton()
            {
                size = new Vector()
                {
                    X = 24,
                    Y = 24,
                }
            };
        }

        /// <summary>
        /// Открывает диалоговое окно для выбора файла и возвращает путь к выбранному файлу
        /// </summary>
        /// <returns>Путь(<see cref="string"/>) к выбранному файлу</returns>
        public string openFolderDialog()
        {
            string result = null;
            string downloadPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
            var folderDialog = new OpenFileDialog()
            {
                Title = "Выберите файл",
                Filter = "gif-файлы (*.gif)|*.gif",
                InitialDirectory = downloadPath
            };

            if (folderDialog.ShowDialog() == true)
            {
                string filePath = folderDialog.FileName;
                result = filePath;
            }

            return result;
        }
    }
}
