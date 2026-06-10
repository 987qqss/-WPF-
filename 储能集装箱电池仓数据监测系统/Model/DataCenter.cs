using System;
using System.Collections.Generic;
using System.Text;
using 储能集装箱电池仓数据监测系统.Models;

namespace 储能集装箱电池仓数据监测系统.Model
{
    public class DataCenter
    {
        public  DevicePoint<float> Temp1 = new()
        {
            Name = "电池仓1温度",
            SlaveId = 1,
            Address = 0,
            ModbusType = ModbusFunctionCode.InputRegister,//输入寄存器
            Unit = "℃",
            Description = "电池仓1实时温度"
        };

        public  DevicePoint<float> Humidity1 = new()
        {
            Name = "电池仓1湿度",
            SlaveId = 1,
            Address = 1,
            ModbusType = ModbusFunctionCode.InputRegister,
            Unit = "%",
            Description = "电池仓1实时湿度"
        };

        public  DevicePoint<float> Temp2 = new()
        {
            Name = "电池仓2温度",
            SlaveId = 1,
            Address = 2,
            ModbusType = ModbusFunctionCode.InputRegister,
            Unit = "℃"
        };

        public  DevicePoint<float> Humidity2 = new()
        {
            Name = "电池仓2湿度",
            SlaveId = 1,
            Address = 3,
            ModbusType = ModbusFunctionCode.InputRegister,
            Unit = "%"
        };

        // =========================
        // 水浸传感器
        // =========================

        public  DevicePoint<bool> WaterSensor1 = new()
        {
            Name = "水浸传感器1",
            SlaveId = 1,
            Address = 9,
            ModbusType = ModbusFunctionCode.DiscreteInput,//离散输入
            Description = "0正常 1报警"
        };

        public  DevicePoint<bool> WaterSensor2 = new()
        {
            Name = "水浸传感器2",
            SlaveId = 1,
            Address = 10,
            ModbusType = ModbusFunctionCode.DiscreteInput
        };

        // =========================
        // 熔断器
        // =========================

        public DevicePoint<bool> Fuse1 = new()
        {
            Name = "熔断器1",
            SlaveId = 1,
            Address = 0,
            ModbusType = ModbusFunctionCode.DiscreteInput
        };

        public DevicePoint<bool> Fuse2 = new()
        {
            Name = "熔断器2",
            SlaveId = 1,
            Address = 1,
            ModbusType = ModbusFunctionCode.DiscreteInput
        };

        public  DevicePoint<bool> Fuse3 = new()
        {
            Name = "熔断器3",
            SlaveId = 1,
            Address = 2,
            ModbusType = ModbusFunctionCode.DiscreteInput
        };

        // =========================
        // 工业空调
        // =========================

        public  DevicePoint<bool> AirConditioner = new()
        {
            Name = "工业空调",
            SlaveId = 1,
            Address = 3,
            ModbusType = ModbusFunctionCode.Coil
        };

        // =========================
        // 除湿机
        // =========================

        public  DevicePoint<bool> Dehumidifier1 = new()
        {
            Name = "1号除湿机",
            SlaveId = 1,
            Address = 9,
            ModbusType = ModbusFunctionCode.Coil
        };

        public  DevicePoint<bool> Dehumidifier2 = new()
        {
            Name = "2号除湿机",
            SlaveId = 1,
            Address = 10,
            ModbusType = ModbusFunctionCode.Coil
        };

        public  DevicePoint<bool> Dehumidifier3 = new()
        {
            Name = "3号除湿机",
            SlaveId = 1,
            Address = 11,
            ModbusType = ModbusFunctionCode.Coil
        };

        // =========================
        // 液冷机组
        // =========================

        public  DevicePoint<float> LiquidTemperature = new()
        {
            Name = "液体温度",
            SlaveId = 1,
            Address = 4,
            ModbusType = ModbusFunctionCode.InputRegister
        };

        public  DevicePoint<float> LiquidSetCoolTemp = new()
        {
            Name = "液冷机组制冷温度点",
            SlaveId = 1,
            Address = 0,
            ModbusType = ModbusFunctionCode.HoldingRegister,
            Unit = "℃"
        };

        public  DevicePoint<float> LiquidSetHeatTemp = new()
        {
            Name = "液冷机组制热温度点",
            SlaveId = 1,
            Address = 1,
            ModbusType = ModbusFunctionCode.HoldingRegister,
            Unit = "℃"
        };


        // =========================
        // 消防系统
        // =========================

        public  DevicePoint<bool> FireSystemState = new()
        {
            Name = "火警状态",
            SlaveId = 1,
            Address = 99,
            ModbusType = ModbusFunctionCode.InputRegister
        };

        public  DevicePoint<bool> SmokeAlarm = new()
        {
            Name = "烟感状态",
            SlaveId = 1,
            Address = 100,
            ModbusType = ModbusFunctionCode.InputRegister
        };

    }
}
