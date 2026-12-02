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
    /// Логика взаимодействия для v_info.xaml
    /// </summary>
    public partial class v_info : UserControl
    {
        public v_info()
        {
            InitializeComponent();
        }

        public string infoText
        {
            get => (string)GetValue(infoTextProperty);
            set => SetValue(infoTextProperty, value);
        }
        public static readonly DependencyProperty infoTextProperty = DependencyProperty.Register("infoText", typeof(string), typeof(v_info), new PropertyMetadata(default));
    }
}
