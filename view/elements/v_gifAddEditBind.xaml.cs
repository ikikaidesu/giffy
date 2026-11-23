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
    /// Логика взаимодействия для v_gifAddEditBind.xaml
    /// </summary>
    public partial class v_gifAddEditBind : UserControl
    {
        public v_gifAddEditBind()
        {
            InitializeComponent();
        }

        public ICommand closeCommand
        {
            get => (ICommand)GetValue(closeCommandProperty);
            set => SetValue(closeCommandProperty, value);
        }
        public static readonly DependencyProperty closeCommandProperty = DependencyProperty.Register("closeCommand", typeof(ICommand), typeof(v_gifAddEditBind), new PropertyMetadata(default));

        private void gifAddEditBind_KeyDown(object sender, KeyEventArgs e)
        {
            string bind = e.Key.ToString();
            closeCommand.Execute(bind);
        }

        private void gifAddEditBind_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
            {
                Keyboard.Focus(this);
            }
        }
    }
}
