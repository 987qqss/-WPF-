using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NModbus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Text;
using System.Threading.Channels;
using System.Windows;
using 储能集装箱电池仓数据监测系统.Interface;
using 储能集装箱电池仓数据监测系统.Model;
using 储能集装箱电池仓数据监测系统.Models;
using 储能集装箱电池仓数据监测系统.Service;

namespace 储能集装箱电池仓数据监测系统.ViewModel
{
    public partial class DeviceStateViewModel:ObservableObject
    {
        private readonly IModbusService _modbusService;
        private readonly IModbusCommunicationService _Communication;

        [ObservableProperty]
        public bool isPolling;//轮询状态

        private readonly Channel<ModbusReadResult> _readChannel;
        private CancellationTokenSource _cts;

        [ObservableProperty]
        private string userName;

        //温湿度传感器
        public DevicePoint<float> Temperature => PointTable.Temp1;
     
        public DevicePoint<float> Humidity => PointTable.Humidity1;
        //水浸

        public DevicePoint<bool> WISState => PointTable.WaterSensor1;
        //液冷机组
        public  DevicePoint<float> BatTemp => PointTable.LiquidTemperature;
        public  DevicePoint<float> CoolSet => PointTable.LiquidSetCoolTemp; 
        public  DevicePoint<float> HeatSet => PointTable.LiquidSetHeatTemp;
        //熔断器

        public  DevicePoint<bool> Fuse1_State => PointTable.Fuse1;
        public  DevicePoint<bool> Fuse2_State => PointTable.Fuse2;
        public  DevicePoint<bool> Fuse3_State => PointTable.Fuse3;

        //工业空调
        public DevicePoint<bool> AirCondition => PointTable.AirConditioner;
   

        //消防系统
        public DevicePoint<bool> FireAlram => PointTable.FireSystemState;
        public DevicePoint<bool> SmokeAlarm => PointTable.SmokeAlarm;

        //除湿机
        public DevicePoint<bool> Dehumidifier1_State=> PointTable.Dehumidifier1;
        public DevicePoint<bool> Dehumidifier2_State=> PointTable.Dehumidifier2;
        public DevicePoint<bool> Dehumidifier3_State=> PointTable.Dehumidifier3;

        //待添加的设备

        public DeviceStateViewModel(IModbusService modbus,IModbusCommunicationService community)
        {
            _modbusService = modbus;
            _Communication = community;
           if(UserSession.IsLogin)//如果登录成功了，给界面上的用户名绑定当前登录用户
                UserName = UserSession.CurrentUser.UserName;
            _readChannel = Channel.CreateBounded<ModbusReadResult>(100);
            // 初始化后立刻启动消费者（它一辈子只启动一次）
            Task.Run(() => ConsumerLoopAsync(_cts?.Token ?? default)); //消费者者一直在后台运行，等待生产者写入数据并更新UI
        } 



        [RelayCommand]
        public async Task ReadPoll()
        {
            if (IsPolling) return;
            _cts = new CancellationTokenSource();
            IsPolling = true;
            try { await _Communication.ReadProducer(_cts.Token); }//生产者启动，开始轮询读取数据并写入队列，直到外部调用 StopPolling() 取消
            finally { IsPolling = false; }//异步启动轮询
        }


        [RelayCommand]
        public void StopPoll()
        {

            _cts?.Cancel();
            IsPolling = false;//关闭轮询
        }


        //读取结果的生产者-消费者模式实现
        //传入一个 CancellationToken 来实现跨线程的通知停止轮询。
        //如果不用这个机制直接在外部修改 IsPolling 可能会有线程安全问题，
        //或者响应不及时。使用 CancellationToken 可以更优雅地控制循环的生命周期。
        public async Task ProducerLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)//生产者在While里面循环读取数据，并且每次读完就写入队列，直到收到取消请求
            {
                try
                {
                    // 假设你仍一个个读，但每次读完立刻写入队列
                    // 温度传感器
                    var temp = await _modbusService.ReadInputRegistersAsync(PointTable.Temp1.SlaveId, PointTable.Temp1.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Temp1.SlaveId,
                        StartAddress = PointTable.Temp1.Address,
                        RegisterValues = temp,
                        Function = ModbusFunctionCode.InputRegister
                    }, ct);

                    // 湿度传感器
                    var humid = await _modbusService.ReadInputRegistersAsync(PointTable.Humidity1.SlaveId, PointTable.Humidity1.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Humidity1.SlaveId,
                        StartAddress = PointTable.Humidity1.Address,
                        RegisterValues = humid,
                        Function = ModbusFunctionCode.InputRegister
                    }, ct);

