using giffy.utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.viewModel
{
    public class vm_settings : mainViewModel
    {
        private vm_navigation navigation;

        private string text;
        public string Text
        {
            get { return text; }
            set
            {
                text = value;
                OnPropertyChanged(nameof(Text));
            }
        }

        public vm_settings(vm_navigation navigation)
        {
            this.navigation = navigation;
            Text = "settings";
        }
    }
}
