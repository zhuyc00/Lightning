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
            //1️⃣ 定义一个服务集合，服务集合编译之后，产生一个ServiceProvider
            // 而ServiceProvider类型实现了IServiceProvider接口
            var services = new ServiceCollection();

            // 注册ViewModel


            // 注册服务
            services.AddSingleton<IMotionService, ZmotionMotionService>();

            //3️⃣ 构建服务提供器 services.BuildServiceProvider() 并返回
            return services.BuildServiceProvider();
        }

    }
    
    
}
