using Application.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UI.ViewModels
{
    public partial class AxisControlViewModel : ViewModelBase
    {

        private readonly IManualOperationAppService manualOperationAppService;

        [ObservableProperty]
        private double relativeDistance;

        public AxisControlViewModel()
        {

        }

        public AxisControlViewModel(IManualOperationAppService _manualOperationAppService):this()
        {
            manualOperationAppService = _manualOperationAppService;
        }

        #region X轴

        /// <summary>
        /// X轴相对运动Up
        /// </summary>
        [RelayCommand]
        private void XAxisMoveLeftUp()
        {
            try
            {
                if(manualOperationAppService.RelMove(0, relativeDistance) == false)
                {
                    MessageBox.Show("X轴运动失败!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("X轴运动出现异常!");
            }
            
        }

        /// <summary>
        /// X轴Jog运动Up
        /// </summary>
        [RelayCommand]
        private void XAxisMoveRightUp()
        {
            try
            {
                if(manualOperationAppService.JogMove(0, 1) == false)
                {
                    MessageBox.Show("X轴运动失败!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("X轴运动出现异常!");
            }
        }

        /// <summary>
        /// X轴相对运动Down
        /// </summary>
        [RelayCommand]
        private void XAxisMoveLeftDown()
        {

        }

        /// <summary>
        /// X轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void XAxisMoveRightDown()
        {

        }

        #endregion

        #region Y轴

        /// <summary>
        /// Y轴相对运动Up
        /// </summary>
        [RelayCommand]
        private void YAxisMoveLeftUp()
        {

        }

        /// <summary>
        /// Y轴Jog运动Up
        /// </summary>
        [RelayCommand]
        private void YAxisMoveRightUp()
        {

        }

        /// <summary>
        /// Y轴相对运动Down
        /// </summary>
        [RelayCommand]
        private void YAxisMoveLeftDown()
        {

        }

        /// <summary>
        /// Y轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void YAxisMoveRightDown()
        {

        }

        #endregion


        #region ZL轴

        /// <summary>
        /// ZL轴相对运动Up
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveLeftUp()
        {

        }

        /// <summary>
        /// ZL轴Jog运动Up
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveRightUp()
        {

        }

        /// <summary>
        /// ZL轴相对运动Down
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveLeftDown()
        {

        }

        /// <summary>
        /// ZL轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveRightDown()
        {

        }
        #endregion

        #region ZR轴

        /// <summary>
        /// ZR轴相对运动Up
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveLeftUp()
        {

        }

        /// <summary>
        /// ZR轴Jog运动Up
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveRightUp()
        {

        }

        /// <summary>
        /// ZR轴相对运动Down
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveLeftDown()
        {

        }

        /// <summary>
        /// ZR轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveRightDown()
        {

        }


        #endregion
    }

}
