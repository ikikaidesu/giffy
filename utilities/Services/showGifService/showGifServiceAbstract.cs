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
    public abstract class showGifServiceAbstract : IShowGifService
    {
        private Window _windowToShow;
        private vm_showGif _dataContextWindow;
        private double _gifTime;
        private CancellationTokenSource _displayTokenSource;

        public showGifServiceAbstract(Window window, vm_showGif viewModel)
        {
            _windowToShow = window;
            _dataContextWindow = viewModel;
        }

        public void prepareDataBeforeShow(e_gif gif)
        {
            releaseSearchToken();

            e_gif gifToShow = new e_gif()
            {
                path = gif.path,
                bind = gif.bind,
                name = gif.name,
                createDate = gif.createDate,
                pos = gif.pos,
                size = gif.size
            };

            _dataContextWindow.updateData(gifToShow);
            TimeSpan gifTime = GetGifDuration(gifToShow.path);

            Vector scales = scalingGif();
            Vector newGifSize = new Vector()
            { 
                X = gifToShow.size.X * scales.X,
                Y = gifToShow.size.Y * scales.Y
            };
            gifToShow.size = newGifSize;
            Vector newGifPos = new Vector()
            {
                X = gifToShow.pos.X * scales.X,
                Y = gifToShow.pos.Y * scales.Y
            };
            gifToShow.pos = newGifPos;

            showGif(gifTime);
        }
        public void showGif(TimeSpan gifTime)
        {
            _windowToShow.Show();
            showGifAsync(gifTime);
        }

        public async void showGifAsync(TimeSpan gifTime)
        {
            _displayTokenSource = new CancellationTokenSource();
            CancellationToken token = _displayTokenSource.Token;

            try
            {
                await Task.Delay(gifTime, token);

                hideGifWindow();
            }
            catch (OperationCanceledException)
            {
                hideGifWindow();
            }
        }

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

        private void releaseSearchToken()
        {
            _displayTokenSource?.Cancel();
            _displayTokenSource?.Dispose();
            hideGifWindow();
        }

        private void hideGifWindow()
        {
            _windowToShow.Hide();
            _dataContextWindow.updateData(null);
        }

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
