using System;
using System.Collections.Generic;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.Model
{
    public class DeviceValue
    {
        public string Name { get; set; }

        public object Value { get; set; }

        public DateTime TimeStamp { get; set; }

        public bool Quality { get; set; }
    }
}
