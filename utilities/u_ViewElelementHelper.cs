using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace giffy.utilities
{
    // статичный класс с вспомогательными методами для визуальных элементов с которыми есть взаимодействие
    public static class u_ViewElelementHelper
    {
        // метод нахождения родителя у элемента по его типу данных
        public static T FindParent<T>(DependencyObject element) where T : FrameworkElement
        {
            DependencyObject current = element;
            T t;
            do
            {
                t = current as T;
                current = VisualTreeHelper.GetParent(current);
            }
            while (t == null && current != null);
            return t;
        }
    }
}
