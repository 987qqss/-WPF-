using System;
using System.Collections.Generic;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.Model
{
    public class S7Point<T>
    {
        public string Name { get; set; } //设备点名称
        public string S7Address { get; set; }   // 设备点地址
        public string Unit { get; set; }  //设备点单位
        public string Description { get; set; }  //设备点描述
    }
}
