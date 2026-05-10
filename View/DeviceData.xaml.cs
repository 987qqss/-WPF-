using System;
using System.Windows;
using System.Windows.Controls;
using 工厂设备信息管理系统.Interface;
using 工厂设备信息管理系统.Model;
using 工厂设备信息管理系统.ViewModel;

namespace 工厂设备信息管理系统.View
{
    public partial class DeviceData : UserControl, IWindowService
    {
        public DeviceData()
        {
            InitializeComponent();
            DataContext = new DeviceDataViewModel(this);//通过接口注入将当前对象传入给ViewModel，让其可以用接口接收
        }

        public void OpenWindow()
        {
            AddDevice addDevice = new AddDevice();
            addDevice.ShowDialog();
        }

        public void OpenWindow(Devices device)//将当前选中的device传入到View的OpenWindow
        {
            if (device != null)
            {
                EditDevice editDevice = new EditDevice(device);//再将device传入到EditDevice窗口
                editDevice.ShowDialog();
            }
        }

        public void CloseWindow()
        {
            //点击编辑后只需要打开编辑窗口，不用关闭当前窗口
            // 此方法在当前实现中不需要执行具体操作
        }
    }
}
