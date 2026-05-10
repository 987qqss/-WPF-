using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace 工厂设备信息管理系统.View
{
    /// <summary>
    /// SideBar.xaml 的交互逻辑
    /// </summary>
    public partial class SideBar : Window
    {
        public SideBar()
        {
            InitializeComponent();
            DataContext = new ViewModel.SideBarViewModel();
        }
    }
}
