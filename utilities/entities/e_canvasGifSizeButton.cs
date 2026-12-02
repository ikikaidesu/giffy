using giffy.utilities.data.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.utilities.entities
{
    /// <summary>
    /// Сущность для передачи данных при изменении размера гифки на странице addEditGif.
    /// <br/>
    /// Содержит:
    /// <br/>
    /// direction - Направление,
    /// <br/>
    /// diff - Разницу между текущим размером и размером при нажатии на кнопку.
    /// <br/>
    /// canvasDirectionSize - Размер канваса в текущей плоскости
    /// </summary>
    public class e_canvasGifSizeButton
    {
        public enum_sizeDirection direction;
        public Vector diff;
        public double canvasDirectionSize;
    }
}
