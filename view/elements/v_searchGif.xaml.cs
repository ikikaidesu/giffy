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
    /// Логика взаимодействия для v_searchGif.xaml
    /// </summary>
    public partial class v_searchGif : UserControl
    {
        public v_searchGif()
        {
            InitializeComponent();
        }
        public string searchText
        {
            get => (string)GetValue(searchTextProperty);
            set => SetValue(searchTextProperty, value);
        }
        public static readonly DependencyProperty searchTextProperty = DependencyProperty.Register("searchText", typeof(string), typeof(v_searchGif), new PropertyMetadata(default));
    }
}
