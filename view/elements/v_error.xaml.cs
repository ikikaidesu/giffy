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
    /// Логика взаимодействия для v_error.xaml
    /// </summary>
    public partial class v_error : UserControl
    {
        public v_error()
        {
            InitializeComponent();
        }

        public string errorText
        {
            get => (string)GetValue(errorTextProperty);
            set => SetValue(errorTextProperty, value);
        }
        public static readonly DependencyProperty errorTextProperty = DependencyProperty.Register("errorText", typeof(string), typeof(v_error), new PropertyMetadata(default));
    }
}
