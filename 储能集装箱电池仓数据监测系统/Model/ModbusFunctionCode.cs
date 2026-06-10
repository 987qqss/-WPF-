using System;
using System.Collections.Generic;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.Model
{
    public enum ModbusFunctionCode//Modbus功能码
    {
         Coil = 0,              // 0xxxx
         DiscreteInput = 1,     // 1xxxx
         InputRegister = 3,     // 3xxxx
         HoldingRegister = 4    // 4xxxx
    }

}
