using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using 工厂设备信息管理系统.Interface;
using 工厂设备信息管理系统.Model;
using 工厂设备信息管理系统.Service;

namespace 工厂设备信息管理系统.ViewModel
{
    public partial class AddDeviceViewModel : ObservableObject
    {
        private readonly SqlService _deviceService = new SqlService();

        private readonly IWindowService _windowService;

        [ObservableProperty] public string _status = string.Empty;

        [ObservableProperty] public string _id;

        [ObservableProperty] public string _name = string.Empty;

        [ObservableProperty] public string _model = string.Empty;

        [ObservableProperty] public DateTime _installationDate;

        [ObservableProperty] public DeviceStatus _deviceStatus;

        public AddDeviceViewModel(IWindowService window)
        {
            _windowService = window;
        }

        [RelayCommand]
        public void AddDevice()
        {
            _deviceService.AddDevice(new Devices
            {
                Id = Id,
                Name = Name,
                Model = Model,
                InstallationDate = InstallationDate,
                Status = DeviceStatus
            });

            _windowService.CloseWindow();//通过接口注入调用窗口服务实现低耦合方式关闭窗口

        }
    }
}
