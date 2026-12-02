using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace giffy.utilities.entities
{
    /// <summary>
    /// Сущность для передачи данных при изменении положения гифки на странице addEditGif.
    /// <br/>
    /// Содержит:
    /// <br/>
    /// canvasSize - размер канваса,
    /// <br/>
    /// mousePos - Новое положение куда нужно переместить гифку
    /// </summary>
    public class e_canvasMoveGifButton
    {
        public Vector canvasSize;
        public Vector mousePos;
    }
}
