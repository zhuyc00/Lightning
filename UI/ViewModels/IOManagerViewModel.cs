using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.ViewModels
{
    public partial class IOManagerViewModel: ViewModelBase
    {
        [ObservableProperty]
        private ObservableCollection<string> io;

        public IOManagerViewModel()
        {
            io = new ObservableCollection<string>()
            {
                "急停",
                "启动",
                "真空",
            };
        }
    }
}
