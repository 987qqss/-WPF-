using System;
using System.Windows;
using 工厂设备信息管理系统.Interface;
using 工厂设备信息管理系统.Model;
using 工厂设备信息管理系统.ViewModel;

namespace 工厂设备信息管理系统.View
{
    public partial class EditDevice : Window, IWindowService
    {
        private EditDeviceViewModel _viewModel;

        public EditDevice()
        {
            InitializeComponent();
            _viewModel = new EditDeviceViewModel(this, null);
            DataContext = _viewModel;
        }

        public EditDevice(Devices device) //打开编辑设备窗口的时候传入当前选中的Device
        {
            InitializeComponent();
            _viewModel = new EditDeviceViewModel(this, device);
            DataContext = _viewModel;
        }

        public void CloseWindow()
        {
            this.Close();
        }

        public void OpenWindow()
        {
            // 此方法在编辑窗口中不需要实现
        }

        public void OpenWindow(Devices device)
        {
            // 此方法在编辑窗口中不需要实现
        }
    }
}
