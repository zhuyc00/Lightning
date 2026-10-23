using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.ViewModels
{
    partial class MainViewModel:ObservableObject
    {
        [ObservableProperty]
        public ObservableCollection<string> pageSwitcherList;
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
                "Io",
                "设置"
            };
        }
    }
}
