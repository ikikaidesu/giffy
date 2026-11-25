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

        public e_sizeButton getWidthButton() => _widthButton;
        public e_sizeButton getHeightButton() => _heightButton;
        public Vector getMinGifSize() => minGifSize;
        public Vector getStartGifPos() => startGifPos;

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

        public string openFolderDialog()
        {
            string result = null;
            string downloadPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
            var folderDialog = new OpenFileDialog()
            {
                Title = "Выберите файл",
                Filter = "gif-файлы (*.gif)|*.gif|webm-файлы (*.webm)|*.webm",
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
