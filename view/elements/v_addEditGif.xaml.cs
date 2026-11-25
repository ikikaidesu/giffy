using giffy.utilities.entities;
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
    /// Логика взаимодействия для v_addEditGif.xaml
    /// </summary>
    public partial class v_addEditGif : UserControl
    {
        public v_addEditGif()
        {
            InitializeComponent();
        }

        public e_gif gifToEdit
        {
            get => (e_gif)GetValue(gifToEditProperty);
            set => SetValue(gifToEditProperty, value);
        }
        public static readonly DependencyProperty gifToEditProperty = DependencyProperty.Register("gifToEdit", typeof(e_gif), typeof(v_addEditGif), new PropertyMetadata(default));

        public ICommand closeCommand
        {
            get => (ICommand)GetValue(closeCommandProperty);
            set => SetValue(closeCommandProperty, value);
        }
        public static readonly DependencyProperty closeCommandProperty = DependencyProperty.Register("closeCommand", typeof(ICommand), typeof(v_addEditGif), new PropertyMetadata(default));

        public ICommand saveCommand
        {
            get => (ICommand)GetValue(saveCommandProperty);
            set => SetValue(saveCommandProperty, value);
        }
        public static readonly DependencyProperty saveCommandProperty = DependencyProperty.Register("saveCommand", typeof(ICommand), typeof(v_addEditGif), new PropertyMetadata(default));
    }
}
