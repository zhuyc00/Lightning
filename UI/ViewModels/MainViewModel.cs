using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;
using UI.Enums;

namespace UI.ViewModels
{
    partial class MainViewModel:ViewModelBase
    {
        [ObservableProperty]
        public ObservableCollection<PageType> pageSwitcherList;

        [ObservableProperty]
        public ViewModelBase currentViewModel;

        /// <summary>
        /// 切换页面
        /// </summary>
        /// <param name="pageType">页面类型</param>
        [RelayCommand]
        private void SwitchPage(PageType pageType)
        {
            switch (pageType)
            {
                case PageType.Home:
                    {
                        CurrentViewModel = new HomeViewModel();
                        break;
                    }
                case PageType.ProductParameters:
                    {
                        CurrentViewModel = new ProductParametersViewModel();
                        break;
                    }
                case PageType.RecipeParameters:
                    {
                        CurrentViewModel = new RecipeParametersViewModel();
                        break;
                    }
                case PageType.Laser:
                    {
                        CurrentViewModel = new LaserViewModel();
                        break;
                    }
                case PageType.PowerMeasurement:
                    {
                        CurrentViewModel = new PowerMeasurementViewModel();
                        break;
                    }
                case PageType.Calibration:
                    {
                        CurrentViewModel = new CalibrationViewModel();
                        break;
                    }
                case PageType.ThicknessMeasurement:
                    {
                        CurrentViewModel = new ThicknessMeasurementViewModel();
                        break;
                    }
                case PageType.HoleInspection:
                    {
                        CurrentViewModel = new HoleInspectionViewModel();
                        break;
                    }
                case PageType.Automation:
                    {
                        CurrentViewModel = new AutomationViewModel();
                        break;
                    }
                case PageType.LogManager:
                    {
                        CurrentViewModel = App.Current.Services.GetService<LogManagerViewModel>();
                        break;
                    }
                case PageType.IOManager:
                    {
                        CurrentViewModel = App.Current.Services.GetService<IOManagerViewModel>();
                        break;
                    }
                case PageType.SystemSettings:
                    {
                        CurrentViewModel = new SystemSettingsViewModel();
                        break;
                    }

            }
            
        }


        public MainViewModel()
        {
            PageSwitcherList = new ObservableCollection<PageType>()
            {
                PageType.Home,
                PageType.ProductParameters,
                PageType.RecipeParameters,
                PageType.Laser,
                PageType.PowerMeasurement,
                PageType.Calibration,
                PageType.ThicknessMeasurement,
                PageType.HoleInspection,
                PageType.Automation,
                PageType.LogManager,
                PageType.IOManager,
                PageType.SystemSettings
            };

            currentViewModel = new HomeViewModel();
        }
    }
}
