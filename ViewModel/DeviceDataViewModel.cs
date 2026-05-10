using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using 工厂设备信息管理系统.Interface;
using 工厂设备信息管理系统.Model;
using 工厂设备信息管理系统.Service;

namespace 工厂设备信息管理系统.ViewModel
{
    public partial class DeviceDataViewModel : ObservableObject
    {
        private readonly IWindowService _windowService;
        private readonly SqlService _deviceDataService;

        [ObservableProperty] public string _keyWord = string.Empty;

        [ObservableProperty] private ObservableCollection<Devices> _devicesData;

        [ObservableProperty] private Devices _selectedDevice;

        public DeviceDataViewModel(IWindowService DeviceDataWindow) //初始化窗口时调用构造函数直接接口注入当前窗口，并且实例化数据库服务加载数据
        {
            _windowService = DeviceDataWindow;
            _deviceDataService = new SqlService();
            LoadDevices();
        }

        [RelayCommand]
        public void AddDevice()
        {
            _windowService?.OpenWindow();
            LoadDevices();
        }

        [RelayCommand]
        public void EditDevice()
        {
            if (SelectedDevice != null)
            {
                _windowService?.OpenWindow(SelectedDevice);
                LoadDevices();
            }
            else
            {
                MessageBox.Show("请先选中要编辑的设备！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        [RelayCommand]
        public void DeleteDevice() 
        {
            MessageBoxResult result = MessageBox.Show("确定要删除选中的设备吗？", "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes && SelectedDevice != null)
            {
                _deviceDataService.DeleteDevice(SelectedDevice);
                LoadDevices();
            }
        }

        [RelayCommand]
        public void SearchDevice() 
        {
            List<Devices> devices = _deviceDataService.SearchDevice(KeyWord);
            DevicesData = new ObservableCollection<Devices>(devices);
        }

        [RelayCommand]
        public void LoadDevices()
        {
            List<Devices> devices = _deviceDataService.LoadDevicesData();
            DevicesData = new ObservableCollection<Devices>(devices);
        }
    }
}