                    // 水浸
                    var water = await _modbusService.ReadInputsAsync(PointTable.WaterSensor1.SlaveId, PointTable.WaterSensor1.Address, 1);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.WaterSensor1.SlaveId,
                        StartAddress = PointTable.WaterSensor1.Address,
                        CoilValues = water,
                        Function = ModbusFunctionCode.DiscreteInput
                    }, ct);

                    //三个除湿机
                    var deh1 = await _modbusService.ReadCoilsAsync(PointTable.Dehumidifier1.SlaveId, PointTable.Dehumidifier1.Address, 3);
                    await _readChannel.Writer.WriteAsync(new ModbusReadResult
                    {
                        SlaveId = PointTable.Dehumidifier1.SlaveId,
                        StartAddress = PointTable.Dehumidifier1.Address,
                        CoilValues = deh1,
                        Function = ModbusFunctionCode.Coil
                    }, ct);

                    // …… 继续其他点

                    // 每次轮询周期延迟
                    await Task.Delay(1000, ct);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    // 记录日志，不跳出循环，保证鲁棒性
                    //Log.Error(ex, "采集错误");
                    await Task.Delay(1000, ct);
                }
            }
        }

        // 消费者循环，持续从队列读取结果并更新 UI
        public async Task ConsumerLoopAsync(CancellationToken ct)
        {
            // 构建一个快速查找索引：根据 (SlaveId, Function, Address) 找到对应的 DevicePoint
            // 这一步可以在 ViewModel 构造时完成
            //获取定义好的字典
            var pointLookup = BuildPointLookup(); // 返回 Dictionary<(byte, ModbusFunctionCode, ushort), object>

            //await foreach这个语法是 C# 8.0 引入的异步迭代器语法，允许我们以异步方式遍历一个实现了 IAsyncEnumerable<T> 接口的集合。
            //这个不是普通的foreach，普通的foreach只能遍历实现了 IEnumerable<T> 接口的集合，而 await foreach 可以遍历实现了 IAsyncEnumerable<T> 接口的集合，
            //这个接口允许我们在迭代过程中进行异步操作，比如等待数据的到来或者处理数据时进行异步调用。
            //也就是说这是一个循环迭代器，没数据就等待，有数据就处理
            await foreach (var result in _readChannel.Reader.ReadAllAsync(ct))//获取有界队列的所有数据，并且赋值到点表上
            {
                //这里消费者从队列中获取到一个对象，就会把这个对象的引用传给result，然后将自己的引用设置为null给GC回收
                // 因为更新点表必须在 UI 线程，用 Dispatcher.InvokeAsync 封送
                await Application.Current.Dispatcher.InvokeAsync(() =>//更新点表的方法在UI线程执行，避免跨线程操作UI元素引发异常
                {
                    if (result.Function == ModbusFunctionCode.InputRegister ||//输入寄存器和保持寄存器是ushort类型的值，线圈和离散输入是bool类型的值
                        result.Function == ModbusFunctionCode.HoldingRegister)
                    {
                        // 对于寄存器类型，可能有多个值（批量读取）,并且是连续地址
                        for (int i = 0; i < result.RegisterValues.Length; i++)
                        {
                            ushort addr = (ushort)(result.StartAddress + i);//其实地址加偏移量就是实际地址
                            var key = (result.SlaveId, result.Function, addr);
                            if (pointLookup.TryGetValue(key, out var point))//在定义好的字典中根据key找到对应的设备点
                            {
                                // 根据具体类型赋值，这里简化示例
                                if (point is DevicePoint<float> floatPoint)//判断找到的设备点类型是否正确
                                {
                                    floatPoint.Value = result.RegisterValues[i] / 10f; // 更新设备点的值
                                }

                                // 其他类型处理...
                            }
                        }
                    }
                    else // Coils 或 DiscreteInputs
                    {
                        for (int i = 0; i < result.CoilValues.Length; i++)
                        {
                            ushort addr = (ushort)(result.StartAddress + i);
                            var key = (result.SlaveId, result.Function, addr);
                            if (pointLookup.TryGetValue(key, out var point))
                            {
                                if (point is DevicePoint<bool> boolPoint)
                                {
                                    boolPoint.Value = result.CoilValues[i];
                                }
                            }
                        }
                    }
                });
            }
        }


        //定义一个返回类型为字典的方法，用来快速根据 (SlaveId, FunctionCode, Address) 查找对应的 DevicePoint 对象
        private Dictionary<(byte SlaveId, ModbusFunctionCode Func, ushort Address), object> BuildPointLookup()
        {
            //定义一个字典，键是一个元组，值是一个object对象，每个三元组对应一个object对象
            var dict = new Dictionary<(byte, ModbusFunctionCode, ushort), object>();
            // 手动添加所有点（或通过反射，或从配置加载）
            AddPoint(dict, PointTable.Temp1, ModbusFunctionCode.InputRegister);
            AddPoint(dict, PointTable.Humidity1, ModbusFunctionCode.InputRegister);
            AddPoint(dict, PointTable.WaterSensor1, ModbusFunctionCode.DiscreteInput);
            AddPoint(dict, PointTable.LiquidTemperature, ModbusFunctionCode.InputRegister);
            AddPoint(dict, PointTable.LiquidSetCoolTemp, ModbusFunctionCode.HoldingRegister);
            AddPoint(dict, PointTable.LiquidSetHeatTemp, ModbusFunctionCode.HoldingRegister);
            AddPoint(dict, PointTable.Fuse1, ModbusFunctionCode.DiscreteInput);
            AddPoint(dict, PointTable.Fuse2, ModbusFunctionCode.DiscreteInput);
            AddPoint(dict, PointTable.Fuse3, ModbusFunctionCode.DiscreteInput);
            AddPoint(dict, PointTable.AirConditioner, ModbusFunctionCode.Coil);
            AddPoint(dict, PointTable.FireSystemState, ModbusFunctionCode.DiscreteInput);
            // ... 全部加进去
            return dict;//返回的字典就是自己定义好的索引表
        }


        //定义一个泛型添加字典的方法，简化添加过程
        private void AddPoint<T>(Dictionary<(byte, ModbusFunctionCode, ushort), object> dict, DevicePoint<T> point, ModbusFunctionCode func)
        {//参数1：字典对象，参数2：设备点对象，参数3：功能码
            dict[(point.SlaveId, func, point.Address)] = point;//根据传入的设备点信息和功能码构建字典的键，并将设备点对象作为值存储在字典中，
                                                               //以便后续快速查找和更新设备点的值
        }

    }



    
}
