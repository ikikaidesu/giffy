using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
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
using WpfAnimatedGif;

namespace giffy.view.elements
{
    /// <summary>
    /// Логика взаимодействия для v_discoverGif.xaml
    /// </summary>
    public partial class v_discoverGif : UserControl
    {

        public v_discoverGif()
        {
            InitializeComponent();
        }

        public int gifHeight
        {
            get => (int)GetValue(gifHeightProperty);
            set => SetValue(gifHeightProperty, value);
        }
        public static readonly DependencyProperty gifHeightProperty = DependencyProperty.Register("gifHeight", typeof(int), typeof(v_discoverGif), new PropertyMetadata(default));


        public string path
        {
            get => (string)GetValue(pathProperty);
            set => SetValue(pathProperty, value);
        }
        public static readonly DependencyProperty pathProperty = DependencyProperty.Register("path", typeof(string), typeof(v_discoverGif), new PropertyMetadata(default));
        public string gifPath
        {
            get => (string)GetValue(gifPathProperty);
            set => SetValue(gifPathProperty, value);
        }
        public static readonly DependencyProperty gifPathProperty = DependencyProperty.Register("gifPath", typeof(string), typeof(v_discoverGif), new PropertyMetadata(default));

        /// <summary>
        /// Метод скрытия картинки и показывания гифки при наведении
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Border_MouseEnter(object sender, MouseEventArgs e)
        {
            gifPath = path;
        }

    }
}
