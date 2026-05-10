using System.Windows;
using 工厂设备信息管理系统.Interface;
using 工厂设备信息管理系统.Model;

namespace 工厂设备信息管理系统.View
{
    public partial class AddDevice : Window, IWindowService
    {
        public AddDevice()
        {
            InitializeComponent();
            DataContext = new ViewModel.AddDeviceViewModel(this);
        }

        public void CloseWindow()
        {
            this.Close();
        }

        public void OpenWindow()
        {
            this.Show();
        }

        public void OpenWindow(Devices device)
        {
            // 添加设备窗口不需要接收设备参数
            this.Show();
        }
    }
}
