using Application.Interfaces;
using Common.Logging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Models.Motion;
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

        private readonly ILoggerManager log;

        [ObservableProperty]
        private double relativeDistance;

        [ObservableProperty]
        private bool isVacuumOn;

        [ObservableProperty]
        private bool isPumpOn;

        [ObservableProperty]
        private bool isBlowROn;

        [ObservableProperty]
        private bool isBlowLOn;

        public AxisControlViewModel()
        {

        }

        public AxisControlViewModel(IManualOperationAppService _manualOperationAppService, ILoggerManager _loggerManager):this()
        {
            manualOperationAppService = _manualOperationAppService;
            log = _loggerManager;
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
                if(manualOperationAppService.RelMove(AxisId.X, relativeDistance) == false)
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
                if(manualOperationAppService.JogMove(AxisId.X, 1) == false)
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
            try
            {
                if (manualOperationAppService.RelMove(AxisId.X, -1 * relativeDistance) == false)
                {
                    MessageBox.Show("X轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("X轴运动出现异常!");
            }
        }

        /// <summary>
        /// X轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void XAxisMoveRightDown()
        {
            try
            {
                if (manualOperationAppService.JogMove(AxisId.X, -1) == false)
                {
                    MessageBox.Show("X轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("X轴运动出现异常!");
            }
        }

        #endregion

        #region Y轴

        /// <summary>
        /// Y轴相对运动Up
        /// </summary>
        [RelayCommand]
        private void YAxisMoveLeftUp()
        {
            try
            {
                if (manualOperationAppService.RelMove(AxisId.Y, relativeDistance) == false)
                {
                    MessageBox.Show("Y轴相对运动失败!");
                    log.Info("Y轴相对运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Y轴相对运动出现异常!");
                log.Info("Y轴相对运动出现异常!");
            }
        }

        /// <summary>
        /// Y轴Jog运动Up
        /// </summary>
        [RelayCommand]
        private void YAxisMoveRightUp()
        {
            try
            {
                if (manualOperationAppService.JogMove(AxisId.Y, 1) == false)
                {
                    MessageBox.Show("Y轴Jog运动失败!");
                    log.Info("Y轴Jog运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Y轴Jog运动出现异常!");
                log.Info("Y轴Jog运动出现异常!");
            }
        }

        /// <summary>
        /// Y轴相对运动Down
        /// </summary>
        [RelayCommand]
        private void YAxisMoveLeftDown()
        {
            try
            {
                if (manualOperationAppService.RelMove(AxisId.Y, -1 * relativeDistance) == false)
                {
                    MessageBox.Show("Y轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Y轴运动出现异常!");
            }
        }

        /// <summary>
        /// Y轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void YAxisMoveRightDown()
        {
            try
            {
                if (manualOperationAppService.JogMove(AxisId.Y, -1) == false)
                {
                    MessageBox.Show("Y轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Y轴运动出现异常!");
            }
        }

        #endregion

        #region ZL轴

        /// <summary>
        /// ZL轴相对运动Up
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveLeftUp()
        {
            try
            {
                if (manualOperationAppService.RelMove(AxisId.ZL, relativeDistance) == false)
                {
                    MessageBox.Show("ZL轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZL轴运动出现异常!");
            }
        }

        /// <summary>
        /// ZL轴Jog运动Up
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveRightUp()
        {
            try
            {
                if (manualOperationAppService.JogMove(AxisId.ZL, 1) == false)
                {
                    MessageBox.Show("ZL轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZL轴运动出现异常!");
            }
        }

        /// <summary>
        /// ZL轴相对运动Down
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveLeftDown()
        {
            try
            {
                if (manualOperationAppService.RelMove(AxisId.ZL, -1 * relativeDistance) == false)
                {
                    MessageBox.Show("ZL轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZL轴运动出现异常!");
            }
        }

        /// <summary>
        /// ZL轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void ZLAxisMoveRightDown()
        {
            try
            {
                if (manualOperationAppService.JogMove(AxisId.ZL, -1) == false)
                {
                    MessageBox.Show("ZL轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZL轴运动出现异常!");
            }
        }
        #endregion

        #region ZR轴

        /// <summary>
        /// ZR轴相对运动Up
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveLeftUp()
        {
            try
            {
                if (manualOperationAppService.RelMove(AxisId.ZR, relativeDistance) == false)
                {
                    MessageBox.Show("ZR轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZR轴运动出现异常!");
            }
        }

        /// <summary>
        /// ZR轴Jog运动Up
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveRightUp()
        {
            try
            {
                if (manualOperationAppService.JogMove(AxisId.ZR, 1) == false)
                {
                    MessageBox.Show("ZR轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZR轴运动出现异常!");
            }
        }

        /// <summary>
        /// ZR轴相对运动Down
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveLeftDown()
        {
            try
            {
                if (manualOperationAppService.RelMove(AxisId.ZR, -1 * relativeDistance) == false)
                {
                    MessageBox.Show("ZR轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZR轴运动出现异常!");
            }
        }

        /// <summary>
        /// ZR轴Jog运动Down
        /// </summary>
        [RelayCommand]
        private void ZRAxisMoveRightDown()
        {
            try
            {
                if (manualOperationAppService.JogMove(AxisId.ZR, -1) == false)
                {
                    MessageBox.Show("ZR轴运动失败!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ZR轴运动出现异常!");
            }
        }


        #endregion

        /// <summary>
        /// 切换真空状态
        /// </summary>
        [RelayCommand]
        private void SwitchVacuum()
        {
            try
            {
                uint status = 1;
                if (IsVacuumOn == true)
                {
                    status = 0;
                }
                
                if (manualOperationAppService.SwitchVacuum(status) == true)
                {
                    IsVacuumOn = !IsVacuumOn;
                }
                else
                {
                    MessageBox.Show("切换真空状态失败!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("切换真空状态出现异常！");
                
            }
        }

        /// <summary>
        /// 切换抽尘状态
        /// </summary>
        [RelayCommand]
        private void SwitchPump()
        {
            try
            {
                uint status = 1;
                if (IsPumpOn)
                {
                    status = 0;
                }

                if(manualOperationAppService.SwitchPump(status) == true)
                {
                    IsPumpOn = !IsPumpOn;
                }
                else
                {
                    MessageBox.Show("切换抽尘状态失败！");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("切换抽尘状态出现异常！");
            }
        }

        /// <summary>
        /// 切换R吹气状态
        /// </summary>
        [RelayCommand]
        private void SwitchBlowR()
        {
            try
            {
                uint status = 1;
                if (IsBlowROn)
                {
                    status = 0;
                }

                if (manualOperationAppService.SwitchBlowR(status) == true)
                {
                    IsBlowROn = !IsBlowROn;
                }
                else
                {
                    MessageBox.Show("切换R吹气状态失败！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("切换R吹气状态出现异常！");
            }
        }

        /// <summary>
        /// 切换L吹气状态
        /// </summary>
        [RelayCommand]
        private void SwitchBlowL()
        {
            try
            {
                uint status = 1;
                if (IsBlowLOn)
                {
                    status = 0;
                }

                if (manualOperationAppService.SwitchBlowL(status) == true)
                {
                    IsBlowLOn = !IsBlowLOn;
                }
                else
                {
                    MessageBox.Show("切换L吹气状态失败！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("切换L吹气状态出现异常！");
            }
        }

        /// <summary>
        /// 一切回零
        /// </summary>
        [RelayCommand]
        private void AllHome()
        {
            try
            {
                if (manualOperationAppService.AllHome() == false)
                {
                    MessageBox.Show("一切回零失败！");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("一切回零出现异常！");
            }
        }

        /// <summary>
        /// 停止所有轴的动作
        /// </summary>
        [RelayCommand]
        private void StopAll()
        {
            try
            {
                if(manualOperationAppService.StopAll() == false)
                {
                    MessageBox.Show("轴停失败！");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("轴停出现异常！");
            }
        }

        /// <summary>
        /// 轴使能
        /// </summary>
        /// <param name="parameter">轴</param>
        [RelayCommand]
        private void Enable(string parameter)
        {
            switch (parameter)
            {
                case "X":
                    {
                        manualOperationAppService.Enalbe(AxisId.X, 0);
                        break;
                    }
                case "Y":
                    {
                        manualOperationAppService.Enalbe(AxisId.Y, 1);
                        break;
                    }
                case "ZL":
                    {
                        manualOperationAppService.Enalbe(AxisId.ZL, 1);
                        break;
                    }
                case "ZR":
                    {
                        manualOperationAppService.Enalbe(AxisId.ZR, 1);
                        break;
                    }
            }
        }
    }

}
