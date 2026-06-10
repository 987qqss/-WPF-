using CommunityToolkit.Mvvm.ComponentModel;
using 储能集装箱电池仓数据监测系统.Model;

namespace 储能集装箱电池仓数据监测系统.Models
{


    public partial class DevicePoint<T>:ObservableObject
    {
        // 点位名称
        public string Name { get; set; }

        // 从站地址
        public byte SlaveId { get; set; }

        // Modbus地址（偏移地址）
        public ushort Address { get; set; }

        // 功能码类型
        public ModbusFunctionCode ModbusType { get; set; }

        // 当前值
        [ObservableProperty]
        private T value;

        [ObservableProperty]
        public bool isAlarm;
        // 单位
        public string Unit { get; set; }

        // 描述
        public string Description { get; set; }
    }
}