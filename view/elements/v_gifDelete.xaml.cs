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
    /// Логика взаимодействия для v_gifDelete.xaml
    /// </summary>
    public partial class v_gifDelete : UserControl
    {
        public v_gifDelete()
        {
            InitializeComponent();
        }

        public ICommand closeCommand
        {
            get => (ICommand)GetValue(closeCommandProperty);
            set => SetValue(closeCommandProperty, value);
        }
        public static readonly DependencyProperty closeCommandProperty = DependencyProperty.Register("closeCommand", typeof(ICommand), typeof(v_gifDelete), new PropertyMetadata(default));

        public ICommand deleteCommand
        {
            get => (ICommand)GetValue(deleteCommandProperty);
            set => SetValue(deleteCommandProperty, value);
        }
        public static readonly DependencyProperty deleteCommandProperty = DependencyProperty.Register("deleteCommand", typeof(ICommand), typeof(v_gifDelete), new PropertyMetadata(default));
    }
}
