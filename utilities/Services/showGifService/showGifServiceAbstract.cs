using giffy.utilities.entities;
using giffy.viewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Drawing;
using System.Drawing.Imaging;

namespace giffy.utilities.Services.showGifService
{
    /// <summary>
    /// Сервис для отображения гифки на экране
    /// </summary>
    public abstract class showGifServiceAbstract : IShowGifService
    {
        private Window _windowToShow;
        private vm_showGif _dataContextWindow;
        private CancellationTokenSource _displayTokenSource;
        private e_gif currentGif;
        public showGifServiceAbstract(Window window, vm_showGif viewModel)
        {
            _windowToShow = window;
            _dataContextWindow = viewModel;
            currentGif = new e_gif();
        }

        /// <summary>
        /// Метод подготовки данных перед выводом
        /// </summary>
        /// <param name="gif">Гифка которую нужно вывести</param>
        public void prepareDataBeforeShow(e_gif gif)
        {
            // если гифка которая выводится сейчас вызывается еще раз - скрываем
            if (currentGif.id == gif.id)
            {
                releaseSearchToken();
                currentGif = new e_gif();
                _dataContextWindow.updateData(currentGif);
            }
            else
            {
                currentGif = new e_gif()
                {
                    id = gif.id,
                    path = gif.path,
                    bind = gif.bind,
                    name = gif.name,
                    createDate = gif.createDate,
                    pos = gif.pos,
                    size = gif.size
                };

                TimeSpan gifTime = GetGifDuration(currentGif.path);

                // так как размеры и позиция гифки были установлены на канвасе 1920х1080, то для корректного отображения этой гифки
                // нужно пересчитать размеры и позицию гифки в зависимости от разрешения экрана, на котором она будет выводиться
                Vector scales = scalingGif();
                Vector newGifSize = new Vector()
                {
                    X = currentGif.size.X * scales.X,
                    Y = currentGif.size.Y * scales.Y
                };
                currentGif.size = newGifSize;
                Vector newGifPos = new Vector()
                {
                    X = currentGif.pos.X * scales.X,
                    Y = currentGif.pos.Y * scales.Y
                };
                currentGif.pos = newGifPos;

                releaseSearchToken();
                _dataContextWindow.updateData(currentGif);
                showGif(gifTime);
            }
        }

        /// <summary>
        /// Метод отображения гифки
        /// </summary>
        /// <param name="gifTime">Время воспроизведения гифки</param>
        public void showGif(TimeSpan gifTime)
        {
            _windowToShow.Show();
            showGifAsync(gifTime);
        }

        /// <summary>
        /// Асинхронный метод отображения гифки 
        /// </summary>
        /// <param name="gifTime"></param>
        public async void showGifAsync(TimeSpan gifTime)
        {
            _displayTokenSource = new CancellationTokenSource();
            CancellationToken token = _displayTokenSource.Token;

            try
            {
                await Task.Delay(gifTime, token);

                hideGifWindow();
                currentGif = new e_gif();
            }
            catch (OperationCanceledException)
            {
                
            }
        }

        /// <summary>
        /// Метод для подсчета длительности воспроизведения гифки
        /// этот кусочек я взял с стекофервлоу, так что сказать что-то по нему не могу...
        /// он вроде работает и работает как мне надо,  но какие тут подводные камни я не знаю
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private TimeSpan GetGifDuration(string filePath)
        {
            using (var image = System.Drawing.Image.FromFile(filePath))
            {
                //Проверяем, что изображение анимированное
                if (!ImageAnimator.CanAnimate(image))
                    return TimeSpan.Zero;

                // 0x5100 (20736) — ID свойства PropertyTagFrameDelay (задержка кадра в 1/100 секунды)
                var frameDelayItem = image.GetPropertyItem(0x5100);
                if (frameDelayItem?.Value == null)
                    return TimeSpan.Zero;

                int frameCount = image.GetFrameCount(FrameDimension.Time);
                int totalCentiseconds = 0;

                for (int i = 0; i < frameCount; i++)
                {
                    // Каждое значение занимает 4 байта (Int32)
                    int delay = BitConverter.ToInt32(frameDelayItem.Value, i * 4);

                    // Браузеры и плееры обычно заменяют нулевую задержку на 100 мс (10 сотых секунды)
                    totalCentiseconds += delay == 0 ? 10 : delay;
                }

                return TimeSpan.FromMilliseconds(totalCentiseconds * 10);
            }
        }

        /// <summary>
        /// Метод отмены вывода гифки
        /// </summary>
        private void releaseSearchToken()
        {
            if (_displayTokenSource?.IsCancellationRequested == false)
            {
                _displayTokenSource?.Cancel();
            }
            _displayTokenSource?.Dispose();
            hideGifWindow();
        }

        /// <summary>
        /// Метод скрывания окна и сброса данных гифки в окне
        /// </summary>
        private void hideGifWindow()
        {
            _dataContextWindow.updateData(null);
            _windowToShow.Hide();
        }

        /// <summary>
        /// Метод для получения множителя для корректного измерения размера гиф и позиции
        /// </summary>
        /// <returns></returns>
        public Vector scalingGif()
        {
            double primaryWidth = SystemParameters.PrimaryScreenWidth;
            double primaryHeight = SystemParameters.PrimaryScreenHeight;

            Vector defaultWindow = serviceLocator.serviceLocator.instance.dataService.getDefaultWindow();

            Vector scales = new Vector()
            { 
                X = 1,
                Y = 1
            };
            if (primaryWidth > defaultWindow.X)
            {
                scales.X = primaryWidth / defaultWindow.X;
            }
            if (primaryHeight > defaultWindow.Y)
            {
                scales.Y = primaryHeight / defaultWindow.Y;
            }

            return scales;
        }
    }
}
