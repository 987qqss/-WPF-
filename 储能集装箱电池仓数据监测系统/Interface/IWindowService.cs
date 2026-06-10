using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace 储能集装箱电池仓数据监测系统.Interface
{
    public interface  IWindowService
    {
        T GetView<T>() where T : UserControl;
        public void ShowConnectWindow();
        public void ShowLoginWindow();
    }
}
