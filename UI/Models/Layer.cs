using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Models
{
    public partial class Layer:ObservableObject
    {
        [ObservableProperty]
        private bool isChecked;

        [ObservableProperty]
        private string name;
    }
}
