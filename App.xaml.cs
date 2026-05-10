using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.Windows;
using 工厂设备信息管理系统.Service;

namespace 工厂设备信息管理系统
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                using var context = new DbDataContext();
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                // 如果数据库升级失败，务必通知用户并阻止程序继续
                MessageBox.Show($"数据库初始化失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }

}
