using Application.Interfaces;
using Application.Messages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Domain.Models.Io;
using Domain.Models.Motion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI.Models;

namespace UI.ViewModels
{
    public partial class IOManagerViewModel: ViewModelBase, IRecipient<RefreshDeviceStateMessage>
    {
        [ObservableProperty]
        private ObservableCollection<IoDisplayModel> inputItems = new ObservableCollection<IoDisplayModel>();

        [ObservableProperty]
        private ObservableCollection<IoDisplayModel> outputItems = new ObservableCollection<IoDisplayModel>();

        private IDeviceStateService deviceStateService;

        private IIoManagerAppService ioManagerAppService;

        public IOManagerViewModel(IDeviceStateService _deviceStateService, IIoManagerAppService _ioManagerAppService)
        {
            // 注册为消息的接收者
            IsActive = true;

            deviceStateService = _deviceStateService;
            ioManagerAppService = _ioManagerAppService;
        }

        /// <summary>
        /// 触发输出IO
        /// </summary>
        [RelayCommand]
        private void TriggerOutputIo(IoDisplayModel item)
        {
            uint state = (uint)(item.IsOn ? 0 : 1);
            ioManagerAppService.WriteOutput(item.Number, state);
        }

        public void Update(DeviceSnapshot currentDevicestate)
        {
            if (InputItems.Count == 0 && OutputItems.Count == 0)
            {
                foreach (var io in currentDevicestate.Io.States)
                {
                    var item = new IoDisplayModel(io);   // IoDisplayModel 直接吃 IoState
                    if (io.Type == IoType.Input) inputItems.Add(item);
                    else outputItems.Add(item);
                }
            }
            else
            {
                var byNumber = currentDevicestate.Io.States.ToDictionary(x => x.Number);
                foreach (var item in InputItems.Concat(OutputItems))
                    if (byNumber.TryGetValue(item.Number, out var io))
                        item.IsOn = io.IsOn;
            }
        }

        public void Receive(RefreshDeviceStateMessage message)
        {
            var currentDevicestate = deviceStateService.Current;
            var dispatcher = System.Windows.Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.CheckAccess())
            {
                Update(currentDevicestate);
                return;
            }
            dispatcher.Invoke(() => Update(currentDevicestate));
        }
    }
}
