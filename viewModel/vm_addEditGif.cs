using giffy.models;
using giffy.utilities;
using giffy.utilities.data.enums;
using giffy.utilities.entities;
using giffy.utilities.Services.serviceLocator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace giffy.viewModel
{
    public class vm_addEditGif : mainViewModel
    {
        private m_addEditGif model;
        private vm_navigation navigation;
        private bool _bindGifVisibility;
        public bool bindGifVisibility
        {
            get { return _bindGifVisibility; }
            set
            {
                _bindGifVisibility = value;
                OnPropertyChanged(nameof(bindGifVisibility));
            }
        }

        private e_gif _currentGif;
        public e_gif currentGif
        {
            get { return _currentGif; }
            set
            {
                _currentGif = value;
                OnPropertyChanged(nameof(currentGif));
                isGifToMoveVisible = _currentGif.path != null;
            }
        }

        private e_sizeButton _widthButton;
        public e_sizeButton widthButton
        { 
            get { return _widthButton; }
            set
            {
                _widthButton = value;
                OnPropertyChanged(nameof(widthButton));
            }
        }
        private e_sizeButton _heightButton;
        public e_sizeButton heightButton
        {
            get { return _heightButton; }
            set
            {
                _heightButton = value;
                OnPropertyChanged(nameof(heightButton));
            }
        }

        private string[] usedBinds;

        public enum_sizeDirection widthDirection { get; set; } = enum_sizeDirection.width;
        public enum_sizeDirection heightDirection { get; set; } = enum_sizeDirection.height;

        private bool _isGifToMoveVisible;
        public bool isGifToMoveVisible
        {
            get { return _isGifToMoveVisible; }
            set
            {
                _isGifToMoveVisible = value;
                OnPropertyChanged(nameof(isGifToMoveVisible));
            }
        }

        private string errorTextPath = "Выберите файл для отображения!";
        private string errorTextBind = "Выберите кнопку-бинд для запуска отображения!";
        private string errorTextExistedBind = "У вас уже есть файл с такой клавишой для привязки!";
        private string errorTextName = "Выберите название для вашего файла!";
        private string errorTextNameSymbols = "Используйте в названии файла только русские или английские языки!";
        private string errorTextFileName = "У вас уже существует такой файл, пожалуйста измените название если хотите его добавить!";

        public ICommand openBindGifCommand { get; set; }
        public ICommand closeBindGifCommand { get; set; }
        public ICommand moveGifCommand { get; set; }
        public ICommand sizeGifCommand { get; set; }
        public ICommand openFolderDialogCommand { get; set; }
        public ICommand saveCommand { get; set; }
        public ICommand clickSaveComamnd { get; set; }

        public vm_addEditGif(vm_navigation navigation, ICommand saveCommand)
        {
            model = new m_addEditGif();
            this.navigation = navigation;
            this.saveCommand = saveCommand;

            e_gif gif = getDefaultGif();
            initializeData(gif);
            moveSizeButtons(gif);

            openBindGifCommand = new relayCommand(openBindGif);
            closeBindGifCommand = new relayCommand(closeBindGif);
            moveGifCommand = new relayCommand(moveGif);
            sizeGifCommand = new relayCommand(sizeGif);
            openFolderDialogCommand = new relayCommand(openFolderDialog);
            clickSaveComamnd = new relayCommand(clickSave);
        }

        /// <summary>
        /// Метод инициализации данных
        /// </summary>
        /// <param name="gif"></param>
        private void initializeData(e_gif gif)
        {
            widthButton = model.getWidthButton();
            heightButton = model.getHeightButton();
            usedBinds = new string[] { };
        }

        /// <summary>
        /// Метод получения стандартной гифки.
        /// Нужен в случае если пользователь передал null сюда, а значит хочет создать новую гифку.
        /// </summary>
        /// <returns>Гифка с стандартными значениями</returns>
        private e_gif getDefaultGif()
        {
            e_gif gif = new e_gif()
            {
                id = -1,
                size = model.getMinGifSize(),
                pos = model.getStartGifPos(),
                createDate = DateTime.Now
            };

            return gif;
        }

        /// <summary>
        /// Метод обновления переданной гифки в окно.
        /// Вызывается вместе с методом открытия окна
        /// </summary>
        /// <param name="gif">Новая гифка</param>
        /// <param name="usedBinds">Уже используемые бинды</param>
        public void updateData(e_gif gif, string[] usedBinds)
        {
            if (gif == null)
            {
                currentGif = getDefaultGif();

            }
            else
            {
                currentGif = new e_gif() 
                {
                    id=gif.id,
                    path=gif.path,
                    name=gif.name,
                    bind=gif.bind,
                    createDate=gif.createDate,
                    pos=gif.pos,
                    size=gif.size,
                    minSize=gif.minSize
                };
            }

            this.usedBinds = usedBinds;

            moveSizeButtons(currentGif);
        }

        /// <summary>
        /// Метод открытия окна для привязки клавиши
        /// </summary>
        /// <param name="obj"></param>
        private void openBindGif(object obj)
        {
            bindGifVisibility = true;
        }

        /// <summary>
        /// Метод закрытия окна привязки клавиши.
        /// Окно закрывается при нажатии на клавишу или кнопку
        /// </summary>
        /// <param name="obj"></param>
        private void closeBindGif(object obj)
        {
            if (obj != null && obj.GetType() == typeof(string))
            {
                // проверка есть ли такой бинд
                string bind = obj.ToString();
                if (usedBinds.Contains(bind) == true)
                {
                    navigation.showError(errorTextExistedBind);
                }
                else
                {
                    currentGif.bind = bind;
                }
            }

            bindGifVisibility = false;
        }

        /// <summary>
        /// Метод движения гифки
        /// </summary>
        /// <param name="obj"></param>
        private void moveGif(object obj)
        {
            if (obj.GetType() == typeof(e_canvasMoveGifButton))
            {
                // данные о передвижении которые мы получаем из code-behind окна
                e_canvasMoveGifButton result = (e_canvasMoveGifButton)obj;

                // координаты сторон
                double leftX = result.mousePos.X;
                double rightX = result.mousePos.X + currentGif.size.X;
                double topY = result.mousePos.Y;
                double bottomY = result.mousePos.Y + currentGif.size.Y;

                // если пользователь хочет выйти за какой-то из пределов, то просто придаем координате показатель предела
                // дабы если он коснулся предела он мог двигать объект в противоположные стороны
                if (leftX < 0)
                {
                    result.mousePos.X = 0;
                }
                if (rightX > result.canvasSize.X)
                {
                    result.mousePos.X = result.canvasSize.X - currentGif.size.X;
                }
                if (topY < 0)
                {
                    result.mousePos.Y = 0;
                }
                if (bottomY > result.canvasSize.Y)
                {
                    result.mousePos.Y = result.canvasSize.Y - currentGif.size.Y;
                }



                currentGif.pos = result.mousePos;
            }

            moveSizeButtons(currentGif);
        }

        /// <summary>
        /// Метод движения кнопок изменения размера. Из-за того, что кнопки не являются дочерними элементами гифки их нужно перемещать самостоятельно.
        /// </summary>
        /// <param name="gif"></param>
        private void moveSizeButtons(e_gif gif)
        {
            widthButton.pos = new Vector() { 
                X = gif.pos.X + gif.size.X -(widthButton.size.X / 2),
                Y = gif.pos.Y + (gif.size.Y / 2) - (widthButton.size.Y / 2)
            };

            heightButton.pos = new Vector()
            {
                X = gif.pos.X + (gif.size.X / 2) - (widthButton.size.X / 2),
                Y = gif.pos.Y + gif.size.Y - (widthButton.size.Y / 2)
            };
        }

        /// <summary>
        /// Метод изменения размеров гифки
        /// </summary>
        /// <param name="obj"></param>
        private void sizeGif(object obj)
        {
            if (obj.GetType() == typeof(e_canvasGifSizeButton))
            {
                // Данные о изменении размера получаем из code-behind элемента кнопки
                e_canvasGifSizeButton result = (e_canvasGifSizeButton)obj;

                // определяем по плоскости что именно нужно увеличить
                switch (result.direction)
                {
                    case enum_sizeDirection.width:
                        result.diff.Y = 0;
                        if (result.diff.X > 0)
                        {
                            if (widthButton.pos.X + (widthButton.size.X / 2) > result.canvasDirectionSize)
                            {
                                result.diff.X = 0;
                            }
                        }
                        else
                        {
                            if (currentGif.size.X + result.diff.X < currentGif.minSize.X)
                            {
                                result.diff.X = 0;
                            }
                        }
                        break;
                    case enum_sizeDirection.height:
                        result.diff.X = 0;
                        if (result.diff.Y > 0)
                        {
                            if (heightButton.pos.Y + (heightButton.size.Y / 2) > result.canvasDirectionSize)
                            {
                                result.diff.Y = 0;
                            }
                        }
                        else
                        {
                            if (currentGif.size.Y + result.diff.Y < currentGif.minSize.Y)
                            {
                                result.diff.Y = 0;
                            }
                        }
                        break;
                }

                currentGif.size += result.diff;
            }

            moveSizeButtons(currentGif);
        }

        /// <summary>
        /// Метод открытия диалогового окна папки для выбора файла
        /// </summary>
        /// <param name="obj"></param>
        private void openFolderDialog(object obj)
        {
            string result = model.openFolderDialog();

            if (string.IsNullOrEmpty(result) == false)
            {
                currentGif.path = result;
            }

            isGifToMoveVisible = true;
        }

        /// <summary>
        /// Метод сохранения гифки
        /// </summary>
        /// <param name="obj"></param>
        private void clickSave(object obj)
        {
            // проверки на корректность данных
            bool showError = false;
            if (string.IsNullOrEmpty(currentGif.path))
            {
                navigation.showError(errorTextPath);
                showError = true;
            }
            else
            {
                //string fileName = Path.GetFileName(currentGif.path);
                //if (serviceLocator.instance.fileService.isFileExistInGifDir(fileName))
                //{
                //    navigation.showError(errorTextFileName);
                //    showError = true;
                //}
            }
            if (string.IsNullOrEmpty(currentGif.bind))
            {
                navigation.showError(errorTextBind);
                showError = true;
            }
            string filterName = new string(currentGif.name.Where(ch => (ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || (ch >= 'а' && ch <= 'я') || (ch >= 'А' && ch <= 'Я')).ToArray());
            if (string.IsNullOrEmpty(currentGif.name))
            {
                navigation.showError(errorTextName);
                showError = true;
            }
            else if(filterName.Length != currentGif.name.Replace(" ", "").Length)
            {
                navigation.showError(errorTextNameSymbols);
                showError = true;
            }


            if (showError == true) return;

            saveCommand.Execute(currentGif);
        }
    }
}
