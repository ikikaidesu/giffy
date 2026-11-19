using giffy.utilities;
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
    /// Логика взаимодействия для v_sideBarNav.xaml
    /// </summary>
    public partial class v_sideBarNav : UserControl
    {
        public v_sideBarNav()
        {
            InitializeComponent();
        }

        public ICommand goToGifsCommand
        {
            get => (ICommand)GetValue(goToGifsCommandProperty);
            set => SetValue(goToGifsCommandProperty, value);
        }
        public static readonly DependencyProperty goToGifsCommandProperty = DependencyProperty.Register("goToGifsCommand", typeof(ICommand), typeof(v_sideBarNav), new PropertyMetadata(default));

        public ICommand goToDiscoverCommand
        {
            get => (ICommand)GetValue(goToDiscoverCommandProperty);
            set => SetValue(goToDiscoverCommandProperty, value);
        }
        public static readonly DependencyProperty goToDiscoverCommandProperty = DependencyProperty.Register("goToDiscoverCommand", typeof(ICommand), typeof(v_sideBarNav), new PropertyMetadata(default));

        public ICommand goToSettingsCommand
        {
            get => (ICommand)GetValue(goToSettingsCommandProperty);
            set => SetValue(goToSettingsCommandProperty, value);
        }
        public static readonly DependencyProperty goToSettingsCommandProperty = DependencyProperty.Register("goToSettingsCommand", typeof(ICommand), typeof(v_sideBarNav), new PropertyMetadata(default));
    }
}
