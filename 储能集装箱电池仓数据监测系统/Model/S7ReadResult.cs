using System;
using System.Collections.Generic;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.Model
{
    public class S7ReadResult
    {
        public bool Success { get; set; }
        public object? Value { get; set; }
        public string? Error { get; set; }
    }
}
