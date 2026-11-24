using giffy.utilities;
using giffy.utilities.data.enums;
using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace giffy.view.elements
{
    /// <summary>
    /// Логика взаимодействия для v_addEditGifCanvasSizeButton.xaml
    /// </summary>
    public partial class v_addEditGifCanvasSizeButton : UserControl
    {
        public v_addEditGifCanvasSizeButton()
        {
            InitializeComponent();
        }

        // команда куда мы будем передавать разницу позиции мыши для изменения размера
        public ICommand sizeCommand
        {
            get => (ICommand)GetValue(sizeCommandProperty);
            set => SetValue(sizeCommandProperty, value);
        }
        public static readonly DependencyProperty sizeCommandProperty = DependencyProperty.Register("sizeCommand", typeof(ICommand), typeof(v_addEditGifCanvasSizeButton), new PropertyMetadata(default));
        public enum_sizeDirection direction
        {
            get => (enum_sizeDirection)GetValue(directionProperty);
            set => SetValue(directionProperty, value);
        }
        public static readonly DependencyProperty directionProperty = DependencyProperty.Register("direction", typeof(enum_sizeDirection), typeof(v_addEditGifCanvasSizeButton), new PropertyMetadata(default));

        // канвас
        private Canvas container;
        // позиция мышки
        private Vector relativeMousePos;

        // метод обработки события задатия кнопки мыши по объекту
        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            container = u_ViewElelementHelper.FindParent<Canvas>(this);
            relativeMousePos = (Vector)e.GetPosition(this);
            // подписываем движение мыши к методу и проверку не потерялась ли она
            // (дабы если чел убрал прогу завершить движение)
            // именно программно чтобы потом отвязать дабы пользователь мог бесконечно иметь возможность двигать
            MouseMove += OnDragMove;
            LostMouseCapture += OnLostCapture;
            // настройка дабы связь мышки с объектом ничего не сбивало
            // и наводясь на что угодня он также мог двигать
            Mouse.Capture(this);
        }

        // клавиша отпущена - завершаем процесс
        void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            Mouse.Capture(null);
            FinishDrag(sender, e);
        }
        // потеряли фокус (например, юзер переключился в другое окно) - завершаем тоже
        void OnLostCapture(object sender, MouseEventArgs e)
        {
            FinishDrag(sender, e);
        }

        // при движении мыши
        void OnDragMove(object sender, MouseEventArgs e)
        {
            updateSize(e);
        }

        // метод для обработки завершения зажатия кнопки 
        void FinishDrag(object sender, MouseEventArgs e)
        {
            MouseMove -= OnDragMove;
            LostMouseCapture -= OnLostCapture;
            updateSize(e);
        }

        // метод для обработки события отпускания нажатия кнопки мыши
        private void UserControl_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Mouse.Capture(null);
            FinishDrag(sender, e);
        }

        // метод обновления размера
        // его суть в том, что пользователь его тянет и в зависимости от направления сам определяет уменьшать или увеличивать
        // разницу же мы получаем через разницу позиции куба и позиции мыши
        // далее мы просто передаем все данные для обработки
        void updateSize(MouseEventArgs e)
        {
            var point = e.GetPosition(container);
            Vector pos = new Vector()
            { 
                X = Canvas.GetLeft(this) + (this.ActualWidth / 2),
                Y = Canvas.GetTop(this) + (this.ActualHeight / 2)
            };

            Vector diff = new Vector() { 
                X = point.X - pos.X,
                Y = point.Y - pos.Y
            };

            e_canvasGifSizeButton result = new e_canvasGifSizeButton()
            {
                direction = direction,
                diff = diff,
            };

            switch (direction)
            {
                case enum_sizeDirection.width:
                    result.canvasDirectionSize = container.ActualWidth;
                    break;
                case enum_sizeDirection.height:
                    result.canvasDirectionSize = container.ActualHeight;
                    break;
            }

            sizeCommand.Execute(result);
        }
    }
}
