using giffy.utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.viewModel
{
    public class vm_discover : mainViewModel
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

        public vm_discover(vm_navigation navigation)
        {
            this.navigation = navigation;
            Text = "discover";
        }
    }
}
