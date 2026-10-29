using Domain.Interfaces;
using Infrastructure.Hardware.ZMotion;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Configuration;
using System.Data;
using System.Windows;

namespace UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Services = ConfigureServices();

            this.InitializeComponent();
        }

        /// <summary>
        /// 当前APP实例
        /// </summary>
        public new static App Current => (App)Application.Current;

        /// <summary>
        /// 解析应用服务实例
        /// </summary>
        public IServiceProvider Services { get; }

        // 配置服务
        public static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // 注册ViewModel

            // 注册服务
            services.AddSingleton<IMotionService, ZmotionMotionService>();

            return services.BuildServiceProvider();
        }

    }
    
    
}
