using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Models;

namespace UI.ViewModels
{
    public partial class DocumentViewModel:ViewModelBase
    {
        [ObservableProperty]
        public ObservableCollection<Layer> layers;

        public DocumentViewModel()
        {
            Layers = new ObservableCollection<Layer>()
            {
                new Layer()
                {
                    Name = "1111",
                    IsChecked = true,
                },
                new Layer()
                {
                    Name = "2222",
                    IsChecked = true,
                },
                new Layer()
                {
                    Name = "3333",
                    IsChecked = false,
                }
            };
        }
    }
}
