using System;
using System.Collections.Generic;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.Model
{
    public class ModbusReadResult
    {
        public byte SlaveId { get; init; }
        public ushort StartAddress { get; init; }
        public ushort[] RegisterValues { get; init; }   // 保持寄存器和输入寄存器用
        public bool[] CoilValues { get; init; }         // 线圈和离散输入用
        public ModbusFunctionCode Function { get; init; } // 功能码，用来区分类型
    }

}
