using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using S7.Net;
using System;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Windows;
using 储能集装箱电池仓数据监测系统.Interface;
using 储能集装箱电池仓数据监测系统.Message;
using 储能集装箱电池仓数据监测系统.Services;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class ConnectViewModel : ObservableObject
    {
        #region 服务依赖

        private readonly IModbusService _modbusService;
        private readonly IS7Service _s7Service;

        #endregion

        #region TCP连接配置

        [ObservableProperty]
        private string _ipAddress = "127.0.0.1";

        [ObservableProperty]
        private int _port = 502;

        [ObservableProperty]
        private byte _slaveId = 1;

        #endregion

        #region RTU连接配置

        public ObservableCollection<string> SerialPorts { get; } = new ObservableCollection<string>();

        [ObservableProperty]
        private string? _selectedSerialPort;

        public ObservableCollection<int> BaudRate { get; } = new() { 2400, 4800, 9600, 19200, 38400, 57600, 115200 };

        public ObservableCollection<int> DataBits { get; } = new() { 5, 6, 7, 8 };

        public ObservableCollection<StopBits> StopBit { get; } = new()
        { StopBits.One, StopBits.OnePointFive, StopBits.Two };

        public ObservableCollection<Parity> Pari { get; } = new() { Parity.None, Parity.Odd, Parity.Even };

        [ObservableProperty]
        private int _selectedBaudRate = 9600;

        [ObservableProperty]
        private int _selectedDataBits = 8;

        [ObservableProperty]
        private StopBits _selectedStopBits = System.IO.Ports.StopBits.One;

        [ObservableProperty]
        private Parity _selectedParity;

        #endregion

        #region S7连接配置

        [ObservableProperty]
        private string _s7IpAddress = "127.0.0.1";

        public ObservableCollection<CpuType> S7CpuTypes { get; } = new ObservableCollection<CpuType>
        {
            CpuType.S71200,
            CpuType.S71500,
            CpuType.S7300,
            CpuType.S7400,
            CpuType.S7200,
            CpuType.S7200Smart
        };

        [ObservableProperty]
        private CpuType _selectedS7CpuType = CpuType.S71500;

        [ObservableProperty]
        private short _s7Rack = 0;

        [ObservableProperty]
        private short _s7Slot = 1;

        [ObservableProperty]
        private int _s7LocalPort = 0;

        #endregion

        #region 连接状态

        [ObservableProperty]
        private int _selectedConnectionTypeIndex;

        [ObservableProperty]
        private bool _isConnect = false;

        #endregion

        #region 构造函数

        public ConnectViewModel(IModbusService modbusService, IS7Service s7Service)
        {
            _modbusService = modbusService;
            _s7Service = s7Service;

            IsConnect = _modbusService._isConnected || _s7Service.IsConnected;

            LoadSerialPorts();
        }

        private void LoadSerialPorts()
        {
            SerialPorts.Clear();
            foreach (string portName in SerialPort.GetPortNames())
            {
                SerialPorts.Add(portName);
            }
        }

        #endregion

        #region RTU连接命令

        [RelayCommand]
        public void Connect()
        {
            try
            {
                _modbusService.ComPort = SelectedSerialPort;
                _modbusService.BaudRate = SelectedBaudRate;
                _modbusService.DataBits = SelectedDataBits;
                _modbusService.StopBits = SelectedStopBits;
                _modbusService.Parity = SelectedParity;

                _modbusService.ConnectRtu();
                IsConnect = _modbusService._isConnected;

                if (IsConnect)
                {
                    MessageBox.Show("RTU连接成功！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"RTU连接失败：{ex.Message}");
                IsConnect = false;
            }
        }

        #endregion

        #region TCP连接命令

        [RelayCommand]
        public void Cancel()
        {
            try
            {
                _modbusService.ConnectTcp(IpAddress, Port, SlaveId);
                IsConnect = _modbusService._isConnected;

                if (IsConnect)
                {
                    MessageBox.Show("TCP连接成功！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"TCP连接失败：{ex.Message}");
                IsConnect = false;
            }
        }

        #endregion

        #region S7连接命令

        [RelayCommand]
        public void S7Connect()
        {
            try
            {
                _s7Service.IpAddress = S7IpAddress;
                _s7Service.CpuType = SelectedS7CpuType;
                _s7Service.Rack = S7Rack;
                _s7Service.Slot = S7Slot;

                _s7Service.Connect();
                IsConnect = _s7Service.IsConnected;

                if (IsConnect)
                {
                    MessageBox.Show("S7连接成功！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"S7连接失败：{ex.Message}");
                IsConnect = false;
            }
        }

        #endregion

        #region 断开连接命令

        [RelayCommand]
        public void Break()
        {
            try
            {
                _modbusService.Disconnect();
                _s7Service.Disconnect();

                IsConnect = false;
                MessageBox.Show("连接已断开！");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"断开连接失败：{ex.Message}");
            }
        }

        #endregion
    }
}
