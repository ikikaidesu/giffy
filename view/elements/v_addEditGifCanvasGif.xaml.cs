using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Xml.Linq;

namespace giffy.view.elements
{
    /// <summary>
    /// Логика взаимодействия для e_addEditGifCanvasGif.xaml
    /// </summary>
    public partial class v_addEditGifCanvasGif : UserControl
    {
        public v_addEditGifCanvasGif()
        {
            InitializeComponent();
        }


        // передача пути на гифку
        public string gifPath
        {
            get => (string)GetValue(gifPathProperty);
            set => SetValue(gifPathProperty, value);
        }
        public static readonly DependencyProperty gifPathProperty = DependencyProperty.Register("gifPath", typeof(string), typeof(v_addEditGifCanvasGif), new PropertyMetadata(default));


        // передача команды которую вызвать чтобы подвинуть гифку
        // движение работает так, что тут я высчитываю координаты куда двигать и просто вызываю метод который меняет координаты
        public ICommand moveCommand
        {
            get => (ICommand)GetValue(moveCommandProperty);
            set => SetValue(moveCommandProperty, value);
        }
        public static readonly DependencyProperty moveCommandProperty = DependencyProperty.Register("moveCommand", typeof(ICommand), typeof(v_addEditGifCanvasGif), new PropertyMetadata(default));

        // канвас
        private Canvas container;
        // позиция мышки
        private Vector relativeMousePos;



        // метод нахождения родителя у элемента по его типу данных
        private T FindParent<T>() where T : FrameworkElement
        {
            DependencyObject current = this;
            T t;
            do
            {
                t = current as T;
                current = VisualTreeHelper.GetParent(current);
            }
            while (t == null && current != null);
            return t;
        }

        // по нажатию мышки начинаем следить за мышью
        void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            container = FindParent<Canvas>();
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
            UpdatePosition(e);
        }

        // завершение движения объекта
        void FinishDrag(object sender, MouseEventArgs e)
        {
            MouseMove -= OnDragMove;
            LostMouseCapture -= OnLostCapture;
            UpdatePosition(e);
        }

        // обновялем позицию
        void UpdatePosition(MouseEventArgs e)
        {
            var point = e.GetPosition(container);

            // размеры гифки
            double gifWidth = this.ActualWidth;
            double gifHeight = this.ActualHeight;

            // размеры канваса
            double canvasWidth = container.ActualWidth;
            double canvasHeight = container.ActualHeight;

            // координаты гифки
            // середина
            Vector pos = (Vector)(point - relativeMousePos);
            // координаты сторон
            double leftX = pos.X;
            double rightX = pos.X + gifWidth;
            double topY = pos.Y;
            double bottomY = pos.Y + gifHeight;

            // если пользователь хочет выйти за какой-то из пределов, то просто придаем координате показатель предела
            // дабы если он коснулся предела он мог двигать объект в противоположные стороны
            if (leftX < 0)
            {
                pos.X = 0;
            }
            if (rightX > canvasWidth)
            {
                pos.X = canvasWidth - gifWidth;
            }
            if (topY < 0)
            {
                pos.Y = 0;
            }
            if (bottomY > canvasHeight)
            {
                pos.Y = canvasHeight - gifHeight;
            }

            // обновляем позицию
            moveCommand.Execute(pos);
        }
    }
}
