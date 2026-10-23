using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Enums;

namespace UI.ViewModels
{
    partial class MainViewModel:ViewModelBase
    {
        [ObservableProperty]
        public ObservableCollection<string> pageSwitcherList;

        [ObservableProperty]
        public ViewModelBase currentViewModel;

        [RelayCommand]
        private void SwitchPage(string pageName)
        {
            if(pageName == "主界面")
            {
                CurrentViewModel = new HomeViewModel();
            }
            else if(pageName == "产品参数")
            {
                CurrentViewModel = new ProductParametersViewModel();
            }
        }


        public MainViewModel()
        {
            PageSwitcherList = new ObservableCollection<string>()
            {
                "主界面",
                "产品参数",
                "刀具参数",
                "激光",
                "功率测量",
                "校正",
                "测厚",
                "检孔",
                "自动化",
                "Log",
                "IO",
                "设置"
            };

            currentViewModel = new HomeViewModel();
        }
    }
}
