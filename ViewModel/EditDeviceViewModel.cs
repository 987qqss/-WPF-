using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using 工厂设备信息管理系统.Model;
using 工厂设备信息管理系统.Service;
using System.Windows;
using 工厂设备信息管理系统.Interface;

namespace 工厂设备信息管理系统.ViewModel
{
    public partial class EditDeviceViewModel : ObservableObject
    {
        private readonly IWindowService _windowService;//窗口服务
        private readonly SqlService _sqlService = new SqlService();//数据库服务

        [ObservableProperty] public string _id = string.Empty;

        [ObservableProperty] public string _name = string.Empty;

        [ObservableProperty] public string _model = string.Empty;

        [ObservableProperty] public DateTime _installationDate;

        [ObservableProperty] public DeviceStatus _deviceStatus = DeviceStatus.Running;

        public EditDeviceViewModel(IWindowService window, Devices device)//通过构造函数从View传入窗口对象和选中那行的设备数据
        {
            _windowService = window;
            
            if (device != null)
            {
                Id = device.Id;
                Name = device.Name;
                Model = device.Model;
                InstallationDate = device.InstallationDate;
                DeviceStatus = device.Status;
            }
        }

        [RelayCommand]
        public void SaveDevice()
        {
            try
            {
                Devices device = new Devices()
                {
                    Id = Id,
                    Name = Name,
                    Model = Model,
                    InstallationDate = InstallationDate,
                    Status = DeviceStatus
                };

                _sqlService.UpdateDevice(device);
                
                //MessageBox.Show("设备信息更新成功！");
                
                _windowService.CloseWindow();//通过接口注入实现窗口服务，通过窗口服务关闭窗口，实现低耦合
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失败：{ex.Message}");
            }
        }
    }
}
