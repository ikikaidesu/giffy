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
    /// Логика взаимодействия для v_selectGifFile.xaml
    /// </summary>
    public partial class v_selectGifFile : UserControl
    {
        public v_selectGifFile()
        {
            InitializeComponent();
        }
        public string path
        {
            get => (string)GetValue(pathProperty);
            set => SetValue(pathProperty, value);
        }
        public static readonly DependencyProperty pathProperty = DependencyProperty.Register("path", typeof(string), typeof(v_selectGifFile), new PropertyMetadata(default));

        public ICommand openFolderDialogCommand
        {
            get => (ICommand)GetValue(openFolderDialogCommandProperty);
            set => SetValue(openFolderDialogCommandProperty, value);
        }
        public static readonly DependencyProperty openFolderDialogCommandProperty = DependencyProperty.Register("openFolderDialogCommand", typeof(ICommand), typeof(v_selectGifFile), new PropertyMetadata(default));
    }
}
