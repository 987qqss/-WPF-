using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using 工厂设备信息管理系统.View;

namespace 工厂设备信息管理系统.ViewModel
{
    public partial class SideBarViewModel : ObservableObject
    {
        [ObservableProperty]
        public Object _dataView = new  DeviceData();

        [ObservableProperty]
        private string _selectedItem;

        [RelayCommand]
        public void ShowDeviceView()
        {
            DataView = new DeviceData();
        }

        [RelayCommand]
        public void ShowSPTView()
        {
            DataView = new SPT();
        }
    }
}
