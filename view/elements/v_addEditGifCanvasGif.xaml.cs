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
            isClicked = false;
        }

        public string gifPath
        {
            get => (string)GetValue(gifPathProperty);
            set => SetValue(gifPathProperty, value);
        }
        public static readonly DependencyProperty gifPathProperty = DependencyProperty.Register("gifPath", typeof(string), typeof(v_addEditGifCanvasGif), new PropertyMetadata(default));


        public ICommand moveCommand
        {
            get => (ICommand)GetValue(moveCommandProperty);
            set => SetValue(moveCommandProperty, value);
        }
        public static readonly DependencyProperty moveCommandProperty = DependencyProperty.Register("moveCommand", typeof(ICommand), typeof(v_addEditGifCanvasGif), new PropertyMetadata(default));

        private bool isClicked;
        private Canvas container;
        private Vector relativeMousePos;
        private TextBlock testTextblock;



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

        // по нажатию на левую клавишу начинаем следить за мышью
        void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            isClicked = true;
            container = FindParent<Canvas>();
            testTextblock = this.FindName("test") as TextBlock;
            relativeMousePos = e.GetPosition(this) - new Point();
            MouseMove += OnDragMove;
            //LostMouseCapture += OnLostCapture;
            Mouse.Capture(this);
        }

        // клавиша отпущена - завершаем процесс
        void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            //FinishDrag(sender, e);
            UpdatePosition(e);
            Mouse.Capture(null);
        }

        //// потеряли фокус (например, юзер переключился в другое окно) - завершаем тоже
        //void OnLostCapture(object sender, MouseEventArgs e)
        //{
        //    FinishDrag(sender, e);
        //}

        void OnDragMove(object sender, MouseEventArgs e)
        {
            UpdatePosition(e);
        }

        //void FinishDrag(object sender, MouseEventArgs e)
        //{
        //    MouseMove -= OnDragMove;
        //    LostMouseCapture -= OnLostCapture;
        //    UpdatePosition(e);
        //}

        // требуем у VM обновить позицию через команду
        void UpdatePosition(MouseEventArgs e)
        {
            var point = e.GetPosition(container);
            // не забываем проверку на null
            testTextblock.Text = point.ToString();

            //углы гифки
            double gifWidth = this.ActualWidth;
            double gifHeight = this.ActualHeight;
            Vector gifSize = new Vector()
            {
                X = gifWidth,
                Y = gifHeight
            };
            // левый верх
            Vector leftUpPos = new Vector()
            {

            };

            // размеры канваса
            double canvasWidth = container.ActualWidth;
            double canvasHeight = container.ActualHeight;

            if ((point.X > 0 && point.X <= canvasWidth) && (point.Y > 0 && point.Y <= canvasHeight))
            {
                Vector pos = (Vector)(point - relativeMousePos);
                moveCommand.Execute(pos);
            }
            //RequestMoveCommand?.Execute(point - relativeMousePos);
        }
    }
}
