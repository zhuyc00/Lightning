using Application.Interfaces;
using Application.Services;
using Common.Logging;
using CommunityToolkit.Mvvm.Messaging;
using Domain.Interfaces;
using Infrastructure.Configuration.Ini;
using Infrastructure.Configuration.Json;
using Infrastructure.Hardware.ZMotion;
using Infrastructure.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using UI.ViewModels;
using WpfApp = System.Windows.Application;
namespace UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : WpfApp
    {
        public App()
        {
            Services = ConfigureServices();

            this.InitializeComponent();
        }

        /// <summary>
        /// 当前APP实例
        /// </summary>
        public new static App Current => (App)WpfApp.Current;

        /// <summary>
        /// 解析应用服务实例
        /// </summary>
        public IServiceProvider Services { get; }

        // 配置服务
        public static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // 注册Messenger
            services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);

            // 注册ViewModel
            services.AddSingleton<AxisControlViewModel>();
            services.AddSingleton<MachineStatusViewModel>();
            services.AddSingleton<IOManagerViewModel>();
            services.AddSingleton<LogManagerViewModel>();
            services.AddSingleton<DocumentViewModel>();
            services.AddSingleton<LogConsoleViewModel>();

            services.AddTransient<CanvasEditorViewModel>();

            // 初始化轴
            string ip = "127.0.0.1";
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs", "SystemFile", "AxisParameter.ini");
            var iniConfigService = new IniConfigService();
            var motionService = new ZmotionMotionService(ip, configPath, iniConfigService);
            motionService.Init();

            // 运动控制器重连服务
            var zmotionConnectionMonitorService = new ZmotionConnectionMonitorService(motionService);
            zmotionConnectionMonitorService.Start();


            // 设备状态监控服务
            var jsonConfigService = new JsonConfigService();
            var ioLookupService = new IoLookupService(jsonConfigService);
            var deviceStateService = new DeviceStateService(WeakReferenceMessenger.Default, motionService, ioLookupService);
            deviceStateService.Start();

            // 注册服务
            services.AddSingleton<IMotionService>(motionService);
            services.AddSingleton<IManualOperationAppService, ManualOperationAppService>();
            services.AddSingleton<IHostedService, ZmotionConnectionMonitorService>();
            services.AddSingleton<IDeviceStateService>(deviceStateService);
            services.AddSingleton<IIoLookupService, IoLookupService>();
            services.AddSingleton<IIoManagerAppService, IoManagerAppService>();
            services.AddSingleton<ILoggerManager, NLogLoggerManager>();
            
            services.AddSingleton<ILogQueryService, LogQueryService>();

            services.AddTransient<IIniConfigService, IniConfigService>();
            services.AddTransient<IJsonConfigService, JsonConfigService>();


            return services.BuildServiceProvider();
        }

    }
}
