using giffy.utilities;
using giffy.utilities.data.enums;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

        public enum_sizeDirection widthDirection { get; set; } = enum_sizeDirection.width;
        public enum_sizeDirection heightDirection { get; set; } = enum_sizeDirection.height;



        public ICommand openBindGifCommand { get; set; }
        public ICommand closeBindGifCommand { get; set; }
        public ICommand moveGifCommand { get; set; }
        public ICommand sizeGifCommand { get; set; }

        public vm_addEditGif(e_gif gifToEdit = null)
        {
            if (gifToEdit == null)
            {
                currentGif = new e_gif();
            }
            bindGifVisibility = false;
            currentGif.name = "agasgasg";
            currentGif.bind = "F10";
            currentGif.path = "E:\\бебра 2\\giffy\\utilities\\data\\images\\c632c49a-c474-4e11-99c2-84c1260c60f8.png";
            Vector pos = new Vector()
            {
                X = 100,
                Y = 100
            };
            currentGif.pos = pos;
            Vector size = new Vector()
            {
                X = 250,
                Y = 350
            };
            currentGif.size = size;
            Vector minSize = new Vector()
            {
                X = 100,
                Y = 100
            };
            currentGif.minSize = minSize;

            widthButton = new e_sizeButton()
            {
                size = new Vector()
                {
                    X = 24,
                    Y = 24,
                }
            };

            heightButton = new e_sizeButton()
            {
                size = new Vector()
                {
                    X = 24,
                    Y = 24,
                }
            };

            moveSizeButtons(currentGif);

            openBindGifCommand = new relayCommand(openBindGif);
            closeBindGifCommand = new relayCommand(closeBindGif);
            moveGifCommand = new relayCommand(moveGif);
            sizeGifCommand = new relayCommand(sizeGif);
        }

        private void openBindGif(object obj)
        {
            bindGifVisibility = true;
        }

        private void closeBindGif(object obj)
        {
            if (obj.GetType() == typeof(string))
            {
                currentGif.bind = obj.ToString();
            }

            bindGifVisibility = false;
        }

        private void moveGif(object obj)
        {
            if (obj.GetType() == typeof(e_canvasMoveGifButton))
            {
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

        private void sizeGif(object obj)
        {
            if (obj.GetType() == typeof(e_canvasGifSizeButton))
            {
                e_canvasGifSizeButton result = (e_canvasGifSizeButton)obj;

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

    }
}
