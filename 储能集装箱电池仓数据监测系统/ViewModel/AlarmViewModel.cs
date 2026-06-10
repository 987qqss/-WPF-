using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using 储能集装箱电池仓数据监测系统.Model;
using 储能集装箱电池仓数据监测系统.Service;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class AlarmViewModel:ObservableObject
    {
        public ObservableCollection<Alarm> AlarmLogs=>AlearmService.AlarmLogs;
       
    }
}
